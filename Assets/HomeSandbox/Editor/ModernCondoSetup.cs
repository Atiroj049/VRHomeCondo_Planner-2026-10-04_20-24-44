using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HomeSandbox.Editor
{
    public static class ModernCondoSetup
    {
        public const string Path="Assets/HomeSandbox/Scenes/ModernCondo.unity";
        static Material white,oak,stone,black,tile;
        static GameObject architecture;
        public static void Create()
        {
            if(System.IO.File.Exists(Path)) { EditorSceneManager.OpenScene(Path); return; }
            var current=SceneManager.GetActiveScene(); if(current.isDirty) EditorSceneManager.SaveScene(current);
            var scene=EditorSceneManager.OpenScene(SandboxSetup.ScenePath);
            EditorSceneManager.SaveScene(scene,Path,true); scene=EditorSceneManager.OpenScene(Path);
            white=SandboxSetup.Mat("Modern warm white",new Color(.8f,.79f,.74f));
            oak=SandboxSetup.Mat("Modern oak",new Color(.43f,.30f,.19f));
            stone=SandboxSetup.Mat("Modern stone",new Color(.4f,.43f,.43f));
            black=SandboxSetup.Mat("Modern charcoal",new Color(.055f,.07f,.075f));
            tile=SandboxSetup.Mat("Bathroom porcelain",new Color(.64f,.66f,.64f));
            var room=Object.FindFirstObjectByType<RoomSandbox>(); room.HalfSize=new Vector2(6,5);
            var player=Object.FindFirstObjectByType<SandboxInput>();
            Object.DestroyImmediate(GameObject.Find("Condo - 48 square metres"));
            foreach(var item in room.FurnitureRoot.GetComponentsInChildren<FurnitureItem>()) Object.DestroyImmediate(item.gameObject);
            room.Items.Clear();
            var interior=new GameObject("MODERN RESIDENCE - 2 BED / 2 BATH");
            architecture=new GameObject("Architecture and built-in fixtures"); architecture.transform.SetParent(interior.transform);
            room.FurnitureRoot.SetParent(interior.transform);
            Box("Oak floor",new Vector3(0,-.1f,0),new Vector3(12,.2f,10),oak,false);
            // Full-height walls, with open 1.2 m doorways; no hidden collision across openings.
            Wall("North exterior",new Vector3(0,1.5f,5),new Vector3(12,3,.14f));
            Wall("South exterior",new Vector3(0,1.5f,-5),new Vector3(12,3,.14f));
            Wall("West exterior",new Vector3(-6,1.5f,0),new Vector3(.14f,3,10));
            Wall("East exterior",new Vector3(6,1.5f,0),new Vector3(.14f,3,10));
            Wall("Bedroom 1 corridor wall",new Vector3(-1,1.5f,3),new Vector3(.14f,3,4));
            Wall("Bedroom 2 corridor wall",new Vector3(1,1.5f,3),new Vector3(.14f,3,4));
            DoorWall("Bedroom 1",-6,-1,1,-2);
            DoorWall("Bedroom 2",1,6,1,2);
            DoorWall("Bathroom 1",-6,-3,-1.5f,-4.3f);
            DoorWall("Bathroom 2",3,6,-1.5f,4.3f);
            Wall("Bath 1 side",new Vector3(-3,1.5f,-.25f),new Vector3(.14f,3,2.5f));
            Wall("Bath 2 side",new Vector3(3,1.5f,-.25f),new Vector3(.14f,3,2.5f));
            AddBedroom(room,-3.7f,"BEDROOM 01 / MASTER"); AddBedroom(room,3.7f,"BEDROOM 02 / GUEST");
            Bathroom(-4.5f,"BATHROOM 01"); Bathroom(4.5f,"BATHROOM 02");
            Kitchen();
            room.Add(0,new Vector3(-4,0,-4.25f),Quaternion.Euler(0,180,0));
            room.Add(2,new Vector3(-4,0,-2.85f),Quaternion.identity);
            room.Add(1,new Vector3(-2.5f,0,-3),Quaternion.Euler(0,90,0));
            Box("Living rug",new Vector3(-4,.008f,-3.2f),new Vector3(3.4f,.015f,2.8f),white,false);
            room.Add(3,new Vector3(1.5f,0,-3),Quaternion.identity);
            room.Add(4,new Vector3(1.5f,0,-3.85f),Quaternion.Euler(0,180,0));
            room.Add(4,new Vector3(1.5f,0,-2.15f),Quaternion.identity);
            var catalog=GameObject.Find("Furniture catalog - point and click"); catalog.transform.SetParent(interior.transform);
            catalog.transform.SetPositionAndRotation(new Vector3(-.5f,1.55f,-4.86f),Quaternion.Euler(0,180,0));
            SandboxSetup.Button(catalog,"MAIN MENU",new Vector3(.9f,1.04f,-.07f),new Vector2(.7f,.22f),7,0,black);
            room.StatusLabel=SandboxSetup.Label(catalog,"",new Vector3(-1.2f,-1.35f,-.07f),.038f,Color.white);
            var welcome=new GameObject("Welcome screen - VR"); welcome.transform.position=new Vector3(0,1.6f,-6);
            FurnitureCatalog.Part(welcome,"Welcome panel",Vector3.zero,new Vector3(3.5f,2.2f,.06f),black);
            SandboxSetup.Label(welcome,"HOME / SANDBOX",new Vector3(-1.5f,.85f,-.06f),.12f,Color.white);
            SandboxSetup.Label(welcome,"MODERN RESIDENCE\n\n2 BEDROOMS / 2 BATHROOMS\nBUILT-IN KITCHEN / 120 SQ M",new Vector3(-1.5f,.42f,-.06f),.065f,new Color(.85f,.75f,.6f));
            SandboxSetup.Button(welcome,"ENTER RESIDENCE  >",new Vector3(0,-.57f,-.07f),new Vector2(2.8f,.42f),10,0,oak);
            SandboxSetup.Label(welcome,"Point with right controller and press trigger",new Vector3(-1.5f,-.9f,-.07f),.041f,Color.white);
            var flow=room.gameObject.AddComponent<StartScreen>(); flow.Interior=interior; flow.Welcome=welcome; flow.Player=player; room.StartScreen=flow;
            player.transform.position=new Vector3(0,0,-8); player.transform.rotation=Quaternion.identity;
            interior.SetActive(false); welcome.SetActive(true); room.Refresh();
            RenderSettings.ambientLight=new Color(.53f,.56f,.59f);
            var sun=Object.FindFirstObjectByType<Light>(); if(sun) sun.intensity=.8f;
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Path,true)}; AssetDatabase.SaveAssets();
            EditorApplication.ExecuteMenuItem("Window/General/Game");
        }
        static GameObject Box(string name,Vector3 p,Vector3 size,Material mat,bool obstacle=true)
        {
            var go=FurnitureCatalog.Part(architecture,name,p,size,mat); go.GetComponent<Collider>().enabled=true;
            if(obstacle) go.AddComponent<RoomObstacle>(); return go;
        }
        static void Wall(string name,Vector3 p,Vector3 size) { Box(name,p,size,white); }
        static void DoorWall(string name,float min,float max,float z,float door)
        {
            float left=door-.6f,right=door+.6f;
            Wall(name+" left partition",new Vector3((min+left)/2,1.5f,z),new Vector3(left-min,3,.14f));
            Wall(name+" right partition",new Vector3((right+max)/2,1.5f,z),new Vector3(max-right,3,.14f));
            Wall(name+" lintel",new Vector3(door,2.7f,z),new Vector3(1.2f,.6f,.14f));
            SandboxSetup.Label(architecture,name.ToUpper(),new Vector3(door-.55f,2.72f,z-.085f),.046f,new Color(.14f,.2f,.2f));
        }
        static void AddBedroom(RoomSandbox room,float x,string name)
        {
            room.Add(5,new Vector3(x,0,3.65f),Quaternion.identity);
            room.Add(6,new Vector3(x+(x<0?-1.25f:1.25f),0,1.8f),Quaternion.identity);
            Box(name+" headboard",new Vector3(x,1,4.86f),new Vector3(2.8f,2,.08f),oak);
            Box(name+" bedside",new Vector3(x-1.25f,.25f,4),new Vector3(.5f,.5f,.5f),stone);
            Box(name+" window",new Vector3(x,2.35f,4.9f),new Vector3(2,.7f,.04f),tile,false);
        }
        static void Bathroom(float x,string name)
        {
            Box(name+" tile floor",new Vector3(x,.008f,-.25f),new Vector3(2.85f,.015f,2.35f),tile,false);
            Box(name+" vanity",new Vector3(x-.85f,.4f,.57f),new Vector3(.9f,.8f,.65f),oak);
            Box(name+" basin",new Vector3(x-.85f,.84f,.57f),new Vector3(.85f,.1f,.6f),white);
            Box(name+" faucet",new Vector3(x-.85f,1,.8f),new Vector3(.05f,.28f,.05f),black);
            Box(name+" mirror",new Vector3(x-.85f,1.6f,.9f),new Vector3(.85f,.8f,.035f),stone,false);
            Box(name+" toilet pedestal",new Vector3(x-.2f,.2f,.15f),new Vector3(.4f,.4f,.55f),white);
            Box(name+" toilet seat",new Vector3(x-.2f,.43f,.12f),new Vector3(.48f,.08f,.65f),white);
            Box(name+" cistern",new Vector3(x-.2f,.65f,.57f),new Vector3(.48f,.6f,.2f),white);
            Box(name+" shower tray",new Vector3(x+.86f,.04f,.38f),new Vector3(.95f,.08f,1),stone);
            Box(name+" shower rail",new Vector3(x+1,1.55f,.88f),new Vector3(.035f,1.4f,.035f),black);
            Box(name+" shower head",new Vector3(x+1,2.22f,.73f),new Vector3(.25f,.035f,.32f),black);
            Box(name+" screen frame",new Vector3(x+.34f,1.1f,.38f),new Vector3(.025f,2.2f,1),black);
        }
        static void Kitchen()
        {
            for(int i=0;i<4;i++)
            {
                float x=2.7f+i*.8f;
                Box("Built-in base cabinet "+i,new Vector3(x,.43f,-4.55f),new Vector3(.77f,.86f,.7f),oak);
                Box("Handle "+i,new Vector3(x,.74f,-4.18f),new Vector3(.4f,.025f,.035f),black);
                Box("Upper cabinet "+i,new Vector3(x,2.05f,-4.72f),new Vector3(.77f,.8f,.4f),white);
            }
            Box("Continuous quartz worktop",new Vector3(3.9f,.91f,-4.55f),new Vector3(3.3f,.08f,.76f),white);
            Box("Stone backsplash",new Vector3(3.9f,1.3f,-4.9f),new Vector3(3.3f,.7f,.04f),stone);
            Box("Sink inset",new Vector3(2.9f,.958f,-4.55f),new Vector3(.58f,.015f,.43f),black);
            Box("Kitchen tap",new Vector3(2.9f,1.12f,-4.82f),new Vector3(.05f,.34f,.05f),stone);
            Box("Induction hob",new Vector3(4.3f,.96f,-4.55f),new Vector3(.64f,.02f,.5f),black);
            Box("Oven front",new Vector3(4.3f,.43f,-4.185f),new Vector3(.62f,.48f,.025f),black);
            Box("Fridge",new Vector3(5.48f,1.05f,-3.45f),new Vector3(.8f,2.1f,.85f),stone);
            Box("Fridge handle",new Vector3(5.1f,1.2f,-2.99f),new Vector3(.035f,.6f,.04f),black);
        }
    }
}
