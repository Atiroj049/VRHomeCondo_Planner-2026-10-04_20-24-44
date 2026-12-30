using System.Collections.Generic;
using UnityEngine;
using Screen = HomeSandbox.DesktopScreen;
using GUI = HomeSandbox.DesktopGUI;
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
        bool previousAssets;
        VRDesktopSurface desktopSurface;
        VRControllerVisual rightVisual,leftVisual;
        bool xrWasActive;
        bool xrPoseAligned, viewPosePending;
        Vector3 requestedFloorPosition;
        Quaternion requestedViewRotation;
        float pitch;
        Vector3 safeEyeFloor;
        bool hasSafeEye;
        readonly Collider[] bodyOverlaps=new Collider[256];
        public bool IsRoomMenuOpen { get; private set; }
        public bool IsExitConfirmationOpen { get; private set; }
        int blockWorldInputThrough=-1;
        bool showPlacedAssets=true;
        Vector2 inventoryScroll;
        public void CloseRoomMenu() { IsRoomMenuOpen=false;IsExitConfirmationOpen=false; blockWorldInputThrough=Time.frameCount+1; }
        public void RequestExit()
        {
            if(InMenu)return;
            if(Room.AssetMenu)Room.AssetMenu.Close();
            IsRoomMenuOpen=true;IsExitConfirmationOpen=true;
        }
        public void CancelExit() { IsExitConfirmationOpen=false; }
        public void ConfirmExit(bool save)
        {
            if(!IsExitConfirmationOpen)return;
            if(save && !Room.GetComponent<LayoutStore>().TrySave())return;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
        public void ToggleRoomMenu()
        {
            if(InMenu) return;
            if(IsRoomMenuOpen) CloseRoomMenu();
            else { if(Room.AssetMenu) Room.AssetMenu.Close(); IsRoomMenuOpen=true; }
        }
        public void ResetDesktopView() { pitch=0; View.transform.localRotation=Quaternion.identity; }
        public void SetViewPose(Vector3 floorPosition,Quaternion rotation)
        {
            requestedFloorPosition=floorPosition; requestedViewRotation=rotation;
            viewPosePending=true;
            hasSafeEye=false;
            transform.SetPositionAndRotation(floorPosition,rotation);
            if(!XRSettings.isDeviceActive) ResetDesktopView();
            else if(Pose(InputDevices.GetDeviceAtXRNode(XRNode.Head),out var p,out var q))
            {
                View.transform.SetLocalPositionAndRotation(p,q);
                AlignXRView();
            }
        }
        void AlignXRView()
        {
            var forward=Vector3.ProjectOnPlane(View.transform.localRotation*Vector3.forward,Vector3.up);
            if(forward.sqrMagnitude<.001f) return;
            // Spawn the eyes at the requested floor position and heading, preserving head pitch/roll.
            transform.rotation=requestedViewRotation*Quaternion.Inverse(Quaternion.LookRotation(forward,Vector3.up));
            var offset=View.transform.localPosition; offset.y=0;
            transform.position=requestedFloorPosition-transform.rotation*offset;
            viewPosePending=false; xrPoseAligned=true;
        }
        void Start()
        {
            Application.targetFrameRate=72;
            desktopSurface=gameObject.AddComponent<VRDesktopSurface>();desktopSurface.Player=this;
            rightVisual=VRControllerVisual.Create(transform,false);leftVisual=VRControllerVisual.Create(transform,true);
            VRPointerVisual.Configure(Pointer);VRPointerVisual.Configure(TeleportPointer);
        }
        void Update()
        {
            bool xr=XRSettings.isDeviceActive;
            // All menus now use the shared PC presentation in both modes.
            if(Room.StartScreen && Room.StartScreen.SharedCatalog)
            {
                var catalog=Room.StartScreen.SharedCatalog.gameObject;
                if(catalog.activeSelf) catalog.SetActive(false);
            }
            if(InMenu) IsRoomMenuOpen=false;
            if(xr && !xrWasActive)
            {
                SubsystemManager.GetSubsystems(subsystems);
                foreach(var subsystem in subsystems) subsystem.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
            }
            xrWasActive=xr;
            if(!xr) xrPoseAligned=false;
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
            if(Pose(head,out var hp,out var hr))
            {
                View.transform.SetLocalPositionAndRotation(hp,hr);
                if(!xrPoseAligned || viewPosePending)
                {
                    if(!viewPosePending) { requestedFloorPosition=transform.position; requestedViewRotation=transform.rotation; }
                    AlignXRView();
                }
                ConstrainTrackedHead();
            }
            var right=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            var left=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            bool rightTracked=Pose(right,out var rp,out var rq),leftTracked=Pose(left,out var lp,out var lq);
            rightVisual.Track(rightTracked,rp,rq);leftVisual.Track(leftTracked,lp,lq);
            right.TryGetFeatureValue(CommonUsages.triggerButton,out bool trigger);
            right.TryGetFeatureValue(CommonUsages.gripButton,out bool grip);
            right.TryGetFeatureValue(CommonUsages.primaryButton,out bool a);
            right.TryGetFeatureValue(CommonUsages.secondaryButton,out bool b);
            right.TryGetFeatureValue(CommonUsages.primary2DAxis,out Vector2 turn);
            left.TryGetFeatureValue(CommonUsages.primary2DAxis,out Vector2 walk);
            left.TryGetFeatureValue(CommonUsages.primaryButton,out bool x);
            left.TryGetFeatureValue(CommonUsages.secondaryButton,out bool y);
            left.TryGetFeatureValue(CommonUsages.triggerButton,out bool teleport);
            if(!leftTracked) {walk=Vector2.zero;x=false;y=false;teleport=false;}
            if(!rightTracked) {turn=Vector2.zero;a=false;b=false;trigger=false;grip=false;}
            ApplyVRControls(walk,turn,x,y,a,b,grip,Time.deltaTime);
            bool aim=rightTracked&&TryGetControllerRay(XRNode.RightHand,out var ray);
            Pointer.enabled=aim;
            if(aim)
            {
                TryGetControllerRay(XRNode.RightHand,out ray);
                bool ui=desktopSurface.Point(ray,trigger&&!previousTrigger,trigger,b&&!previousB,turn.y,out var end);
                if(ui)Draw(Pointer,ray.origin,end,Color.cyan);
                else if(!VRModal && Time.frameCount>blockWorldInputThrough)Point(ray,trigger&&!previousTrigger,Pointer);
                else DrawBlockedPointer(Pointer,ray,4);
            }
            else if(Room.Held)Room.Cancel();
            previousTrigger=trigger;previousB=b;
            bool leftAim=leftTracked&&!VRModal&&!Room.Held&&TryGetControllerRay(XRNode.LeftHand,out ray);
            TeleportPointer.enabled=leftAim;
            if(leftAim)
            {
                TryGetControllerRay(XRNode.LeftHand,out ray);
                var plane=new Plane(Vector3.up,Vector3.zero);
                bool target=plane.Raycast(ray,out float distance)&&distance<12;
                float range=target?distance:6;
                bool hit=TryPointerHit(ray,range,out var pointerHit);
                if(target&&hit&&pointerHit.distance<distance-.02f)target=false;
                var dest=hit?pointerHit.point:ray.GetPoint(range);
                bool valid=target&&CanStand(dest);
                Draw(TeleportPointer,ray.origin,dest,valid?Color.cyan:Color.gray,hit||target);
                if(teleport&&!previousLeft&&valid)
                {var offset=View.transform.position-transform.position;offset.y=0;transform.position=dest-offset;safeEyeFloor=dest;hasSafeEye=true;}
            }
            previousLeft=teleport;
        }
        bool VRModal => InMenu||IsRoomMenuOpen||(Room.AssetMenu&&Room.AssetMenu.IsOpen);
        public void ApplyVRControls(Vector2 walk,Vector2 turn,bool x,bool y,bool a,bool b,bool grip,float deltaTime)
        {
            if(x&&!previousMenu)ToggleRoomMenu();
            if(y&&!previousAssets&&Room.AssetMenu)Room.AssetMenu.Toggle();
            previousMenu=x;previousAssets=y;
            if(!VRModal)
            {
                if(Mathf.Abs(turn.x)>.7f&&!stickLatch)
                {transform.RotateAround(View.transform.position,Vector3.up,Mathf.Sign(turn.x)*45);stickLatch=true;}
                if(walk.magnitude>.2f)
                {
                    var forward=Vector3.ProjectOnPlane(View.transform.forward,Vector3.up).normalized;
                    var step=(Vector3.Cross(Vector3.up,forward)*walk.x+forward*walk.y);
                    var move=Vector3.ClampMagnitude(step,1)*Mathf.Clamp(deltaTime,0,.05f)*2;
                    MovePlayer(move);
                }
                if(a&&!previousA&&Room.Held)Room.Rotate(45);
                if(b&&!previousB)Room.Cancel();
                if(grip&&Room.Held&&Mathf.Abs(turn.y)>.3f)Room.Lift(turn.y*Mathf.Clamp(deltaTime,0,.05f));
            }
            if(Mathf.Abs(turn.x)<.25f)stickLatch=false;
            previousA=a;
        }
        bool AimPose(XRNode hand,out Vector3 position,out Quaternion rotation)
        {
            position=default;rotation=Quaternion.identity;
#if ENABLE_INPUT_SYSTEM
            var controller=hand==XRNode.RightHand?UnityEngine.InputSystem.XR.XRController.rightHand:UnityEngine.InputSystem.XR.XRController.leftHand;
            // OpenXR and Input System ship different PoseControl types. Read their common children.
            var aimPosition=controller?.TryGetChildControl<UnityEngine.InputSystem.Controls.Vector3Control>("pointer/position");
            var aimRotation=controller?.TryGetChildControl<UnityEngine.InputSystem.Controls.QuaternionControl>("pointer/rotation");
            var aimTracked=controller?.TryGetChildControl<UnityEngine.InputSystem.Controls.ButtonControl>("pointer/isTracked");
            var aimState=controller?.TryGetChildControl<UnityEngine.InputSystem.Controls.IntegerControl>("pointer/trackingState");
            if(aimPosition!=null&&aimRotation!=null&&aimTracked!=null&&aimState!=null)
            {
                var required=(int)(InputTrackingState.Position|InputTrackingState.Rotation);
                if(aimTracked.isPressed&&(aimState.ReadValue()&required)==required){position=aimPosition.ReadValue();rotation=aimRotation.ReadValue();return true;}
            }
#endif
            var device=InputDevices.GetDeviceAtXRNode(hand);
            return device.isValid&&device.TryGetFeatureValue(new InputFeatureUsage<Vector3>("PointerPosition"),out position)&&device.TryGetFeatureValue(new InputFeatureUsage<Quaternion>("PointerRotation"),out rotation);
        }
        public bool TryGetControllerRay(XRNode hand,out Ray ray)
        {
            ray=default;
            if(!AimPose(hand,out var position,out var rotation))return false;
            ray=new Ray(transform.TransformPoint(position),transform.rotation*rotation*Vector3.forward);return true;
        }
        bool CanStand(Vector3 point)
        {
            Physics.SyncTransforms();
            var flow=Room.StartScreen;
            if(flow && flow.Maps!=null && flow.Maps.Length>0)
            {
                var boundary=flow.Maps[flow.SelectedMap].WalkBoundary;
                if(boundary!=null && !PlanWalkBoundary.Contains(boundary,new Vector2(point.x,point.z),.25f)) return false;
            }
            if(Mathf.Abs(point.x)>Room.HalfSize.x-.25f || Mathf.Abs(point.z)>Room.HalfSize.y-.25f) return false;
            int count=Physics.OverlapCapsuleNonAlloc(point+Vector3.up*.26f,point+Vector3.up*1.4f,.25f,bodyOverlaps,~0,QueryTriggerInteraction.Ignore);
            if(count==bodyOverlaps.Length) return false;
            for(int i=0;i<count;i++) if(SandboxCollision.Solid(bodyOverlaps[i],Room.Held)) return false;
            return true;
        }
        Vector3 ResolveBodyMove(Vector3 origin,Vector3 delta)
        {
            delta.y=0;
            // Small steps prevent thin walls being skipped, including large tracking/frame changes.
            int steps=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.04f));
            var step=delta/steps;
            for(int i=0;i<steps;i++)
            {
                if(CanStand(origin+step)) { origin+=step;continue; }
                var x=new Vector3(step.x,0,0);if(CanStand(origin+x))origin+=x;
                var z=new Vector3(0,0,step.z);if(CanStand(origin+z))origin+=z;
            }
            return origin;
        }
        public void MovePlayer(Vector3 delta)
        {
            var eye=View.transform.position;eye.y=transform.position.y;
            var destination=ResolveBodyMove(eye,delta);
            transform.position+=destination-eye;
            safeEyeFloor=destination;hasSafeEye=true;
        }
        void ConstrainTrackedHead()
        {
            if(InMenu) { hasSafeEye=false;return; }
            var eye=View.transform.position;eye.y=transform.position.y;
            if(hasSafeEye)
            {
                var destination=ResolveBodyMove(safeEyeFloor,eye-safeEyeFloor);
                transform.position+=destination-eye;
                safeEyeFloor=destination;
            }
            else if(CanStand(eye)) { safeEyeFloor=eye;hasSafeEye=true; }
        }
        void UpdateDesktop()
        {
            Pointer.enabled=false; TeleportPointer.enabled=false;
            rightVisual.gameObject.SetActive(false);leftVisual.gameObject.SetActive(false);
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
            MovePlayer(Vector3.ClampMagnitude(step,1)*Mathf.Min(Time.deltaTime,.05f)*2);
            if(rotate) Room.Rotate(45); if(cancel) Room.Cancel(); if(delete) Room.Delete();
            if(save) Room.GetComponent<LayoutStore>().Save(); if(load) Room.GetComponent<LayoutStore>().Load();
            Point(View.ScreenPointToRay(mouse),click,null);
        }
        void Point(Ray ray,bool click,LineRenderer line)
        {
            bool hit=TryPointerHit(ray,15,out var pointerHit);
            float closest=hit?pointerHit.distance:15; Collider target=hit?pointerHit.collider:null;
            var button=target?target.GetComponent<RoomButton>():null;
            bool valid=false;
            if(Room.Held && !button)
            {
                var plane=new Plane(Vector3.up,Vector3.zero);
                if(plane.Raycast(ray,out float distance) && distance<15)
                { Room.Move(ray.GetPoint(distance)); valid=Room.IsValid(Room.Held); closest=Mathf.Min(closest,distance); }
            }
            if(line) Draw(line,ray.origin,ray.GetPoint(closest),Room.Held?(valid?Color.green:Color.red):Color.cyan,hit||valid);
            if(!click) return;
            if(button) { Room.Command(button); return; }
            var door=target?target.GetComponentInParent<PlanDoor>():null;
            if(door && !Room.Held) { if(Vector3.Distance(View.transform.position,target.ClosestPoint(View.transform.position))<=3) door.Toggle(); else Room.Message("Move closer to the door");return; }
            if(Room.Held) { if(valid) Room.Place(); else Room.Message("Aim inside the room and keep the piece below the ceiling"); return; }
            if(target) Room.Pick(target.GetComponent<FurnitureItem>());
        }
        bool TryPointerHit(Ray ray,float range,out RaycastHit nearest)
        {
            nearest=default;float closest=range;bool found=false;
            int count=Physics.RaycastNonAlloc(ray,hits,range,~0,QueryTriggerInteraction.Ignore);
            for(int i=0;i<count;i++)
            {
                var collider=hits[i].collider;
                if(collider.transform.IsChildOf(transform))continue;
                if(Room.Held&&collider.transform.IsChildOf(Room.Held.transform))continue;
                if(hits[i].distance<=closest){nearest=hits[i];closest=nearest.distance;found=true;}
            }
            return found;
        }
        void DrawBlockedPointer(LineRenderer line,Ray ray,float range)
        {
            bool hit=TryPointerHit(ray,range,out var nearest);
            Draw(line,ray.origin,hit?nearest.point:ray.GetPoint(range),Color.gray,hit);
        }
        static void Draw(LineRenderer line,Vector3 from,Vector3 to,Color color,bool showTarget=true)
        {
            line.SetPosition(0,from); line.SetPosition(1,to); line.startColor=color; line.endColor=color;
            var visual=line.GetComponent<VRPointerVisual>();
            if(visual)visual.SetTarget(to-(to-from).normalized*.012f,color,showTarget);
        }
        void OnGUI()
        {
            using var screen=DesktopGUI.Begin(this);
            if(InMenu) return;
            if(VRDesktopSurface.Current && VRDesktopSurface.Current.IsActive)
            {
                if(IsRoomMenuOpen) DrawRoomMenu();
                return;
            }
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
            if(IsExitConfirmationOpen)
            {
                GUI.Label(new Rect(115,118,670,35),"EXIT APPLICATION?");
                GUI.Label(new Rect(115,165,670,65),"Unsaved changes will be lost. Save and Exit saves the current room only.");
                GUI.Label(new Rect(115,244,670,60),Room.Held?"Place or cancel the held furniture before saving.":Room.Status);
                GUI.enabled=!Room.Held;
                if(GUI.Button(new Rect(115,330,670,48),"SAVE CURRENT ROOM AND EXIT"))ConfirmExit(true);
                GUI.enabled=true;
                if(GUI.Button(new Rect(115,400,670,48),"EXIT WITHOUT SAVING"))ConfirmExit(false);
                if(GUI.Button(new Rect(115,500,670,48),"CANCEL / KEEP DESIGNING"))CancelExit();
                GUI.matrix=old;return;
            }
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
            if(GUI.Button(new Rect(115,605,465,48),"BACK TO HOME / CHOOSE MAP")) { CloseRoomMenu();Room.StartScreen.Show(); }
            if(GUI.Button(new Rect(595,605,190,48),"EXIT APP"))RequestExit();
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
