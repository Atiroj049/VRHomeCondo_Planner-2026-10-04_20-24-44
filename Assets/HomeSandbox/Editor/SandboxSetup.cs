using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HomeSandbox.Editor
{
    public static class SandboxSetup
    {
        public const string ScenePath="Assets/HomeSandbox/Scenes/CondoSandbox.unity";
        [MenuItem("Home Sandbox/Open Condo")]
        public static void Open()
        {
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(File.Exists(MapCollectionSetup.ScenePath)?MapCollectionSetup.ScenePath:File.Exists(ModernCondoSetup.Path)?ModernCondoSetup.Path:ScenePath);
        }
        public static void Create()
        {
            if(File.Exists(ScenePath)) { Open(); return; }
            Directory.CreateDirectory("Assets/HomeSandbox/Scenes");
            Directory.CreateDirectory("Assets/HomeSandbox/Materials"); AssetDatabase.Refresh();
            var previous=SceneManager.GetActiveScene();
            if(string.IsNullOrEmpty(previous.path)) EditorSceneManager.SaveScene(previous,AssetDatabase.GenerateUniqueAssetPath("Assets/HomeSandbox/Scenes/PreviousUntitled.unity"));
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            var wood=Mat("Oak",new Color(.56f,.36f,.19f));
            var fabric=Mat("Ivory",new Color(.83f,.79f,.69f));
            var dark=Mat("Forest",new Color(.10f,.23f,.20f));
            var wall=Mat("Plaster",new Color(.91f,.89f,.82f));
            var floor=Mat("Floor",new Color(.68f,.52f,.35f));
            var accent=Mat("Terracotta",new Color(.66f,.28f,.15f));
            var panel=Mat("Menu",new Color(.035f,.09f,.085f));
            var glass=Mat("Sky",new Color(.48f,.73f,.8f));
            var roomObject=new GameObject("HOME SANDBOX");
            var room=roomObject.AddComponent<RoomSandbox>(); roomObject.AddComponent<LayoutStore>();
            room.Wood=wood; room.Fabric=fabric; room.Dark=dark; room.Accent=accent;
            room.FurnitureRoot=new GameObject("Furniture - select and arrange").transform;
            var architecture=new GameObject("Condo - 48 square metres");
            Solid(architecture,"Floor",new Vector3(0,-.11f,0),new Vector3(8.2f,.2f,6.2f),floor);
            Solid(architecture,"Back wall",new Vector3(0,1.5f,3.08f),new Vector3(8.2f,3,.16f),wall);
            Solid(architecture,"Left wall",new Vector3(-4.08f,1.5f,0),new Vector3(.16f,3,6.2f),wall);
            Solid(architecture,"Right wall base",new Vector3(4.08f,.4f,0),new Vector3(.16f,.8f,6.2f),wall);
            Solid(architecture,"Right window",new Vector3(4.1f,1.85f,0),new Vector3(.08f,2.1f,6),glass);
            for(int i=0;i<5;i++) Solid(architecture,"Window frame",new Vector3(3.98f,1.85f,-3+i*1.5f),new Vector3(.08f,2.2f,.06f),dark);
            for(int i=0;i<17;i++) FurnitureCatalog.Part(architecture,"Floor seam",new Vector3(-4+i*.5f,.001f,0),new Vector3(.008f,.002f,6),wood);
            Solid(architecture,"Skirting",new Vector3(0,.06f,2.97f),new Vector3(8,.12f,.035f),wood);
            FurnitureCatalog.Part(architecture,"Living room rug",new Vector3(1.65f,.006f,1.0f),new Vector3(3.3f,.01f,2.65f),fabric);
            FurnitureCatalog.Part(architecture,"Art frame",new Vector3(1.6f,1.95f,2.97f),new Vector3(1.7f,1.05f,.05f),wood);
            FurnitureCatalog.Part(architecture,"Art canvas",new Vector3(1.6f,1.95f,2.935f),new Vector3(1.57f,.92f,.025f),accent);
            FurnitureCatalog.Part(architecture,"Art circle",new Vector3(1.65f,2.02f,2.91f),new Vector3(.65f,.65f,.025f),fabric,PrimitiveType.Sphere);
            room.Add(0,new Vector3(1.65f,0,2.3f),Quaternion.identity);
            room.Add(2,new Vector3(1.6f,0,.9f),Quaternion.identity);
            room.Add(1,new Vector3(3.2f,0,1.1f),Quaternion.Euler(0,-70,0));
            room.Add(5,new Vector3(2.6f,0,-1.75f),Quaternion.Euler(0,90,0));
            room.Add(7,new Vector3(-3.45f,0,-.8f),Quaternion.Euler(0,90,0));
            room.Add(4,new Vector3(-2.55f,0,-.8f),Quaternion.Euler(0,90,0));
            room.Add(9,new Vector3(3.5f,0,2.6f),Quaternion.identity);
            var menu=new GameObject("Furniture catalog - point and click");
            menu.transform.position=new Vector3(-2.35f,1.55f,2.86f);
            FurnitureCatalog.Part(menu,"Panel",Vector3.zero,new Vector3(2.7f,2.55f,.08f),panel);
            Label(menu,"HOME / SANDBOX",new Vector3(-1.2f,1.1f,-.06f),.105f,Color.white);
            Label(menu,"01   BUILD YOUR SPACE",new Vector3(-1.2f,.9f,-.06f),.048f,new Color(.8f,.65f,.43f));
            for(int id=0;id<10;id++)
            {
                float x=-.65f+(id%2)*1.3f, y=.64f-(id/2)*.25f;
                Button(menu,FurnitureCatalog.Names[id]+"\nTHB "+FurnitureCatalog.Prices[id].ToString("N0"),new Vector3(x,y,-.07f),new Vector2(1.22f,.22f),0,id,dark);
            }
            string[] commands={"SAVE","LOAD","GRID","DELETE","CANCEL","ROTATE"};
            for(int i=0;i<6;i++) Button(menu,commands[i],new Vector3(-.86f+(i%3)*.86f,-.69f-(i/3)*.22f,-.07f),new Vector2(.8f,.19f),i+1,0,i<2?accent:dark);
            Label(menu,"Trigger: select / place    Stick: rotate\nA: delete   B: cancel   Left trigger: teleport",new Vector3(-1.2f,-1.06f,-.07f),.037f,Color.white);
            room.StatusLabel=Label(architecture,"",new Vector3(-.65f,2.85f,2.91f),.045f,new Color(.1f,.2f,.16f)); room.Refresh();
            var rig=new GameObject("Player - Desktop and OpenXR"); rig.transform.position=new Vector3(-.6f,0,-2.4f);
            var cameraObject=new GameObject("Main Camera"); cameraObject.tag="MainCamera"; cameraObject.transform.SetParent(rig.transform,false); cameraObject.transform.localPosition=new Vector3(0,1.65f,0);
            var camera=cameraObject.AddComponent<Camera>(); camera.nearClipPlane=.05f; camera.farClipPlane=60; camera.fieldOfView=75; camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.7f,.8f,.82f); cameraObject.AddComponent<AudioListener>();
            var input=rig.AddComponent<SandboxInput>(); input.Room=room; input.View=camera;
            input.Pointer=Line("Right controller pointer",rig.transform); input.TeleportPointer=Line("Left teleport pointer",rig.transform);
            var sunObject=new GameObject("Sunlight"); var sun=sunObject.AddComponent<Light>(); sun.type=LightType.Directional; sun.intensity=1.1f; sun.color=new Color(1,.94f,.83f); sun.shadows=LightShadows.Soft; sunObject.transform.rotation=Quaternion.Euler(45,-35,0);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight=new Color(.65f,.68f,.7f);
            EditorSceneManager.SaveScene(scene,ScenePath);
            if(previous.IsValid() && !previous.isDirty) EditorSceneManager.CloseScene(previous,true);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            AssetDatabase.SaveAssets();
            Selection.activeGameObject=roomObject;
            if(SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.LookAt(new Vector3(0,0.8f,.2f),Quaternion.Euler(35,0,0),7);
        }
        public static Material Mat(string name,Color color)
        {
            string path="Assets/HomeSandbox/Materials/"+name+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path); if(mat) return mat;
            mat=new Material(Shader.Find("Standard")); mat.color=color; mat.SetFloat("_Glossiness",.12f); AssetDatabase.CreateAsset(mat,path); return mat;
        }
        static void Solid(GameObject root,string name,Vector3 p,Vector3 s,Material m) { var go=FurnitureCatalog.Part(root,name,p,s,m); go.GetComponent<Collider>().enabled=true; }
        public static TextMesh Label(GameObject root,string text,Vector3 p,float size,Color color)
        {
            var go=new GameObject("Label "+text); go.transform.SetParent(root.transform,false); go.transform.localPosition=p;
            var label=go.AddComponent<TextMesh>(); label.text=text; label.characterSize=size*.3f; label.fontSize=64; label.anchor=TextAnchor.UpperLeft; label.color=color; return label;
        }
        public static void Button(GameObject root,string title,Vector3 position,Vector2 size,int command,int id,Material mat)
        {
            var go=FurnitureCatalog.Part(root,title,position,new Vector3(size.x,size.y,.025f),mat); go.GetComponent<Collider>().enabled=true;
            var b=go.AddComponent<RoomButton>(); b.Command=command; b.ItemId=id;
            Label(root,title,position+new Vector3(-size.x/2+.045f,size.y/2-.025f,-.022f),.039f,Color.white);
        }
        static LineRenderer Line(string name,Transform parent)
        {
            var go=new GameObject(name); go.transform.SetParent(parent,false); var line=go.AddComponent<LineRenderer>();
            string path="Assets/HomeSandbox/Materials/Pointer.mat"; var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat) { mat=new Material(Shader.Find("Sprites/Default")); AssetDatabase.CreateAsset(mat,path); }
            line.sharedMaterial=mat; line.positionCount=2; line.startWidth=.008f; line.endWidth=.004f; line.enabled=false; return line;
        }
    }
}
