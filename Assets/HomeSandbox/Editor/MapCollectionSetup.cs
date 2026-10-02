using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace HomeSandbox.Editor
{
    public static class MapCollectionSetup
    {
        public const string ScenePath="Assets/HomeSandbox/Scenes/MapCollection.unity";
        static GameObject architecture;
        static Material wall,wood,stone,dark;
        [MenuItem("Home Sandbox/Open Map Collection")]
        public static void Open() { if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath); }
        public static void Create()
        {
            if(File.Exists(ScenePath)) { Open(); return; }
            var old=SceneManager.GetActiveScene(); if(old.isDirty) EditorSceneManager.SaveScene(old);
            var scene=EditorSceneManager.OpenScene(ModernCondoSetup.Path);
            EditorSceneManager.SaveScene(scene,ScenePath,true); scene=EditorSceneManager.OpenScene(ScenePath);
            var flow=Object.FindFirstObjectByType<StartScreen>(); var room=flow.Player.Room;
            var modernRoot=flow.Interior;
            var catalog=FindChild(modernRoot.transform,"Furniture catalog - point and click");
            var collection=new GameObject("Map collection - one active map");
            modernRoot.transform.SetParent(collection.transform); catalog.SetParent(collection.transform);
            flow.Interior=collection; flow.SharedCatalog=catalog;
            var modern=modernRoot.AddComponent<SandboxMap>();
            modern.Id="modern-condo"; modern.Title="Modern Residence"; modern.Description="120 m² · 2 bed / 2 bath\nBuilt-in kitchen";
            modern.HalfSize=new Vector2(6,5); modern.Spawn=new Vector3(0,0,-4); modern.Furniture=room.FurnitureRoot;
            modernRoot.SetActive(false);
            wall=SandboxSetup.Mat("Japandi plaster",new Color(.85f,.83f,.75f));
            wood=SandboxSetup.Mat("Japandi pale oak",new Color(.65f,.51f,.34f));
            stone=SandboxSetup.Mat("Soft stone",new Color(.49f,.52f,.48f));
            dark=SandboxSetup.Mat("Collection graphite",new Color(.065f,.095f,.10f));
            var japandi=NewMap(collection,room,"japandi-suite","Japandi Suite","80 m² · 1 bed / 1 bath\nWarm wood & quiet tones",new Vector2(5,4));
            Partition(-5,-.5f,.5f,-1.4f,3,"Bedroom");
            Box("Bedroom side",new Vector3(-.5f,1.5f,2.25f),new Vector3(.14f,3,3.5f),wall);
            Partition(2,5,1.3f,3,3,"Bathroom");
            Box("Bathroom side",new Vector3(2,1.5f,2.65f),new Vector3(.14f,3,2.7f),wall);
            room.Add(5,new Vector3(-3.1f,0,2.65f),Quaternion.identity);
            room.Add(6,new Vector3(-3.8f,0,1),Quaternion.identity);
            room.Add(0,new Vector3(-3,0,-3.2f),Quaternion.Euler(0,180,0));
            room.Add(2,new Vector3(-3,0,-1.8f),Quaternion.identity);
            room.Add(3,new Vector3(.8f,0,-2),Quaternion.identity);
            room.Add(4,new Vector3(.8f,0,-2.9f),Quaternion.Euler(0,180,0));
            Bathroom(new Vector3(3.5f,0,2.65f)); Kitchen(4.5f,-1.8f);
            Box("Tatami rug",new Vector3(-3,.007f,-2.1f),new Vector3(3.3f,.014f,2.6f),stone,false);
            japandi.gameObject.SetActive(false);
            wall=SandboxSetup.Mat("Loft concrete",new Color(.45f,.47f,.47f));
            wood=SandboxSetup.Mat("Loft smoked oak",new Color(.28f,.22f,.17f));
            var loft=NewMap(collection,room,"urban-loft","Urban Loft","96 m² · Open sleeping zone\nStudio, work & lounge",new Vector2(6,4));
            Partition(-6,0,1,-1.25f,1.4f,"Sleeping zone");
            Partition(3,6,1.2f,4,3,"Bathroom");
            Box("Bathroom side",new Vector3(3,1.5f,2.6f),new Vector3(.14f,3,2.8f),wall);
            var brick=SandboxSetup.Mat("Loft brick",new Color(.39f,.19f,.13f));
            Box("Brick feature wall",new Vector3(-3,1.5f,3.9f),new Vector3(5.6f,3,.04f),brick);
            room.Add(5,new Vector3(-4,0,2.65f),Quaternion.identity);
            room.Add(7,new Vector3(-5,0,-.1f),Quaternion.Euler(0,90,0));
            room.Add(4,new Vector3(-4,0,-.1f),Quaternion.Euler(0,90,0));
            room.Add(0,new Vector3(-2.6f,0,-3.1f),Quaternion.Euler(0,180,0));
            room.Add(2,new Vector3(-2.6f,0,-1.7f),Quaternion.identity);
            room.Add(1,new Vector3(-.9f,0,-2),Quaternion.Euler(0,90,0));
            room.Add(3,new Vector3(2,0,-1.8f),Quaternion.identity);
            Bathroom(new Vector3(4.5f,0,2.65f)); Kitchen(5.5f,-1.8f);
            loft.gameObject.SetActive(false);
            wall=SandboxSetup.Mat("Blank gallery white",new Color(.87f,.88f,.86f)); wood=SandboxSetup.Mat("Blank gallery floor",new Color(.57f,.61f,.61f));
            var blank=NewMap(collection,room,"blank-canvas","Blank Canvas","100 m² · Empty floor plan\nBuild your own arrangement",new Vector2(5,5));
            for(int i=-4;i<=4;i++)
            {
                Box("Grid X",new Vector3(i,.003f,0),new Vector3(.008f,.006f,9.8f),stone,false);
                Box("Grid Z",new Vector3(0,.003f,i),new Vector3(9.8f,.006f,.008f),stone,false);
            }
            blank.gameObject.SetActive(false);
            flow.Maps=new[]{modern,japandi,loft,blank};
            BuildWelcome(flow);
            foreach(var map in flow.Maps) CapturePreview(map,collection,catalog);
            flow.SelectMap(0); collection.SetActive(false); flow.Welcome.SetActive(true);
            flow.Player.transform.SetPositionAndRotation(new Vector3(0,0,-8),Quaternion.identity);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}; AssetDatabase.SaveAssets();
            EditorApplication.ExecuteMenuItem("Window/General/Game");
        }
        static Transform FindChild(Transform root,string name)
        { foreach(var t in root.GetComponentsInChildren<Transform>(true)) if(t.name==name) return t; throw new System.InvalidOperationException(name); }
        static SandboxMap NewMap(GameObject collection,RoomSandbox room,string id,string title,string description,Vector2 size)
        {
            var root=new GameObject(title); root.transform.SetParent(collection.transform);
            var map=root.AddComponent<SandboxMap>(); map.Id=id; map.Title=title; map.Description=description; map.HalfSize=size; map.Spawn=new Vector3(0,0,-size.y+1.1f);
            map.Furniture=new GameObject("Furniture - "+id).transform; map.Furniture.SetParent(root.transform);
            room.FurnitureRoot=map.Furniture; room.Items.Clear();
            architecture=new GameObject("Architecture - "+id); architecture.transform.SetParent(root.transform);
            Box("Floor",new Vector3(0,-.1f,0),new Vector3(size.x*2,.2f,size.y*2),wood,false);
            foreach(float sign in new[]{-1f,1f})
            {
                Box("Exterior X",new Vector3(sign*size.x,1.5f,0),new Vector3(.14f,3,size.y*2),wall);
                Box("Exterior Z",new Vector3(0,1.5f,sign*size.y),new Vector3(size.x*2,3,.14f),wall);
            }
            return map;
        }
        static GameObject Box(string name,Vector3 position,Vector3 size,Material material,bool obstacle=true)
        {
            var go=FurnitureCatalog.Part(architecture,name,position,size,material); go.GetComponent<Collider>().enabled=true;
            if(obstacle) go.AddComponent<RoomObstacle>(); return go;
        }
        static void Partition(float min,float max,float z,float door,float height,string name)
        {
            float left=door-.6f,right=door+.6f;
            Box(name+" wall L",new Vector3((min+left)/2,height/2,z),new Vector3(left-min,height,.14f),wall);
            Box(name+" wall R",new Vector3((right+max)/2,height/2,z),new Vector3(max-right,height,.14f),wall);
            if(height>2.4f) Box(name+" lintel",new Vector3(door,2.7f,z),new Vector3(1.2f,.6f,.14f),wall);
        }
        static void Bathroom(Vector3 p)
        {
            Box("Bathroom tiles",p+new Vector3(0,.005f,0),new Vector3(2.8f,.01f,2.5f),stone,false);
            Box("Vanity",p+new Vector3(-.85f,.4f,.65f),new Vector3(.8f,.8f,.6f),wood);
            Box("Basin",p+new Vector3(-.85f,.85f,.65f),new Vector3(.8f,.1f,.6f),wall);
            Box("Mirror",p+new Vector3(-.85f,1.6f,1.1f),new Vector3(.8f,.85f,.04f),stone,false);
            Box("Toilet base",p+new Vector3(0,.2f,.55f),new Vector3(.4f,.4f,.65f),wall);
            Box("Toilet seat",p+new Vector3(0,.45f,.5f),new Vector3(.5f,.1f,.7f),wall);
            Box("Toilet cistern",p+new Vector3(0,.65f,.9f),new Vector3(.5f,.7f,.22f),wall);
            Box("Shower tray",p+new Vector3(.88f,.04f,.6f),new Vector3(.95f,.08f,1.05f),stone);
            Box("Shower rail",p+new Vector3(.9f,1.5f,1.1f),new Vector3(.035f,1.5f,.035f),dark);
            Box("Shower head",p+new Vector3(.9f,2.2f,.9f),new Vector3(.25f,.04f,.4f),dark);
        }
        static void Kitchen(float x,float z)
        {
            for(int i=0;i<3;i++)
            {
                Box("Kitchen base "+i,new Vector3(x,.42f,z+i*.8f),new Vector3(.72f,.84f,.77f),wood);
                Box("Kitchen upper "+i,new Vector3(x+.15f,2.05f,z+i*.8f),new Vector3(.42f,.8f,.77f),wall);
            }
            Box("Quartz worktop",new Vector3(x,.9f,z+.8f),new Vector3(.78f,.1f,2.45f),wall);
            Box("Hob",new Vector3(x,.96f,z+.8f),new Vector3(.55f,.025f,.6f),dark);
            Box("Sink",new Vector3(x,.96f,z+1.55f),new Vector3(.5f,.025f,.5f),stone);
            Box("Tap",new Vector3(x+.2f,1.1f,z+1.55f),new Vector3(.035f,.3f,.035f),dark);
        }
        static void BuildWelcome(StartScreen flow)
        {
            var root=flow.Welcome;
            while(root.transform.childCount>0) Object.DestroyImmediate(root.transform.GetChild(0).gameObject);
            FurnitureCatalog.Part(root,"Map selector panel",Vector3.zero,new Vector3(4.5f,2.65f,.06f),dark);
            SandboxSetup.Label(root,"CHOOSE YOUR SPACE",new Vector3(-2,.99f,-.06f),.11f,Color.white);
            for(int i=0;i<4;i++) SandboxSetup.Button(root,(i+1)+"  "+flow.Maps[i].Title,new Vector3(-1.04f+(i%2)*2.08f,.52f-(i/2)*.4f,-.07f),new Vector2(1.97f,.33f),11,i,stone);
            flow.MapLabel=SandboxSetup.Label(root,"",new Vector3(-2,-.29f,-.07f),.053f,new Color(.8f,.72f,.55f));
            SandboxSetup.Button(root,"ENTER SELECTED MAP  >",new Vector3(0,-.94f,-.07f),new Vector2(3.95f,.4f),10,0,stone);
        }
        static void CapturePreview(SandboxMap map,GameObject collection,Transform catalog)
        {
            collection.SetActive(true); catalog.gameObject.SetActive(false);
            foreach(var other in collection.GetComponentsInChildren<SandboxMap>(true)) other.gameObject.SetActive(other==map);
            var go=new GameObject("Preview camera"); var camera=go.AddComponent<Camera>();
            go.transform.SetPositionAndRotation(new Vector3(0,20,0),Quaternion.Euler(90,0,0)); camera.orthographic=true; camera.orthographicSize=map.HalfSize.y+.6f;
            camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.13f,.18f,.18f);
            var rt=new RenderTexture(600,440,24); var active=RenderTexture.active; camera.targetTexture=rt; camera.Render(); RenderTexture.active=rt;
            var image=new Texture2D(600,440,TextureFormat.RGB24,false); image.ReadPixels(new Rect(0,0,600,440),0,0); image.Apply();
            const string folder="Assets/HomeSandbox/Previews"; Directory.CreateDirectory(folder); string path=folder+"/"+map.Id+".png"; File.WriteAllBytes(path,image.EncodeToPNG());
            camera.targetTexture=null; RenderTexture.active=active; Object.DestroyImmediate(go); Object.DestroyImmediate(rt); Object.DestroyImmediate(image);
            AssetDatabase.ImportAsset(path); map.Preview=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            map.gameObject.SetActive(false); catalog.gameObject.SetActive(true);
        }
    }
}
