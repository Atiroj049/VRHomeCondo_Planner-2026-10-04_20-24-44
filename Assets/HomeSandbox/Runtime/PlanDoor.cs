using UnityEngine;
namespace HomeSandbox
{
    public sealed class PlanDoor : MonoBehaviour
    {
        Transform pivot;
        BoxCollider leaf;
        SandboxInput player;
        float angle,target,swing;
        readonly Collider[] hits=new Collider[32];
        public void Toggle() { target=Mathf.Abs(target)>.1f?0:swing; }
        public static void Build(GameObject root,PlanDoorData data,Material wood,Material frame,SandboxInput player)
        {
            var go=new GameObject("Door / click or trigger to open");go.transform.SetParent(root.transform,false);
            var h=data.Hinge;go.transform.localPosition=new Vector3(h.x,0,h.y);go.transform.localRotation=Quaternion.Euler(0,data.ClosedYaw,0);
            var door=go.AddComponent<PlanDoor>();door.player=player;door.swing=data.SwingYaw;
            float length=data.PassageWidth;
            if(data.Length>length+.001f)
                Part(go,"Wall beside door",new Vector3((length+data.Length)/2,1.4f,0),new Vector3(data.Length-length,2.8f,.12f),frame);
            Part(go,"Hinge jamb",new Vector3(.025f,1.1f,0),new Vector3(.05f,2.2f,.14f),frame);
            Part(go,"Latch jamb",new Vector3(length-.025f,1.1f,0),new Vector3(.05f,2.2f,.14f),frame);
            Part(go,"Header",new Vector3(length/2,2.16f,0),new Vector3(length,.08f,.14f),frame);
            Part(go,"Above door",new Vector3(length/2,2.5f,0),new Vector3(length,.6f,.12f),frame);
            door.pivot=new GameObject("Hinge").transform;door.pivot.SetParent(go.transform,false);door.pivot.localPosition=new Vector3(.055f,0,0);
            var leaf=Part(door.pivot.gameObject,"Door leaf",new Vector3((length-.11f)/2,1.07f,0),new Vector3(length-.11f,2.1f,.045f),wood);
            door.leaf=leaf.GetComponent<BoxCollider>();
            for(int side=-1;side<=1;side+=2)
            {
                float spindleX=length-.19f;
                var mount=FurnitureCatalog.Part(door.pivot.gameObject,"Handle mount",new Vector3(spindleX,1.02f,side*.043f),new Vector3(.035f,.045f,.043f),frame);
                var lever=FurnitureCatalog.Part(door.pivot.gameObject,"Handle lever",new Vector3(spindleX-.045f,1.02f,side*.074f),new Vector3(.125f,.024f,.022f),frame);
                mount.GetComponent<Collider>().enabled=false;
                lever.GetComponent<Collider>().enabled=false;
            }
        }
        static GameObject Part(GameObject parent,string name,Vector3 p,Vector3 size,Material material)
        { var go=FurnitureCatalog.Part(parent,name,p,size,material);go.GetComponent<Collider>().enabled=true;go.AddComponent<RoomObstacle>();return go; }
        void Update()
        {
            if(Mathf.Abs(angle-target)<.01f) return;
            // Small angular substeps prevent a fast frame from skipping a nearby person/object.
            float next=Mathf.MoveTowards(angle,target,100*Mathf.Min(Time.deltaTime,.05f));
            int steps=Mathf.Max(1,Mathf.CeilToInt(Mathf.Abs(next-angle)));
            float increment=(next-angle)/steps;
            for(int s=0;s<steps;s++)
            {
                pivot.localRotation=Quaternion.Euler(0,angle+increment,0);
                if(Blocked()) { pivot.localRotation=Quaternion.Euler(0,angle,0);target=angle;player.Room.Message("Door blocked. Move clear and click again.");return; }
                angle+=increment;
            }
        }
        bool Blocked()
        {
            var local=leaf.transform.InverseTransformPoint(player.View.transform.position);
            if(Mathf.Abs(local.x)<.5f+.3f/leaf.transform.lossyScale.x && Mathf.Abs(local.z)<.5f+.3f/leaf.transform.lossyScale.z) return true;
            Vector3 half=Vector3.Scale(leaf.size,leaf.transform.lossyScale)*.48f;
            int count=Physics.OverlapBoxNonAlloc(leaf.transform.TransformPoint(leaf.center),half,hits,leaf.transform.rotation,~0,QueryTriggerInteraction.Ignore);
            if(count==hits.Length) return true;
            for(int i=0;i<count;i++) if(!hits[i].transform.IsChildOf(transform) && (hits[i].GetComponent<RoomObstacle>() || hits[i].GetComponentInParent<FurnitureItem>())) return true;
            return false;
        }
    }
}
