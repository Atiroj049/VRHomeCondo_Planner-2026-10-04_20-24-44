using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using CommonUsages = UnityEngine.XR.CommonUsages;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace HomeSandbox
{
    public sealed class SandboxInput : MonoBehaviour
    {
        public RoomSandbox Room;
        public Camera View;
        public LineRenderer Pointer;
        public LineRenderer TeleportPointer;
        bool InMenu => Room.StartScreen && Room.StartScreen.IsOpen;
        readonly List<XRInputSubsystem> subsystems=new List<XRInputSubsystem>();
        readonly RaycastHit[] hits=new RaycastHit[128];
        bool previousTrigger,previousLeft,previousA,previousB,stickLatch;
        bool previousMenu;
        bool xrWasActive;
        float pitch;
        public bool IsRoomMenuOpen { get; private set; }
        int blockWorldInputThrough=-1;
        bool showPlacedAssets=true;
        Vector2 inventoryScroll;
        public void CloseRoomMenu() { IsRoomMenuOpen=false; blockWorldInputThrough=Time.frameCount+1; }
        public void ToggleRoomMenu()
        {
            if(InMenu) return;
            if(IsRoomMenuOpen) CloseRoomMenu();
            else { if(Room.AssetMenu) Room.AssetMenu.Close(); IsRoomMenuOpen=true; }
        }
        public void ResetDesktopView() { pitch=0; View.transform.localRotation=Quaternion.identity; }
        bool Occluded(Ray ray,float distance)
        {
            int count=Physics.RaycastNonAlloc(ray,hits,Mathf.Max(0,distance-.02f),~0,QueryTriggerInteraction.Ignore);
            for(int i=0;i<count;i++) if(hits[i].collider.GetComponent<RoomObstacle>()) return true;
            return false;
        }
        void Start() { Application.targetFrameRate=72; }
        void Update()
        {
            bool xr=XRSettings.isDeviceActive;
            // Desktop controls live in the overlay; retain the world panel for headset use.
            if(Room.StartScreen && Room.StartScreen.SharedCatalog)
            {
                var catalog=Room.StartScreen.SharedCatalog.gameObject;
                if(catalog.activeSelf!=xr) catalog.SetActive(xr);
            }
            if(InMenu || xr) IsRoomMenuOpen=false;
            if(xr && !xrWasActive)
            {
                SubsystemManager.GetSubsystems(subsystems);
                foreach(var subsystem in subsystems) subsystem.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
            }
            xrWasActive=xr;
            if(xr) UpdateXR(); else UpdateDesktop();
        }
        bool Pose(UnityEngine.XR.InputDevice device,out Vector3 position,out Quaternion rotation)
        {
            position=default; rotation=Quaternion.identity;
            return device.isValid && device.TryGetFeatureValue(CommonUsages.isTracked,out bool tracked) && tracked && device.TryGetFeatureValue(CommonUsages.devicePosition,out position) && device.TryGetFeatureValue(CommonUsages.deviceRotation,out rotation);
        }
        void UpdateXR()
        {
            var head=InputDevices.GetDeviceAtXRNode(XRNode.Head);
            if(Pose(head,out var hp,out var hr)) View.transform.SetLocalPositionAndRotation(hp,hr);
            var right=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            bool tracked=Pose(right,out var p,out var q);
            Pointer.enabled=tracked;
            if(tracked)
            {
                var ray=new Ray(transform.TransformPoint(p),transform.rotation*q*Vector3.forward);
                right.TryGetFeatureValue(CommonUsages.triggerButton,out bool trigger);
                right.TryGetFeatureValue(CommonUsages.primaryButton,out bool a);
                right.TryGetFeatureValue(CommonUsages.secondaryButton,out bool b);
                right.TryGetFeatureValue(CommonUsages.primary2DAxis,out Vector2 stick);
                if(!InMenu && Mathf.Abs(stick.x)>.7f && !stickLatch)
                {
                    float angle=Mathf.Sign(stick.x)*45;
                    if(Room.Held) Room.Rotate(angle); else transform.RotateAround(View.transform.position,Vector3.up,angle);
                    stickLatch=true;
                }
                if(Mathf.Abs(stick.x)<.25f) stickLatch=false;
                if(!InMenu && a && !previousA) Room.Delete();
                if(!InMenu && b && !previousB) Room.Cancel();
                Point(ray,trigger && !previousTrigger,Pointer);
                previousTrigger=trigger; previousA=a; previousB=b;
            }
            else { previousTrigger=false; previousA=false; previousB=false; if(Room.Held) Room.Cancel(); }
            var left=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            left.TryGetFeatureValue(CommonUsages.primaryButton,out bool menu);
            if(menu && !previousMenu && Room.AssetMenu) Room.AssetMenu.Toggle(); previousMenu=menu;
            if(Room.Held && !InMenu) { right.TryGetFeatureValue(CommonUsages.primary2DAxis,out Vector2 liftStick); if(Mathf.Abs(liftStick.y)>.5f) Room.Lift(liftStick.y*Time.deltaTime); }
            bool leftTracked=Pose(left,out p,out q) && !InMenu; TeleportPointer.enabled=leftTracked;
            if(leftTracked)
            {
                var ray=new Ray(transform.TransformPoint(p),transform.rotation*q*Vector3.forward);
                left.TryGetFeatureValue(CommonUsages.triggerButton,out bool trigger);
                var plane=new Plane(Vector3.up,Vector3.zero);
                bool target=plane.Raycast(ray,out float distance) && distance<12;
                if(target && Occluded(ray,distance)) target=false;
                var dest=target?ray.GetPoint(distance):ray.GetPoint(6);
                bool valid=target && CanStand(dest);
                Draw(TeleportPointer,ray.origin,dest,valid?Color.cyan:Color.gray);
                if(trigger && !previousLeft && valid && !Room.Held)
                {
                    var offset=View.transform.position-transform.position; offset.y=0;
                    transform.position=dest-offset;
                }
                previousLeft=trigger;
            }
            else previousLeft=false;
        }
        bool CanStand(Vector3 point)
        {
            var flow=Room.StartScreen;
            if(flow && flow.Maps!=null && flow.Maps.Length>0)
            {
                var boundary=flow.Maps[flow.SelectedMap].WalkBoundary;
                if(boundary!=null && !PlanWalkBoundary.Contains(boundary,new Vector2(point.x,point.z),.3f)) return false;
            }
            if(Mathf.Abs(point.x)>Room.HalfSize.x-.3f || Mathf.Abs(point.z)>Room.HalfSize.y-.3f) return false;
            foreach(var collider in Physics.OverlapCapsule(point+Vector3.up*.3f,point+Vector3.up*1.65f,.25f))
                if(collider.GetComponent<RoomObstacle>()) return false;
            foreach(var item in Room.Items)
            {
                var b=item.GetComponent<BoxCollider>().bounds; b.Expand(.5f);
                var p=point; p.y=b.center.y; if(b.Contains(p)) return false;
            }
            return true;
        }
        void UpdateDesktop()
        {
            Pointer.enabled=false; TeleportPointer.enabled=false;
            if(InMenu) return;
            Vector2 mouse,delta; bool click,look,rotate,cancel,delete,save,load; Vector2 move;
#if ENABLE_INPUT_SYSTEM
            var m=Mouse.current; var k=Keyboard.current; if(m==null || k==null) return;
            if(IsRoomMenuOpen) { if(k.escapeKey.wasPressedThisFrame) CloseRoomMenu(); return; }
            if(k.tabKey.wasPressedThisFrame && Room.AssetMenu) Room.AssetMenu.Toggle();
            if(Room.AssetMenu && Room.AssetMenu.IsOpen) return;
            if(k.qKey.isPressed) Room.Lift(-Time.deltaTime); if(k.eKey.isPressed) Room.Lift(Time.deltaTime);
            mouse=m.position.ReadValue(); delta=m.delta.ReadValue(); click=m.leftButton.wasPressedThisFrame; look=m.rightButton.isPressed;
            rotate=k.rKey.wasPressedThisFrame; cancel=k.escapeKey.wasPressedThisFrame; delete=k.deleteKey.wasPressedThisFrame;
            save=k.f5Key.wasPressedThisFrame; load=k.f9Key.wasPressedThisFrame;
            move=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
#else
            if(IsRoomMenuOpen) { if(Input.GetKeyDown(KeyCode.Escape)) CloseRoomMenu(); return; }
            if(Input.GetKeyDown(KeyCode.Tab) && Room.AssetMenu) Room.AssetMenu.Toggle();
            if(Room.AssetMenu && Room.AssetMenu.IsOpen) return;
            if(Input.GetKey(KeyCode.Q)) Room.Lift(-Time.deltaTime); if(Input.GetKey(KeyCode.E)) Room.Lift(Time.deltaTime);
            mouse=Input.mousePosition; delta=new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"))*12;
            click=Input.GetMouseButtonDown(0); look=Input.GetMouseButton(1); rotate=Input.GetKeyDown(KeyCode.R); cancel=Input.GetKeyDown(KeyCode.Escape); delete=Input.GetKeyDown(KeyCode.Delete);
            save=Input.GetKeyDown(KeyCode.F5); load=Input.GetKeyDown(KeyCode.F9); move=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
#endif
            // IMGUI handles toolbar clicks later in the frame; never also pick/place behind it.
            if(Time.frameCount<=blockWorldInputThrough || new Rect(Screen.width-264,0,264,56).Contains(new Vector2(mouse.x,Screen.height-mouse.y))) return;
            if(look) { transform.Rotate(0,delta.x*.12f,0); pitch=Mathf.Clamp(pitch-delta.y*.12f,-75,75); View.transform.localRotation=Quaternion.Euler(pitch,0,0); }
            var step=(transform.right*move.x+transform.forward*move.y); step.y=0;
            var destination=transform.position+Vector3.ClampMagnitude(step,1)*Mathf.Min(Time.deltaTime,.05f)*2;
            if(CanStand(destination)) transform.position=destination;
            if(rotate) Room.Rotate(45); if(cancel) Room.Cancel(); if(delete) Room.Delete();
            if(save) Room.GetComponent<LayoutStore>().Save(); if(load) Room.GetComponent<LayoutStore>().Load();
            Point(View.ScreenPointToRay(mouse),click,null);
        }
        void Point(Ray ray,bool click,LineRenderer line)
        {
            int count=Physics.RaycastNonAlloc(ray,hits,15,~0,QueryTriggerInteraction.Ignore);
            float closest=15; Collider target=null;
            for(int i=0;i<count;i++)
            {
                if(Room.Held && hits[i].collider.gameObject==Room.Held.gameObject) continue;
                if(hits[i].distance<closest) { closest=hits[i].distance; target=hits[i].collider; }
            }
            var button=target?target.GetComponent<RoomButton>():null;
            bool valid=false;
            if(Room.Held && !button)
            {
                var plane=new Plane(Vector3.up,Vector3.zero);
                if(plane.Raycast(ray,out float distance) && distance<15 && !Occluded(ray,distance))
                { Room.Move(ray.GetPoint(distance)); valid=Room.IsValid(Room.Held); closest=distance; }
            }
            if(line) Draw(line,ray.origin,ray.GetPoint(closest),Room.Held?(valid?Color.green:Color.red):Color.cyan);
            if(!click) return;
            if(button) { Room.Command(button); return; }
            var door=target?target.GetComponentInParent<PlanDoor>():null;
            if(door && !Room.Held) { if(Vector3.Distance(View.transform.position,target.ClosestPoint(View.transform.position))<=3) door.Toggle(); else Room.Message("Move closer to the door");return; }
            if(Room.Held) { if(valid) Room.Place(); else Room.Message("Aim at a clear floor area inside the room"); return; }
            if(target) Room.Pick(target.GetComponent<FurnitureItem>());
        }
        static void Draw(LineRenderer line,Vector3 from,Vector3 to,Color color)
        { line.SetPosition(0,from); line.SetPosition(1,to); line.startColor=color; line.endColor=color; }
        void OnGUI()
        {
            if(XRSettings.isDeviceActive || InMenu) return;
            if(GUI.Button(new Rect(Screen.width-112,12,100,32),IsRoomMenuOpen?"CLOSE MENU":"MENU")) ToggleRoomMenu();
            if(IsRoomMenuOpen) { DrawRoomMenu(); return; }
            if(Room.AssetMenu && Room.AssetMenu.IsOpen) return;
            GUI.Box(new Rect(12,Screen.height-68,Mathf.Max(1,Screen.width-24),56),"WASD move | Right mouse: look | Click: arrange | R rotate | Q/E height\n"+Room.Status);
        }
        void DrawRoomMenu()
        {
            var old=GUI.matrix;
            float scale=Mathf.Min(Screen.width/900f,Screen.height/720f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-900*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
            var color=GUI.color;GUI.color=new Color(.06f,.12f,.12f);
            GUI.DrawTexture(new Rect(90,60,720,630),Texture2D.whiteTexture);GUI.color=color;
            GUI.Box(new Rect(90,60,720,630),"HOME / SANDBOX - ROOM MENU");
            GUI.Label(new Rect(115,96,665,30),"Arrange your room, save your layout, or return to map selection.");
            if(GUI.Button(new Rect(115,136,430,42),"APARTMENT ASSETS")) { CloseRoomMenu(); if(Room.AssetMenu) Room.AssetMenu.Toggle(); }
            if(GUI.Button(new Rect(560,136,225,42),"RESUME ROOM")) CloseRoomMenu();
            if(GUI.Button(new Rect(115,184,330,30),showPlacedAssets?"PLACED ASSETS / COSTS  [selected]":"PLACED ASSETS / COSTS")) showPlacedAssets=true;
            if(GUI.Button(new Rect(455,184,330,30),showPlacedAssets?"ADD BASIC FURNITURE":"ADD BASIC FURNITURE  [selected]")) showPlacedAssets=false;
            if(showPlacedAssets) DrawInventory();
            else for(int i=0;i<FurnitureCatalog.Names.Length;i++)
            {
                if(GUI.Button(new Rect(115+(i%2)*340,222+(i/2)*38,330,33),FurnitureCatalog.Names[i]+" | THB "+FurnitureCatalog.Prices[i].ToString("N0"))) { Room.BeginNew(i);CloseRoomMenu(); }
            }
            if(GUI.Button(new Rect(115,425,215,40),"SAVE LAYOUT")) Room.GetComponent<LayoutStore>().Save();
            if(GUI.Button(new Rect(340,425,215,40),"LOAD LAYOUT")) Room.GetComponent<LayoutStore>().Load();
            if(GUI.Button(new Rect(565,425,220,40),Room.Snap?"GRID: ON":"GRID: OFF")) { Room.Snap=!Room.Snap;Room.Refresh(); }
            GUI.enabled=Room.Held;
            if(GUI.Button(new Rect(115,478,215,40),"ROTATE 45")) Room.Rotate(45);
            if(GUI.Button(new Rect(340,478,215,40),"CANCEL MOVE")) Room.Cancel();
            if(GUI.Button(new Rect(565,478,220,40),"DELETE SELECTED")) Room.Delete();
            GUI.enabled=true;
            GUI.Label(new Rect(115,532,670,60),Room.Items.Count+" pieces | "+Room.Status);
            if(GUI.Button(new Rect(115,605,670,48),"BACK TO HOME / CHOOSE MAP")) { CloseRoomMenu();Room.StartScreen.Show(); }
            GUI.matrix=old;
        }
        void DrawInventory()
        {
            var rows=new List<InventoryRow>();var byKey=new Dictionary<string,InventoryRow>();
            int count=0,unknown=0;long total=0;
            foreach(var item in Room.Items)
            {
                if(!Room.IsPlaced(item)) continue;
                string key=string.IsNullOrEmpty(item.AssetKey)?"basic:"+item.Id:"asset:"+item.AssetKey;
                if(!byKey.TryGetValue(key,out var row))
                {
                    row=new InventoryRow{Name=Room.ItemName(item)};row.Known=Room.TryGetPrice(item,out row.Price);
                    byKey.Add(key,row);rows.Add(row);
                }
                row.Count++;count++;if(row.Known) total+=row.Price;else unknown++;
            }
            GUI.Label(new Rect(125,218,295,26),"ASSET");GUI.Label(new Rect(420,218,55,26),"QTY");
            GUI.Label(new Rect(480,218,140,26),"UNIT / THB");GUI.Label(new Rect(630,218,130,26),"TOTAL / THB");
            inventoryScroll=GUI.BeginScrollView(new Rect(115,246,670,123),inventoryScroll,new Rect(0,0,645,Mathf.Max(123,rows.Count*36)));
            if(rows.Count==0) GUI.Label(new Rect(10,10,625,40),"No placed assets yet. Choose Apartment Assets or Add Basic Furniture.");
            for(int i=0;i<rows.Count;i++)
            {
                var row=rows[i];float y=i*36;var before=GUI.color;
                GUI.color=i%2==0?new Color(.12f,.20f,.20f):new Color(.09f,.16f,.16f);GUI.DrawTexture(new Rect(0,y,645,35),Texture2D.whiteTexture);GUI.color=before;
                GUI.Label(new Rect(10,y+4,285,28),new GUIContent(row.Name,row.Name));GUI.Label(new Rect(305,y+4,50,28),row.Count.ToString());
                GUI.Label(new Rect(365,y+4,145,28),row.Known?row.Price.ToString("N0"):"Not priced");
                GUI.Label(new Rect(515,y+4,125,28),row.Known?((long)row.Price*row.Count).ToString("N0"):"Not priced");
            }
            GUI.EndScrollView();
            GUI.Label(new Rect(125,372,655,24),count+" placed | "+(unknown>0?"Known-price subtotal":"Total")+": THB "+total.ToString("N0")+(unknown>0?" | "+unknown+" not priced":""));
            GUI.Label(new Rect(125,395,655,24),"Sample catalog prices (THB). New items count after placement.");
        }
        sealed class InventoryRow { public string Name;public int Count,Price;public bool Known; }
    }
}
