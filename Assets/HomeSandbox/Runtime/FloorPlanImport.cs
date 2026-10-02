using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.XR;
namespace HomeSandbox
{
    public sealed class FloorPlanImport : MonoBehaviour
    {
        [Serializable] public class Plan { public float width,depth; public string key; public Rect sourceCrop; public List<Rect> walls=new List<Rect>(); public List<Rect> windows=new List<Rect>(); public List<PlanDoorData> doors=new List<PlanDoorData>(); }
        public StartScreen Flow;
        Texture2D image;
        Plan draft;
        Rect imageCrop=new Rect(0,0,1,1);
        bool open,browse;
        bool editWindows;
        bool editDoors;
        int selectedDoor=-1;
        Vector2? doorStart;
        Vector2? windowStart;
        public bool IsOpen => open;
        public void Open() { open=true; browse=false; }
        string filePath="",folder="",status="PNG/JPG, top-down, dark walls on a white background.";
        float width=10,threshold=.35f,minWall=.35f;
        string widthText="10.00";
        Vector2 scroll;
        string[] files=Array.Empty<string>(),directories=Array.Empty<string>();
        Material wallMaterial,floorMaterial,frameMaterial,glassMaterial;
        readonly List<Texture2D> ownedImages=new List<Texture2D>();
        string StorePath => Path.Combine(Application.persistentDataPath,"imported-plan-map.json");
        void Start()
        {
            folder=Application.platform==RuntimePlatform.Android?Application.persistentDataPath:Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            if(string.IsNullOrEmpty(folder)) folder=Application.persistentDataPath;
        }
        public void Restore()
        {
            try
            {
                if(!File.Exists(StorePath)) return;
                var plan=JsonUtility.FromJson<Plan>(File.ReadAllText(StorePath));
                if(!ValidPlan(plan)) throw new InvalidDataException("Invalid saved plan");
                string preview=Path.Combine(Application.persistentDataPath,"imported-plan.png");
                if(File.Exists(preview)) { image=new Texture2D(2,2); image.LoadImage(File.ReadAllBytes(preview)); ownedImages.Add(image); }
                if(plan.windows==null) plan.windows=new List<Rect>();
                if(plan.doors==null) plan.doors=new List<PlanDoorData>();
                draft=plan; width=plan.width;widthText=width.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture);
                imageCrop=plan.sourceCrop.width>0?plan.sourceCrop:new Rect(0,0,1,1);
                Install(plan,false);
            }
            catch(Exception e) { status="Saved plan could not be restored: "+e.Message; }
        }
        public static bool ValidPlan(Plan p)
        {
            if(p==null || float.IsNaN(p.width+p.depth) || p.width<3 || p.width>30 || p.depth<3 || p.depth>30 || string.IsNullOrEmpty(p.key) || !System.Text.RegularExpressions.Regex.IsMatch(p.key,"^plan-[0-9a-f]{8}$") || p.walls==null || p.walls.Count==0 || p.walls.Count>300) return false;
            foreach(var r in p.walls) if(float.IsNaN(r.x+r.y+r.width+r.height) || float.IsInfinity(r.x+r.y+r.width+r.height) || r.width<=0 || r.height<=0 || r.xMin< -p.width/2-.01f || r.xMax>p.width/2+.01f || r.yMin< -p.depth/2-.01f || r.yMax>p.depth/2+.01f) return false;
            if(p.windows!=null)
            {
                if(p.windows.Count>100) return false;
                foreach(var r in p.windows) if(float.IsNaN(r.x+r.y+r.width+r.height) || float.IsInfinity(r.x+r.y+r.width+r.height) || r.width<=0 || r.height<=0 || r.xMin< -p.width/2 || r.xMax>p.width/2 || r.yMin< -p.depth/2 || r.yMax>p.depth/2) return false;
            }
            if(p.doors!=null)
            {
                if(p.doors.Count>60) return false;
                foreach(var d in p.doors)
                {
                    if(d==null) return false;var r=d.opening;
                    if(float.IsNaN(d.passageWidth) || float.IsInfinity(d.passageWidth) || d.passageWidth<0 || d.passageWidth>1.6f) return false;
                    if(float.IsNaN(r.x+r.y+r.width+r.height) || float.IsInfinity(r.x+r.y+r.width+r.height) || r.width<=0 || r.height<=0 || d.Length<.4f || d.Length>4 || r.xMin< -p.width/2 || r.xMax>p.width/2 || r.yMin< -p.depth/2 || r.yMax>p.depth/2) return false;
                }
            }
            return true;
        }
        public static Plan Detect(Texture2D texture,float metres,float cutoff,float minimum)
        { return FloorPlanDetector.Detect(texture,metres,cutoff,minimum); }
        public void LoadImageFile(string path)
        {
            if(!File.Exists(path) || new FileInfo(path).Length>10*1024*1024) throw new ArgumentException("Image missing or larger than 10 MB.");
            string ext=Path.GetExtension(path).ToLowerInvariant(); if(ext!=".png" && ext!=".jpg" && ext!=".jpeg") throw new ArgumentException("Choose a PNG or JPG image.");
            var next=new Texture2D(2,2); if(!next.LoadImage(File.ReadAllBytes(path)) || next.width>4096 || next.height>4096) { Destroy(next); throw new ArgumentException("Invalid image or image larger than 4096 px."); }
            // Old map previews keep their texture while another image is being reviewed.
            image=next; imageCrop=FloorPlanDetector.FindCrop(image); ownedImages.Add(next); draft=null; filePath=path; status="Image loaded. Set actual cropped PLAN width in metres, then Detect walls.";
        }
        public void ReviewImage(string path) { LoadImageFile(path); open=true; }
        public Plan PreviewCurrent()
        { draft=Detect(image,width,threshold,minWall);imageCrop=draft.sourceCrop;windowStart=null;doorStart=null;selectedDoor=-1;status=draft.walls.Count+" walls / "+draft.windows.Count+" windows / "+draft.doors.Count+" door suggestions. Check orange swing arcs before generating.";return draft; }
        public void SetPlanWidth(float next)
        {
            float aspect=image?image.height*imageCrop.height/(image.width*imageCrop.width):(draft!=null?draft.depth/draft.width:1);
            if(float.IsNaN(next) || float.IsInfinity(next) || next<3 || next>30 || next*aspect<3 || next*aspect>30)
                throw new ArgumentException("Width and depth must both be 3-30 m. Enter the cropped plan width.");
            if(draft!=null)
            {
                float factor=next/draft.width;
                if(draft.doors!=null) foreach(var door in draft.doors) if(door.Length*factor<.4f || door.Length*factor>4) throw new ArgumentException("Resizing would make a door smaller than 0.4 m or larger than 4 m. Remove or adjust that door first.");
                for(int i=0;i<draft.walls.Count;i++) draft.walls[i]=ScaleRect(draft.walls[i],factor);
                if(draft.windows!=null) for(int i=0;i<draft.windows.Count;i++) draft.windows[i]=ScaleRect(draft.windows[i],factor);
                if(draft.doors!=null) foreach(var door in draft.doors) door.opening=ScaleRect(door.opening,factor);
                draft.width=next;draft.depth*=factor;FloorPlanDetector.UpdateKey(draft);
            }
            width=next;widthText=width.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture);windowStart=null;
            status="Plan resized to "+width.ToString("0.00")+" x "+(width*aspect).ToString("0.00")+" m. Furniture keeps its size. Generate to apply to the map.";
        }
        static Rect ScaleRect(Rect r,float factor) => new Rect(r.x*factor,r.y*factor,r.width*factor,r.height*factor);
        public void Generate(Plan plan,bool persist=true)
        {
            if(!Flow.IsOpen || !ValidPlan(plan)) throw new ArgumentException("Review a valid plan from the main menu first.");
            Install(plan,true);
            if(persist) { File.WriteAllText(StorePath,JsonUtility.ToJson(plan,true)); if(image) File.WriteAllBytes(Path.Combine(Application.persistentDataPath,"imported-plan.png"),image.EncodeToPNG()); }
        }
        void Install(Plan plan,bool select)
        {
            var room=Flow.Player.Room;
            if(!wallMaterial) { wallMaterial=new Material(Shader.Find("Standard")); wallMaterial.color=new Color(.82f,.82f,.77f); floorMaterial=new Material(Shader.Find("Standard")); floorMaterial.color=new Color(.49f,.43f,.34f); }
            var root=new GameObject("Imported floor plan"); root.transform.SetParent(Flow.Interior.transform,false);
            var map=root.AddComponent<SandboxMap>(); map.Id=plan.key; map.Title="Imported Plan"; map.Description=plan.width.ToString("0.0")+" x "+plan.depth.ToString("0.0")+" m / image draft"; map.HalfSize=new Vector2(plan.width/2,plan.depth/2); map.Preview=image;
            map.Furniture=new GameObject("Imported plan furniture").transform; map.Furniture.SetParent(root.transform,false);
            Make(root,"Floor",new Vector3(0,-.1f,0),new Vector3(plan.width,.2f,plan.depth),floorMaterial,false);
            foreach(var r in plan.walls) Make(root,"Detected wall",new Vector3(r.center.x,1.4f,r.center.y),new Vector3(r.width,2.8f,r.height),wallMaterial,true);
            if(plan.windows!=null && plan.windows.Count>0)
            {
                if(!frameMaterial)
                {
                    frameMaterial=new Material(Shader.Find("Standard")); frameMaterial.color=new Color(.12f,.15f,.17f);
                    glassMaterial=new Material(Shader.Find("Standard")); glassMaterial.color=new Color(.55f,.82f,.9f,.25f);
                    glassMaterial.SetFloat("_Mode",3); glassMaterial.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.One);
                    glassMaterial.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    glassMaterial.SetInt("_ZWrite",0); glassMaterial.EnableKeyword("_ALPHAPREMULTIPLY_ON"); glassMaterial.renderQueue=3000;
                }
                foreach(var r in plan.windows) FloorPlanWindows.Build(root,r,wallMaterial,frameMaterial,glassMaterial);
            }
            map.WalkBoundary=PlanWalkBoundary.Build(plan.walls);
            if(plan.doors!=null) foreach(var door in plan.doors) if(door.confirmed) PlanDoor.Build(root,door,floorMaterial,wallMaterial,Flow.Player);
            bool found=PlanWalkBoundary.TrySpawn(plan,map.WalkBoundary,out var safeSpawn);
            map.Spawn=safeSpawn;
            if(!found) { Destroy(root); throw new ArgumentException("No safe player spawn found. Adjust detection."); }
            root.SetActive(false);
            var list=new List<SandboxMap>(Flow.Maps); int index=list.FindIndex(m=>m.Id.StartsWith("plan-"));
            if(index>=0)
            {
                // Refuse to silently discard a layout the player has already edited.
                if(select && list[index].Furniture.childCount>0) { Destroy(root); throw new InvalidOperationException("Imported map contains furniture. Save it, then remove those pieces before replacing the plan."); }
                list[index].gameObject.SetActive(false); Destroy(list[index].gameObject); list[index]=map;
            }
            else { index=list.Count; list.Add(map); }
            Flow.Maps=list.ToArray();
            if(select) Flow.SelectMap(index);
            AddVRButton(index);
        }
        void AddVRButton(int index)
        {
            var old=Flow.Welcome.transform.Find("Select imported plan"); if(old) Destroy(old.gameObject);
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name="Select imported plan"; go.transform.SetParent(Flow.Welcome.transform,false); go.transform.localPosition=new Vector3(0,1.4f,-.06f); go.transform.localScale=new Vector3(3,.27f,.03f); go.GetComponent<Renderer>().sharedMaterial=wallMaterial;
            var b=go.AddComponent<RoomButton>(); b.Command=11; b.ItemId=index;
            var label=new GameObject("Imported plan label"); label.transform.SetParent(go.transform,false); label.transform.localScale=new Vector3(1/3f,1/.27f,1/.03f); label.transform.localPosition=new Vector3(-.45f,.25f,-.6f);
            var text=label.AddComponent<TextMesh>(); text.text="SELECT IMPORTED PLAN"; text.color=Color.black; text.fontSize=48; text.characterSize=.012f;
        }
        static void Make(GameObject root,string name,Vector3 pos,Vector3 size,Material mat,bool obstacle)
        { var go=FurnitureCatalog.Part(root,name,pos,size,mat); go.GetComponent<Collider>().enabled=true; if(obstacle) go.AddComponent<RoomObstacle>(); }
        void ReadFolder()
        {
            directories=Directory.GetDirectories(folder); var result=new List<string>();
            foreach(var file in Directory.GetFiles(folder)) { string ext=Path.GetExtension(file).ToLowerInvariant(); if(ext==".png" || ext==".jpg" || ext==".jpeg") result.Add(file); }
            files=result.ToArray();
        }
        void OnGUI()
        {
            if(!Flow.IsOpen || XRSettings.isDeviceActive) return;
            if(!open) return;
            GUI.depth=-10;
            var old=GUI.matrix; float scale=Mathf.Min(Screen.width/1100f,Screen.height/760f); GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            var backdrop=GUI.color; GUI.color=new Color(.09f,.13f,.14f); GUI.DrawTexture(new Rect(20,65,1060,675),Texture2D.whiteTexture); GUI.color=backdrop;
            GUI.Box(new Rect(20,65,1060,675),"IMPORT FLOOR PLAN / orthogonal dark wall lines");
            filePath=GUI.TextField(new Rect(40,100,750,28),filePath);
            if(GUI.Button(new Rect(800,100,110,28),"Load path")) Attempt(()=>LoadImageFile(filePath));
            if(GUI.Button(new Rect(920,100,130,28),"Browse images")) Attempt(()=>{ReadFolder();browse=true;});
            if(image) GUI.DrawTextureWithTexCoords(new Rect(40,150,650,440),image,imageCrop);
            if(draft!=null) foreach(var r in draft.walls)
            {
                Color before=GUI.color; GUI.color=new Color(1,.15f,.05f,.6f);
                GUI.DrawTexture(new Rect(40+(r.x+draft.width/2)/draft.width*650,150+(1-(r.y+r.height+draft.depth/2)/draft.depth)*440,r.width/draft.width*650,Mathf.Max(2,r.height/draft.depth*440)),Texture2D.whiteTexture); GUI.color=before;
            }
            if(draft!=null && draft.windows!=null) foreach(var r in draft.windows)
            {
                var before=GUI.color; GUI.color=new Color(0,.85f,1,.85f); GUI.DrawTexture(PreviewRect(r),Texture2D.whiteTexture); GUI.color=before;
            }
            if(draft!=null && !browse) WindowEditor();
            if(draft!=null && !browse) DoorEditor();
            GUI.Label(new Rect(720,150,320,25),"Cropped PLAN width (metres)");
            widthText=GUI.TextField(new Rect(720,178,110,27),widthText);
            if(GUI.Button(new Rect(838,178,62,27),"Apply")) Attempt(()=>{
                if(!float.TryParse(widthText,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out float typed)) throw new ArgumentException("Enter a width such as 12.50 metres.");
                SetPlanWidth(typed);
            });
            if(GUI.Button(new Rect(908,178,59,27),"-10%")) Attempt(()=>SetPlanWidth(width*.9f));
            if(GUI.Button(new Rect(975,178,59,27),"+10%")) Attempt(()=>SetPlanWidth(width*1.1f));
            float aspect=image?image.height*imageCrop.height/(image.width*imageCrop.width):1;
            GUI.Label(new Rect(720,209,320,35),width.ToString("0.00")+" x "+(width*aspect).ToString("0.00")+" m | footprint "+(width*width*aspect).ToString("0.0")+" m2");
            GUI.Label(new Rect(720,250,320,30),"Dark-pixel threshold: "+threshold.ToString("0.00"));
            float value=GUI.HorizontalSlider(new Rect(720,285,310,25),threshold,.05f,.75f); if(value!=threshold) { threshold=value;draft=null; }
            GUI.Label(new Rect(720,325,320,30),"Minimum wall length: "+minWall.ToString("0.00")+" m");
            value=GUI.HorizontalSlider(new Rect(720,360,310,25),minWall,.3f,2); if(value!=minWall) { minWall=value;draft=null; }
            if(GUI.Button(new Rect(720,405,310,40),"1. DETECT / PREVIEW WALLS")) Attempt(()=>PreviewCurrent());
            GUI.enabled=draft!=null;
            if(GUI.Button(new Rect(720,462,310,45),"2. GENERATE MAP")) Attempt(()=>{Generate(draft);open=false;});
            GUI.enabled=true;
            GUI.Label(new Rect(720,530,320,58),"ORANGE suggestion / GREEN accepted\nSet hinge, swing and door width, then Accept.\nExtra opening width is filled with wall.");
            GUI.Label(new Rect(40,688,840,45),status);
            if(GUI.Button(new Rect(900,680,150,35),"CLOSE")) open=false;
            if(browse)
            {
                GUI.Box(new Rect(35,140,1025,535),"Choose image"); folder=GUI.TextField(new Rect(55,175,800,28),folder);
                if(GUI.Button(new Rect(870,175,80,28),"Go")) Attempt(ReadFolder);
                if(GUI.Button(new Rect(960,175,80,28),"Up")) Attempt(()=>{folder=Directory.GetParent(folder)?.FullName??folder;ReadFolder();});
                scroll=GUI.BeginScrollView(new Rect(55,220,980,390),scroll,new Rect(0,0,940,(directories.Length+files.Length)*32)); int row=0;
                foreach(string dir in directories) { if(GUI.Button(new Rect(0,row++*32,920,30),"[Folder] "+Path.GetFileName(dir))) { string chosen=dir;Attempt(()=>{folder=chosen;ReadFolder();});break; } }
                foreach(string file in files) { if(GUI.Button(new Rect(0,row++*32,920,30),Path.GetFileName(file))) { string chosen=file;Attempt(()=>{LoadImageFile(chosen);browse=false;});break; } }
                GUI.EndScrollView(); if(GUI.Button(new Rect(880,625,150,30),"Back")) browse=false;
            }
            GUI.matrix=old; GUI.depth=0;
        }
        void Attempt(Action action) { try { action(); } catch(Exception e) { status=e.Message; } }
        Rect PreviewRect(Rect r) => new Rect(40+(r.x+draft.width/2)/draft.width*650,150+(1-(r.y+r.height+draft.depth/2)/draft.depth)*440,Mathf.Max(3,r.width/draft.width*650),Mathf.Max(3,r.height/draft.depth*440));
        void WindowEditor()
        {
            bool next=GUI.Toggle(new Rect(40,590,220,24),editWindows,"EDIT WINDOWS (2 clicks)");
            if(next!=editWindows) { editWindows=next;windowStart=null;if(next) { editDoors=false;doorStart=null; } }
            if(GUI.Button(new Rect(270,590,160,24),"Clear windows")) { draft.windows.Clear();windowStart=null;FloorPlanDetector.UpdateKey(draft); }
            if(GUI.Button(new Rect(440,590,245,24),"Cancel pending point")) windowStart=null;
            if(windowStart.HasValue)
            {
                Vector2 p=windowStart.Value; var before=GUI.color; GUI.color=Color.cyan;
                GUI.DrawTexture(new Rect(p.x-4,p.y-4,8,8),Texture2D.whiteTexture);GUI.color=before;
            }
            var e=Event.current;
            if(!editWindows || e.type!=EventType.MouseDown || !new Rect(40,150,650,440).Contains(e.mousePosition)) return;
            if(e.button==1)
            {
                for(int i=draft.windows.Count-1;i>=0;i--) { var hit=PreviewRect(draft.windows[i]);hit.xMin-=5;hit.xMax+=5;hit.yMin-=5;hit.yMax+=5;if(hit.Contains(e.mousePosition)) { draft.windows.RemoveAt(i);FloorPlanDetector.UpdateKey(draft);break; } }
                windowStart=null;e.Use();return;
            }
            if(e.button!=0) return;
            if(!windowStart.HasValue) { windowStart=e.mousePosition; status="Click the other end of the window. Right-click cyan to remove. Detect resets edits."; }
            else
            {
                Vector2 a=ToPlan(windowStart.Value),b=ToPlan(e.mousePosition);windowStart=null;
                bool horizontal=Mathf.Abs(b.x-a.x)>=Mathf.Abs(b.y-a.y);
                float length=horizontal?Mathf.Abs(b.x-a.x):Mathf.Abs(b.y-a.y);
                if(length>=.2f && draft.windows.Count<100)
                {
                    Rect r=horizontal?new Rect(Mathf.Min(a.x,b.x),Mathf.Clamp(a.y,-draft.depth/2+.06f,draft.depth/2-.06f)-.06f,length,.12f):new Rect(Mathf.Clamp(a.x,-draft.width/2+.06f,draft.width/2-.06f)-.06f,Mathf.Min(a.y,b.y),.12f,length);
                    bool overlap=false;foreach(var wall in draft.walls) if(wall.Overlaps(r)) { overlap=true;break; }
                    if(draft.doors!=null) foreach(var door in draft.doors) if(door.confirmed && door.opening.Overlaps(r)) overlap=true;
                    if(overlap) status="Window overlaps a red wall. Select endpoints inside the empty opening.";
                    else { draft.windows.Add(r);FloorPlanDetector.UpdateKey(draft);status="Window added. Cyan windows generate frames, glass and sill walls."; }
                }
            }
            e.Use();
        }
        void DoorEditor()
        {
            if(draft.doors==null) draft.doors=new List<PlanDoorData>();
            for(int i=0;i<draft.doors.Count;i++)
            {
                var d=draft.doors[i];var before=GUI.color;GUI.color=i==selectedDoor?Color.yellow:(d.confirmed?Color.green:new Color(1,.55f,.05f));
                GUI.DrawTexture(PreviewRect(d.Passage),Texture2D.whiteTexture);
                var h=ToPreview(d.Hinge);GUI.DrawTexture(new Rect(h.x-4,h.y-4,8,8),Texture2D.whiteTexture);
                DrawLine(h,ToPreview(d.BuiltArc(Mathf.PI/2)));
                for(int s=0;s<20;s++) DrawLine(ToPreview(d.BuiltArc(s*Mathf.PI/40)),ToPreview(d.BuiltArc((s+1)*Mathf.PI/40)));
                GUI.color=before;
            }
            bool next=GUI.Toggle(new Rect(40,620,220,24),editDoors,"EDIT DOORS (2 clicks)");
            if(next!=editDoors) { editDoors=next;doorStart=null;if(next) { editWindows=false;windowStart=null; } }
            GUI.enabled=selectedDoor>=0 && selectedDoor<draft.doors.Count;
            if(GUI.enabled)
            {
                var d=draft.doors[selectedDoor];
                GUI.Label(new Rect(720,590,310,28),"Door frame width: "+d.PassageWidth.ToString("0.00")+" m");
                float size=GUI.HorizontalSlider(new Rect(720,622,310,20),d.PassageWidth,Mathf.Min(.7f,d.Length),Mathf.Min(1.6f,d.Length));
                if(Mathf.Abs(size-d.PassageWidth)>.001f) { d.passageWidth=size;FloorPlanDetector.UpdateKey(draft); }
            }
            if(GUI.Button(new Rect(270,620,135,26),"Swap hinge")) { var d=draft.doors[selectedDoor];d.hingeAtEnd=!d.hingeAtEnd;FloorPlanDetector.UpdateKey(draft); }
            if(GUI.Button(new Rect(415,620,135,26),"Reverse swing")) { var d=draft.doors[selectedDoor];d.positiveSide=!d.positiveSide;FloorPlanDetector.UpdateKey(draft); }
            if(GUI.Button(new Rect(560,620,125,26),"Remove door")) { draft.doors.RemoveAt(selectedDoor);selectedDoor=-1;FloorPlanDetector.UpdateKey(draft); }
            if(GUI.Button(new Rect(720,646,310,28),"Accept selected door")) { if(selectedDoor>=0 && selectedDoor<draft.doors.Count) { draft.doors[selectedDoor].confirmed=true;FloorPlanDetector.UpdateKey(draft);status="Door accepted (green). It will be included when you Generate."; } }
            GUI.enabled=true;
            GUI.Label(new Rect(40,651,650,35),"Select orange or click 2 gap endpoints. Right-click cancels. Detect resets edits.");
            if(doorStart.HasValue) { var p=doorStart.Value;GUI.Box(new Rect(p.x-4,p.y-4,8,8),""); }
            var e=Event.current;
            if(!editDoors || e.type!=EventType.MouseDown || !new Rect(40,150,650,440).Contains(e.mousePosition)) return;
            if(e.button==1) { doorStart=null;e.Use();return; }
            if(e.button!=0) return;
            if(!doorStart.HasValue)
            {
                for(int i=0;i<draft.doors.Count;i++) { var hit=PreviewRect(draft.doors[i].opening);hit.xMin-=6;hit.xMax+=6;hit.yMin-=6;hit.yMax+=6;if(hit.Contains(e.mousePosition)) { selectedDoor=i;e.Use();return; } }
                doorStart=e.mousePosition;
            }
            else
            {
                var a=ToPlan(doorStart.Value);var b=ToPlan(e.mousePosition);doorStart=null;
                bool horizontal=Mathf.Abs(b.x-a.x)>=Mathf.Abs(b.y-a.y);
                float length=horizontal?Mathf.Abs(b.x-a.x):Mathf.Abs(b.y-a.y);
                var opening=horizontal?new Rect(Mathf.Min(a.x,b.x),Mathf.Clamp(a.y,-draft.depth/2+.04f,draft.depth/2-.04f)-.04f,length,.08f):new Rect(Mathf.Clamp(a.x,-draft.width/2+.04f,draft.width/2-.04f)-.04f,Mathf.Min(a.y,b.y),.08f,length);
                bool blocked=false;foreach(var r in draft.walls) if(r.Overlaps(opening)) blocked=true;
                foreach(var r in draft.windows) if(r.Overlaps(opening)) blocked=true;
                foreach(var d in draft.doors) if(d.opening.Overlaps(opening)) blocked=true;
                if(length<.4f || length>4 || draft.doors.Count>=60 || blocked) status="Choose an empty gap 0.4-4 m wide, clear of red walls and cyan windows.";
                else { draft.doors.Add(new PlanDoorData{opening=opening,hingeAtEnd=horizontal?b.x<a.x:b.y<a.y});selectedDoor=draft.doors.Count-1;FloorPlanDetector.UpdateKey(draft);status="Door added. Check hinge / swing, then Accept selected door."; }
            }
            e.Use();
        }
        Vector2 ToPreview(Vector2 p) => new Vector2(40+(p.x/draft.width+.5f)*650,150+(.5f-p.y/draft.depth)*440);
        static void DrawLine(Vector2 a,Vector2 b)
        { var matrix=GUI.matrix;GUIUtility.RotateAroundPivot(Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg,a);GUI.DrawTexture(new Rect(a.x,a.y,(b-a).magnitude,2),Texture2D.whiteTexture);GUI.matrix=matrix; }
        Vector2 ToPlan(Vector2 p) => new Vector2(((p.x-40)/650-.5f)*draft.width,(.5f-(p.y-150)/440)*draft.depth);
        void OnDestroy() { if(wallMaterial) Destroy(wallMaterial); if(floorMaterial) Destroy(floorMaterial);if(frameMaterial) Destroy(frameMaterial);if(glassMaterial) Destroy(glassMaterial); foreach(var texture in ownedImages) if(texture) Destroy(texture); }
    }
}

