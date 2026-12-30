using UnityEngine;

namespace HomeSandbox
{
    // Runtime architecture follows the selected map and is not stored as furniture.
    public sealed class RoomCeiling : MonoBehaviour
    {
        Material ceilingMaterial,trimMaterial,lampMaterial;
        static readonly Collider[] overlaps=new Collider[64];

        public static void Ensure(SandboxMap map)
        {
            if(!map || map.GetComponentInChildren<RoomCeiling>(true))return;
            var root=new GameObject("Ceiling and interior lights");
            root.transform.SetParent(map.transform,false);
            var ceiling=root.AddComponent<RoomCeiling>();
            ceiling.Build(map);
        }

        void Build(SandboxMap map)
        {
            float height=map.Id!=null && map.Id.StartsWith("plan-")?2.8f:3f;
            ceilingMaterial=MaterialFor("Ceiling white",new Color(.88f,.87f,.83f));
            trimMaterial=MaterialFor("Light trim",new Color(.24f,.25f,.24f));
            lampMaterial=MaterialFor("Warm light diffuser",new Color(1,.94f,.81f));
            lampMaterial.EnableKeyword("_EMISSION");lampMaterial.SetColor("_EmissionColor",new Color(1,.86f,.65f)*1.4f);
            var slab=Part("Ceiling",PrimitiveType.Cube,new Vector3(0,height+.06f,0),
                new Vector3(map.HalfSize.x*2+.14f,.12f,map.HalfSize.y*2+.14f),ceilingMaterial);
            slab.AddComponent<RoomObstacle>();
            int columns=map.HalfSize.x>3?2:1,rows=map.HalfSize.y>3?2:1;
            Physics.SyncTransforms();
            for(int x=0;x<columns;x++)for(int z=0;z<rows;z++)
            {
                var position=new Vector3(-map.HalfSize.x+(x+.5f)*map.HalfSize.x*2/columns,height-.12f,
                    -map.HalfSize.y+(z+.5f)*map.HalfSize.y*2/rows);
                if(!FindClearMount(map,ref position))continue;
                var trim=Part("Ceiling light trim",PrimitiveType.Cylinder,position+Vector3.up*.09f,new Vector3(.36f,.025f,.36f),trimMaterial);
                trim.AddComponent<RoomObstacle>();
                var diffuser=Part("Ceiling light diffuser",PrimitiveType.Cylinder,position+Vector3.up*.065f,new Vector3(.29f,.015f,.29f),lampMaterial);
                diffuser.AddComponent<RoomObstacle>();
                var lamp=new GameObject("Interior warm light");lamp.transform.SetParent(transform,false);
                lamp.transform.localPosition=position-Vector3.up*.15f;
                var light=lamp.AddComponent<Light>();light.type=LightType.Point;
                light.color=new Color(1,.92f,.80f);light.intensity=1.25f;
                light.range=Mathf.Max(6,new Vector2(map.HalfSize.x/columns,map.HalfSize.y/rows).magnitude*1.8f);
                light.shadows=LightShadows.None;light.renderMode=LightRenderMode.Auto;
            }
        }

        bool FindClearMount(SandboxMap map,ref Vector3 local)
        {
            var initial=local;
            for(int attempt=0;attempt<25;attempt++)
            {
                var offset=attempt==0?Vector3.zero:new Vector3(((attempt-1)%5-2)*.4f,0,((attempt-1)/5-2)*.4f);
                var candidate=initial+offset;
                if(Mathf.Abs(candidate.x)>map.HalfSize.x-.25f || Mathf.Abs(candidate.z)>map.HalfSize.y-.25f)continue;
                if(map.WalkBoundary!=null && !PlanWalkBoundary.Contains(map.WalkBoundary,new Vector2(candidate.x,candidate.z),.2f))continue;
                int count=Physics.OverlapSphereNonAlloc(map.transform.TransformPoint(candidate),.18f,overlaps,~0,QueryTriggerInteraction.Ignore);
                bool clear=count<overlaps.Length;
                for(int i=0;i<count;i++)
                    if(!overlaps[i].transform.IsChildOf(transform) && SandboxCollision.Solid(overlaps[i])){clear=false;break;}
                if(clear){local=candidate;return true;}
            }
            return false;
        }

        Material MaterialFor(string name,Color color)
        {
            var material=new Material(Shader.Find("Standard"));material.name=name;material.color=color;
            material.SetFloat("_Glossiness",.2f);return material;
        }
        GameObject Part(string name,PrimitiveType type,Vector3 position,Vector3 scale,Material material)
        {
            var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(transform,false);
            go.transform.localPosition=position;go.transform.localScale=scale;
            go.GetComponent<Renderer>().sharedMaterial=material;return go;
        }
        void OnDestroy()
        {
            if(ceilingMaterial)Destroy(ceilingMaterial);
            if(trimMaterial)Destroy(trimMaterial);
            if(lampMaterial)Destroy(lampMaterial);
        }
    }
}
