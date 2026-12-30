using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace HomeSandbox
{
    public sealed class CondoExterior : MonoBehaviour
    {
        public const int FloorNumber=6;
        public const float StreetHeight=-15f;
        readonly List<Material> materials=new List<Material>();
        Material wall,stone,asphalt,grass,white,wood,glass;
        Transform city;
        readonly Dictionary<Material,Material> cityMaterials=new Dictionary<Material,Material>();
        Mesh skylineWindows,streetGlow;
        float entranceX,entranceZ;
        public static void Ensure(SandboxMap map,SandboxInput player)
        {
            if(map.GetComponentInChildren<CondoExterior>(true))return;
            var library=Resources.Load<ExteriorCityLibrary>("ExteriorCityLibrary");
            if(!library)return;
            var go=new GameObject("Condo floor 6 / city and corridor");go.transform.SetParent(map.transform,false);
            go.AddComponent<CondoExterior>().Build(map,player,library);
        }
        Material Mat(string name,Color color)
        {
            var m=new Material(Shader.Find("Standard")){name=name,color=color};m.SetFloat("_Glossiness",.18f);materials.Add(m);return m;
        }
        GameObject Box(string name,Vector3 position,Vector3 size,Material mat,bool solid=false,Transform parent=null)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent?parent:transform,false);
            g.transform.localPosition=position;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;
            g.GetComponent<Collider>().enabled=solid;if(solid)g.AddComponent<RoomObstacle>();return g;
        }
        void Build(SandboxMap map,SandboxInput player,ExteriorCityLibrary kit)
        {
            wall=Mat("Exterior warm plaster",new Color(.76f,.76f,.70f));stone=Mat("Pavement",new Color(.55f,.57f,.55f));
            asphalt=Mat("City road",new Color(.12f,.14f,.15f));grass=Mat("City green",new Color(.27f,.40f,.23f));
            white=Mat("Road marking and frames",new Color(.90f,.90f,.83f));wood=Mat("Condo entrance wood",new Color(.32f,.20f,.12f));
            glass=Mat("Condo view glass",new Color(.72f,.86f,.92f,.10f));glass.SetFloat("_Mode",3);
            glass.SetInt("_SrcBlend",(int)BlendMode.One);glass.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
            glass.SetInt("_ZWrite",0);glass.EnableKeyword("_ALPHAPREMULTIPLY_ON");glass.renderQueue=3000;
            float x=map.HalfSize.x,z=map.HalfSize.y;
            entranceZ=-z;
            BuildCity(kit,Mathf.Max(34,Mathf.Max(x,z)*2+22));
            int floorNumber=map.CondoFloor==0?FloorNumber:Mathf.Clamp(map.CondoFloor,2,30);
            float streetLevel=map.GroundLevelHouse?0f:-3f*(floorNumber-1);
            city.localPosition=Vector3.up*(streetLevel-StreetHeight);
            gameObject.name=map.GroundLevelHouse?"House / ground level":"Condo floor "+floorNumber+" / exterior";
            // Floors below establish an actual sixth-floor viewpoint without moving furniture coordinates.
            if(!map.GroundLevelHouse)
            {
                Box("Condo floors below",new Vector3(0,streetLevel/2-.05f,0),new Vector3(x*2,-streetLevel,z*2),wall);
                for(int floor=1;floor<floorNumber;floor++)Box("Floor facade band",new Vector3(0,-floor*3,0),new Vector3(x*2+.18f,.13f,z*2+.18f),stone);
            }
            if(UsesPresetCorridor(map))
            {
                var boundaries=new List<Transform>();
                foreach(var t in map.GetComponentsInChildren<Transform>(true))
                    if(t.name=="Exterior X"||t.name=="Exterior Z"||t.name=="North exterior"||t.name=="South exterior"||t.name=="West exterior"||t.name=="East exterior")boundaries.Add(t);
                foreach(var t in boundaries)
                {
                    if(t.localPosition.z< -z+.1f && t.localScale.x>1)Entrance(t,map,player);
                    else Window(t);
                }
                Corridor(map);
            }
            gameObject.AddComponent<CondoNightLighting>().Initialize();
        }
        GameObject CityBox(string name,Vector3 position,Vector3 size,Material material)
        { return Box(name,position,size,material,false,city); }
        void BuildCity(ExteriorCityLibrary kit,float block)
        {
            city=new GameObject("Dense city scenery").transform;city.SetParent(transform,false);
            float extent=block*2.5f;
            CityBox("City ground",new Vector3(0,StreetHeight-.2f,0),new Vector3(extent*2,.2f,extent*2),grass);
            asphalt.SetFloat("_Glossiness",.7f);
            var curbLight=Mat("Warm street lamps",new Color(1,.84f,.54f));
            curbLight.EnableKeyword("_EMISSION");curbLight.SetColor("_EmissionColor",new Color(1,.74f,.35f)*2);
            // Regular city blocks, with real prefab detail only in the near district.
            for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)
            {
                if(i==0 && j==0)continue;
                int seed=(i+2)*7+j+2;
                float scale=.44f+(seed%4)*.07f;
                Place(kit.Towers[(seed+1)%kit.Towers.Length],new Vector3(i*block,StreetHeight,j*block),seed%4*90,scale);
                Place(kit.Trees[seed%kit.Trees.Length],new Vector3(i*block-11,StreetHeight,j*block-10),seed*31,.55f);
                Place(kit.Trees[(seed+1)%kit.Trees.Length],new Vector3(i*block+10,StreetHeight,j*block+11),seed*17,.48f);
                if(Mathf.Abs(i)+Mathf.Abs(j)==1)
                    Place(kit.Houses[seed%kit.Houses.Length],new Vector3(i*block+10,StreetHeight,j*block-10),seed%4*90,.65f);
            }
            for(int lane=-2;lane<=1;lane++)for(int axis=0;axis<2;axis++)
            {
                float across=(lane+.5f)*block;
                CityBox("City avenue",axis==0?new Vector3(across,StreetHeight-.045f,0):new Vector3(0,StreetHeight-.045f,across),axis==0?new Vector3(8,.08f,block*4):new Vector3(block*4,.08f,8),asphalt);
                foreach(float side in new[]{-1f,1f})
                    for(int segment=-2;segment<=2;segment++)
                        CityBox("Avenue pavement",axis==0?new Vector3(across+side*5,StreetHeight+.03f,segment*block):new Vector3(segment*block,StreetHeight+.03f,across+side*5),axis==0?new Vector3(2,.14f,block-8):new Vector3(block-8,.14f,2),stone);
                for(int dash=-9;dash<=9;dash++)
                {
                    float along=dash*7;
                    if(Mathf.Abs(Mathf.Repeat(along+block/2,block)-block/2)>block/2-5)continue;
                    CityBox("Road centre dash",axis==0?new Vector3(across,StreetHeight+.006f,along):new Vector3(along,StreetHeight+.006f,across),axis==0?new Vector3(.12f,.012f,3):new Vector3(3,.012f,.12f),white);
                }
            }
            // Four shadow-free lights serve the closest junctions; distant lamps are emissive.
            var glowVertices=new List<Vector3>();var glowUV=new List<Vector2>();var glowTriangles=new List<int>();
            foreach(float sx in new[]{-1f,1f})foreach(float sz in new[]{-1f,1f})
            {
                float crossX=sx*block/2,crossZ=sz*block/2;
                for(int stripe=-3;stripe<=3;stripe++)
                    CityBox("Pedestrian crossing",new Vector3(crossX+stripe*.85f,StreetHeight+.012f,crossZ+sz*6),new Vector3(.45f,.015f,2.3f),white);
                for(int pole=0;pole<4;pole++)
                {
                    var p=new Vector3(crossX+sx*5.3f,StreetHeight,crossZ+(pole-1)*9);
                    Place(kit.StreetLamp,p,90,.95f);
                    CityBox("Lamp glow",p+new Vector3(0,3.68f,0),new Vector3(.32f,.12f,.32f),curbLight);
                    var pool=p+new Vector3(-sx*3.8f,.16f,0);int n=glowVertices.Count;
                    glowVertices.Add(pool+new Vector3(-5,0,-5));glowVertices.Add(pool+new Vector3(-5,0,5));
                    glowVertices.Add(pool+new Vector3(5,0,5));glowVertices.Add(pool+new Vector3(5,0,-5));
                    glowUV.Add(new Vector2(0,0));glowUV.Add(new Vector2(0,1));glowUV.Add(new Vector2(1,1));glowUV.Add(new Vector2(1,0));
                    glowTriangles.Add(n);glowTriangles.Add(n+1);glowTriangles.Add(n+2);glowTriangles.Add(n);glowTriangles.Add(n+2);glowTriangles.Add(n+3);
                    if(pole==1)
                    {
                        var go=new GameObject("Closest street light");go.transform.SetParent(city,false);go.transform.localPosition=p+Vector3.up*3.5f;
                        var light=go.AddComponent<Light>();light.type=LightType.Point;light.color=new Color(1,.79f,.52f);light.intensity=2;light.range=12;light.shadows=LightShadows.None;
                    }
                }
                Place(kit.Bench,new Vector3(sx*10,StreetHeight,sz*10),sx<0?90:-90,.8f);
                Place(kit.Trees[0],new Vector3(sx*11,StreetHeight,sz*8),0,.65f);
            }
            streetGlow=new Mesh{name="Street lamp pools"};streetGlow.SetVertices(glowVertices);streetGlow.SetUVs(0,glowUV);streetGlow.SetTriangles(glowTriangles,0);streetGlow.RecalculateBounds();
            var pools=new GameObject("Warm pavement light pools");pools.transform.SetParent(city,false);pools.AddComponent<MeshFilter>().sharedMesh=streetGlow;
            var glowMaterial=new Material(Resources.Load<Shader>("CondoStreetGlow"));materials.Add(glowMaterial);
            var glowRenderer=pools.AddComponent<MeshRenderer>();glowRenderer.sharedMaterial=glowMaterial;glowRenderer.shadowCastingMode=ShadowCastingMode.Off;glowRenderer.receiveShadows=false;
            BuildBorderBlocks(block);
            // All scenery is fixed, opaque geometry with shared materials; no work per frame.
            var batchable=new List<GameObject>();
            foreach(var filter in city.GetComponentsInChildren<MeshFilter>())
                if(filter.sharedMesh && filter.sharedMesh.isReadable && filter.GetComponent<MeshRenderer>())batchable.Add(filter.gameObject);
            StaticBatchingUtility.Combine(batchable.ToArray(),city.gameObject);
        }
        void BuildBorderBlocks(float block)
        {
            var facade=Mat("Border dark facades",new Color(.17f,.19f,.23f));
            var litWindow=Mat("Border warm windows",new Color(.83f,.80f,.69f));
            litWindow.EnableKeyword("_EMISSION");litWindow.SetColor("_EmissionColor",new Color(.83f,.80f,.69f));
            var vertices=new List<Vector3>();var triangles=new List<int>();
            // Just one inexpensive border around the eight detailed nearby blocks.
            for(int i=-2;i<=2;i++)for(int j=-2;j<=2;j++)
            {
                if(Mathf.Abs(i)<=1 && Mathf.Abs(j)<=1)continue;
                int seed=(i+4)*11+j+4;float height=18+seed%10*3;
                var centre=new Vector3(i*block,StreetHeight,j*block);
                CityBox("Simple border city block",centre+Vector3.up*height/2,new Vector3(19,height,19),facade);
                for(int face=0;face<2;face++)
                {
                    float sign=face==0?(i>=0?-1:1):(j>=0?-1:1);
                    Vector3 normal=face==0?new Vector3(sign,0,0):new Vector3(0,0,sign);
                    Vector3 right=Vector3.Cross(Vector3.up,normal);
                    for(int floor=0;floor<(int)(height/3);floor++)for(int column=0;column<6;column++)
                    {
                        if((seed+floor*7+column*3+face)%5==0)continue;
                        var p=centre+normal*9.52f+right*((column-2.5f)*2.8f)+Vector3.up*(floor*3+1.6f);
                        int n=vertices.Count;var u=right*.9f;var v=Vector3.up*.75f;
                        vertices.Add(p-u-v);vertices.Add(p-u+v);vertices.Add(p+u+v);vertices.Add(p+u-v);
                        triangles.Add(n);triangles.Add(n+2);triangles.Add(n+1);triangles.Add(n);triangles.Add(n+3);triangles.Add(n+2);
                    }
                }
            }
            skylineWindows=new Mesh{name="Border city windows"};
            if(vertices.Count>65535)skylineWindows.indexFormat=IndexFormat.UInt32;
            skylineWindows.SetVertices(vertices);skylineWindows.SetTriangles(triangles,0);skylineWindows.RecalculateNormals();skylineWindows.RecalculateBounds();
            var go=new GameObject("Border window lights");go.transform.SetParent(city,false);go.AddComponent<MeshFilter>().sharedMesh=skylineWindows;
            var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=litWindow;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
        }
        void Place(GameObject prefab,Vector3 position,float yaw,float scale)
        {
            if(!prefab)return;
            var g=Instantiate(prefab,city);g.transform.localPosition=Vector3.zero;g.transform.localRotation=Quaternion.Euler(0,yaw,0);g.transform.localScale*=scale;
            foreach(var c in g.GetComponentsInChildren<Collider>(true))c.enabled=false;
            foreach(var l in g.GetComponentsInChildren<Light>(true))l.enabled=false;
            var rs=g.GetComponentsInChildren<Renderer>(true);if(rs.Length==0)return;
            var b=rs[0].bounds;foreach(var r in rs)
            {
                b.Encapsulate(r.bounds);r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
                r.lightmapIndex=-1;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
                var shared=r.sharedMaterials;
                for(int i=0;i<shared.Length;i++)
                {
                    var original=shared[i];if(!original)continue;
                    if(!cityMaterials.TryGetValue(original,out var night))
                    {
                        night=new Material(original){name=original.name+" / condo night",enableInstancing=true};
                        if(night.HasProperty("_EmissionColor") && night.GetColor("_EmissionColor").maxColorComponent>0)
                        {night.EnableKeyword("_EMISSION");night.SetColor("_EmissionColor",night.GetColor("_EmissionColor")*1.35f);}
                        cityMaterials.Add(original,night);materials.Add(night);
                    }
                    shared[i]=night;
                }
                r.sharedMaterials=shared;
            }
            var centre=transform.InverseTransformPoint(new Vector3(b.center.x,b.min.y,b.center.z));
            g.transform.localPosition+=position-centre;
        }
        void Window(Transform original)
        {
            original.GetComponent<Renderer>().enabled=false;
            bool alongX=original.localScale.x>original.localScale.z;
            foreach(float side in new[]{-1f,1f})Box("Window side wall",alongX?new Vector3(side*.325f,0,0):new Vector3(0,0,side*.325f),alongX?new Vector3(.35f,1,1):new Vector3(1,1,.35f),original.GetComponent<Renderer>().sharedMaterial,false,original);
            Box("Window sill wall",new Vector3(0,-.35f,0),alongX?new Vector3(.3f,.3f,1):new Vector3(1,.3f,.3f),original.GetComponent<Renderer>().sharedMaterial,false,original);
            Box("Window upper wall",new Vector3(0,.425f,0),alongX?new Vector3(.3f,.15f,1):new Vector3(1,.15f,.3f),original.GetComponent<Renderer>().sharedMaterial,false,original);
            Box("City view glass",new Vector3(0,.075f,0),alongX?new Vector3(.3f,.55f,.12f):new Vector3(.12f,.55f,.3f),glass,false,original);
            foreach(float y in new[]{-.2f,.35f})Box("Window horizontal frame",new Vector3(0,y,0),alongX?new Vector3(.3f,.018f,1.2f):new Vector3(1.2f,.018f,.3f),white,false,original);
            foreach(float side in new[]{-1f,0f,1f})Box("Window vertical frame",alongX?new Vector3(side*.15f,.075f,0):new Vector3(0,.075f,side*.15f),alongX?new Vector3(.007f,.532f,1.2f):new Vector3(1.2f,.532f,.007f),white,false,original);
            // Original full wall collider stays solid across the glass.
        }
        void Entrance(Transform original,SandboxMap map,SandboxInput player)
        {
            original.GetComponent<Renderer>().enabled=false;original.GetComponent<Collider>().enabled=false;
            var centre=map.transform.InverseTransformPoint(original.position);
            entranceX=centre.x;entranceZ=centre.z;
            float half=original.localScale.x/2,width=1.25f,height=original.localScale.y,depth=original.localScale.z;
            foreach(float side in new[]{-1f,1f})Box("Entrance side wall",new Vector3(entranceX+side*(half+width/2)/2,centre.y,entranceZ),new Vector3(half-width/2,height,depth),original.GetComponent<Renderer>().sharedMaterial,true);
            PlanDoor.Build(gameObject,new PlanDoorData{opening=new Rect(entranceX-width/2,entranceZ-depth/2,width,depth),confirmed=true,passageWidth=width,positiveSide=false},wood,wall,player);
            Label("602",new Vector3(entranceX,2.45f,entranceZ+.1f));
        }
        public static bool UsesPresetCorridor(SandboxMap map)
        {
            return map.Id!=null && !map.Id.StartsWith("plan-");
        }
        void Corridor(SandboxMap map)
        {
            float z=entranceZ-1.5f,width=map.HalfSize.x*2+6;
            Box("Condo corridor floor",new Vector3(0,-.09f,z),new Vector3(width,.18f,3),stone,true);
            Box("Condo corridor ceiling",new Vector3(0,3.06f,z),new Vector3(width,.12f,3),wall,true);
            Box("Corridor opposite wall",new Vector3(0,1.5f,z-1.5f),new Vector3(width,3,.14f),wall,true);
            Box("Corridor skirting",new Vector3(0,.12f,z-1.39f),new Vector3(width,.24f,.035f),wood);
            Label("FLOOR 6",new Vector3(0,2.3f,z-1.39f));
            foreach(float side in new[]{-1f,1f})
            {
                Box("Neighbour entrance",new Vector3(side*4,1.1f,z-1.41f),new Vector3(1.1f,2.2f,.05f),wood);
                Label(side<0?"601":"603",new Vector3(side*4,2.45f,z-1.36f));
                Box("Corridor end",new Vector3(side*width/2,1.5f,z),new Vector3(.14f,3,3),wall,true);
                var light=new GameObject("Corridor light");light.transform.SetParent(transform,false);light.transform.localPosition=new Vector3(side*3,2.7f,z);
                var l=light.AddComponent<Light>();l.type=LightType.Point;l.range=6;l.intensity=1;l.color=new Color(1,.94f,.85f);l.shadows=LightShadows.None;
                Box("Corridor ceiling fixture",new Vector3(side*3,2.975f,z),new Vector3(.7f,.035f,.3f),white);
            }
        }
        void Label(string text,Vector3 position)
        {
            var go=new GameObject("Corridor sign "+text);go.transform.SetParent(transform,false);go.transform.localPosition=position;
            go.transform.localRotation=Quaternion.Euler(0,180,0);var mesh=go.AddComponent<TextMesh>();
            mesh.text=text;mesh.fontSize=48;mesh.characterSize=.08f;mesh.anchor=TextAnchor.MiddleCenter;mesh.color=new Color(.16f,.19f,.19f);
            var renderer=go.GetComponent<Renderer>();
            var material=new Material(Shader.Find("HomeSandbox/VRDesktopSurface"));
            material.mainTexture=renderer.sharedMaterial.mainTexture;material.color=mesh.color;
            materials.Add(material);renderer.sharedMaterial=material;
        }
        void OnDestroy(){foreach(var m in materials)if(m)Destroy(m);if(skylineWindows)Destroy(skylineWindows);if(streetGlow)Destroy(streetGlow);}
    }
}
