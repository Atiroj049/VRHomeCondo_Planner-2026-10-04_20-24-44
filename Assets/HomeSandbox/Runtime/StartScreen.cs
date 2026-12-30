using UnityEngine;
using Screen = HomeSandbox.DesktopScreen;
using GUI = HomeSandbox.DesktopGUI;
using UnityEngine.XR;
namespace HomeSandbox
{
    [ExecuteAlways]
    public sealed class StartScreen : MonoBehaviour
    {
        public GameObject Interior, Welcome;
        public SandboxInput Player;
        public SandboxMap[] Maps;
        public TextMesh MapLabel;
        public Transform SharedCatalog;
        public int SelectedMap { get; private set; }
        public bool IsOpen { get; private set; } = true;
        Vector3 returnPosition;
        Quaternion returnRotation;
        bool entered;
        [System.NonSerialized] GUIStyle title, subtitle, body, button,caption;
        void Start()
        {
            if(!Application.IsPlaying(gameObject))return;
            if(Maps!=null && Maps.Length>0)
            {
                foreach(Transform child in Welcome.transform) child.gameObject.SetActive(false);
                SelectMap(0);
            }
            Show(); GetComponent<FloorPlanImport>()?.Restore();
        }
        public void SelectMap(int index)
        {
            if(!IsOpen || Maps==null || index<0 || index>=Maps.Length) return;
            Player.Room.Cancel();
            SelectedMap=index;
            // Menu previews use textures; a map may also be a separate scene root.
            foreach(var candidate in Maps)candidate.gameObject.SetActive(false);
            var map=Maps[index]; var room=Player.Room;
            room.FurnitureRoot=map.Furniture; room.HalfSize=map.HalfSize; room.LayoutKey=map.Id;
            room.Items.Clear(); room.Items.AddRange(map.Furniture.GetComponentsInChildren<FurnitureItem>(true));
            entered=map.Visited; returnPosition=map.ReturnPosition; returnRotation=map.ReturnRotation;
            if(SharedCatalog) SharedCatalog.position=new Vector3(0,1.55f,-map.HalfSize.y+.14f);
            if(MapLabel) MapLabel.text=map.Title+"\n"+map.Description;
            room.Message("Selected: "+map.Title);
        }
        public void Show()
        {
            if(Player.Room.AssetMenu) Player.Room.AssetMenu.Close();
            Player.Room.Cancel();
            if(!IsOpen)
            {
                returnPosition=Player.View.transform.position; returnPosition.y=Player.transform.position.y;
                returnRotation=Quaternion.Euler(0,Player.View.transform.eulerAngles.y,0);
            }
            if(Maps!=null && Maps.Length>0 && !IsOpen)
            { var map=Maps[SelectedMap]; map.ReturnPosition=returnPosition; map.ReturnRotation=returnRotation; map.Visited=entered; }
            IsOpen=true; Interior.SetActive(false); Welcome.SetActive(true);
            if(Maps!=null)foreach(var map in Maps)map.gameObject.SetActive(false);
            Player.SetViewPose(new Vector3(0,0,-8),Quaternion.identity);
        }
        public void Enter()
        {
            Interior.SetActive(true); Welcome.SetActive(false); IsOpen=false;
            if(Maps!=null && Maps.Length>0)Maps[SelectedMap].gameObject.SetActive(true);
            if(Maps!=null && Maps.Length>0)RoomCeiling.Ensure(Maps[SelectedMap]);
            if(Maps!=null && Maps.Length>0)CondoExterior.Ensure(Maps[SelectedMap],Player);
            if(Maps!=null && Maps.Length>0)WallSurfaceCleanup.Ensure(Maps[SelectedMap]);
            Vector3 spawn=Maps!=null && Maps.Length>0?Maps[SelectedMap].Spawn:new Vector3(0,0,-4);
            if(entered && Maps!=null && Maps.Length>0 && Maps[SelectedMap].WalkBoundary!=null && !PlanWalkBoundary.Contains(Maps[SelectedMap].WalkBoundary,new Vector2(returnPosition.x,returnPosition.z),.3f)) entered=false;
            Player.SetViewPose(entered?returnPosition:spawn,entered?returnRotation:Quaternion.identity);
            entered=true;
        }
        static readonly Color Paper=new Color(.976f,.970f,.953f);
        static readonly Color Ink=new Color(.16f,.17f,.16f);
        static readonly Color Sage=new Color(.34f,.43f,.35f);

        static void Fill(Rect rect,Color tint)
        {
            var saved=GUI.color;
            GUI.color=tint;
            GUI.DrawTexture(rect,Texture2D.whiteTexture);
            GUI.color=saved;
        }
        static GUIStyle LabelStyle(int size,Color tint,FontStyle weight=FontStyle.Normal)
        {
            var style=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=weight,wordWrap=true,alignment=TextAnchor.MiddleLeft};
            style.normal.textColor=tint;
            return style;
        }
        bool Action(Rect rect,string caption,bool primary)
        {
            Fill(rect,primary?Sage:Ink);
            if(!primary)Fill(new Rect(rect.x+1,rect.y+1,rect.width-2,rect.height-2),Paper);
            GUI.Label(new Rect(rect.x+17,rect.y,rect.width-26,rect.height),caption,primary?button:subtitle);
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }
        void OnGUI()
        {
            // In the editor, paint the actual menu without dispatching gameplay input.
            if(!Application.IsPlaying(gameObject) && Event.current.type!=EventType.Repaint)return;
            using var screen=DesktopGUI.Begin(this);
            if(!IsOpen)return;
            var import=GetComponent<FloorPlanImport>();
            if(import && import.IsOpen)return;
            if(title==null || caption==null)
            {
                title=LabelStyle(36,Ink,FontStyle.Bold);
                subtitle=LabelStyle(20,Ink);
                caption=LabelStyle(16,Sage,FontStyle.Bold);
                body=LabelStyle(23,new Color(.32f,.34f,.32f));
                button=LabelStyle(24,Color.white,FontStyle.Bold);
            }
            var old=GUI.matrix;
            try
            {
                Fill(new Rect(0,0,Screen.width,Screen.height),Paper);
                float fit=Mathf.Min(Screen.width/1280f,Screen.height/720f);
                GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*fit)/2,(Screen.height-720*fit)/2,0),Quaternion.identity,new Vector3(fit,fit,1));
                Fill(new Rect(0,0,1280,720),Paper);
                Fill(new Rect(38,23,22,22),Sage);
                Fill(new Rect(42,27,14,14),Paper);
                Fill(new Rect(47,34,9,3),Sage);
                GUI.Label(new Rect(72,12,520,48),"Home / Sandbox",subtitle);
                Fill(new Rect(38,66,1204,1),new Color(.72f,.73f,.70f));
                if(import && Action(new Rect(1000,12,242,44),"Import floor plan",false)){import.Open();return;}
                if(Maps!=null && Maps.Length>0)DrawMaps();
                else
                {
                    GUI.Label(new Rect(58,160,920,90),"Modern Residence",title);
                    if(Action(new Rect(58,315,360,60),entered?"Resume design  >":"Enter residence  >",true))Enter();
                }
            }
            finally{GUI.matrix=old;}
        }
        void DrawMaps()
        {
            var selected=Maps[SelectedMap];
            GUI.Label(new Rect(48,80,660,28),"PLAN LIBRARY",caption);
            if(selected.Preview)GUI.DrawTexture(new Rect(52,117,706,362),selected.Preview,ScaleMode.ScaleToFit);
            Fill(new Rect(797,110,1,365),new Color(.76f,.77f,.74f));
            GUI.Label(new Rect(838,126,390,32),"SPACE   "+(SelectedMap+1).ToString("00")+"   /   "+Maps.Length.ToString("00"),caption);
            GUI.Label(new Rect(838,173,406,88),selected.Title,title);
            string details=(selected.Description??"").Replace(" m / "," m\n");
            GUI.Label(new Rect(838,264,400,105),details,body);
            if(Action(new Rect(838,401,376,62),selected.Visited?"Resume this map  >":"Enter this map  >",true)){Enter();return;}
            Fill(new Rect(38,506,1204,1),new Color(.72f,.73f,.70f));
            float slot=1204f/Maps.Length;
            for(int i=0;i<Maps.Length;i++)
            {
                var map=Maps[i];float x=38+i*slot;
                if(i==SelectedMap)Fill(new Rect(x+3,522,slot-6,175),new Color(.91f,.93f,.895f));
                if(map.Preview)GUI.DrawTexture(new Rect(x+16,535,slot-32,102),map.Preview,ScaleMode.ScaleToFit);
                GUI.Label(new Rect(x+12,644,slot-22,45),map.Title,subtitle);
                if(i==SelectedMap)Fill(new Rect(x+5,696,slot-10,5),Sage);
                if(GUI.Button(new Rect(x,520,slot,184),GUIContent.none,GUIStyle.none))SelectMap(i);
            }
        }
    }
}
