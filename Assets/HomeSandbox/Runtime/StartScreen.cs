using UnityEngine;
using Screen = HomeSandbox.DesktopScreen;
using GUI = HomeSandbox.DesktopGUI;
using UnityEngine.XR;
namespace HomeSandbox
{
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
        GUIStyle title, subtitle, body, button;
        void Start()
        {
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
            for(int i=0;i<Maps.Length;i++) Maps[i].gameObject.SetActive(i==index);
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
            Player.SetViewPose(new Vector3(0,0,-8),Quaternion.identity);
        }
        public void Enter()
        {
            Interior.SetActive(true); Welcome.SetActive(false); IsOpen=false;
            Vector3 spawn=Maps!=null && Maps.Length>0?Maps[SelectedMap].Spawn:new Vector3(0,0,-4);
            if(entered && Maps!=null && Maps.Length>0 && Maps[SelectedMap].WalkBoundary!=null && !PlanWalkBoundary.Contains(Maps[SelectedMap].WalkBoundary,new Vector2(returnPosition.x,returnPosition.z),.3f)) entered=false;
            Player.SetViewPose(entered?returnPosition:spawn,entered?returnRotation:Quaternion.identity);
            entered=true;
        }
        void OnGUI()
        {
            using var screen=DesktopGUI.Begin(this);
            if(!IsOpen) return;
            var import=GetComponent<FloorPlanImport>(); if(import && import.IsOpen) return;
            if(title==null)
            {
                title=new GUIStyle(GUI.skin.label){fontSize=52,fontStyle=FontStyle.Bold}; title.normal.textColor=new Color(.93f,.91f,.84f);
                subtitle=new GUIStyle(GUI.skin.label){fontSize=17}; subtitle.normal.textColor=new Color(.77f,.64f,.43f);
                body=new GUIStyle(GUI.skin.label){fontSize=19,wordWrap=true}; body.normal.textColor=new Color(.72f,.78f,.77f);
                button=new GUIStyle(GUI.skin.button){fontSize=21,fontStyle=FontStyle.Bold};
            }
            var old=GUI.matrix; GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1280f,Screen.height/720f,1));
            var color=GUI.color; GUI.color=new Color(.045f,.09f,.085f); GUI.DrawTexture(new Rect(0,0,1280,720),Texture2D.whiteTexture); GUI.color=color;
            GUI.Label(new Rect(90,75,1050,35),Maps!=null && Maps.Length>0?"HOME / SANDBOX                                      THE SPACE COLLECTION   /   "+Maps.Length.ToString("00"):"HOME / SANDBOX                                      MODERN RESIDENCE   /   01",subtitle);
            // Draw the entry point after this menu's background, with the same scaling.
            if(import && GUI.Button(new Rect(850,65,342,48),"IMPORT FLOOR PLAN",button))
            {
                import.Open();
                GUI.matrix=old;
                return;
            }
            if(Maps!=null && Maps.Length>0)
            {
                DrawMaps(); GUI.matrix=old; return;
            }
            GUI.Label(new Rect(90,157,1100,140),"Make room\nfor your imagination.",title);
            GUI.Label(new Rect(94,330,1000,38),"2 BEDROOMS     /     2 BATHROOMS     /     BUILT-IN KITCHEN",subtitle);
            GUI.Label(new Rect(94,389,790,90),"Explore a modern 120 m² condo. Arrange furniture, refine your space and save your own layout.",body);
            if(GUI.Button(new Rect(94,508,360,64),entered?"RESUME DESIGN   >":"ENTER RESIDENCE   >",button)) Enter();
            GUI.Label(new Rect(94,610,1050,65),"DESKTOP  WASD to walk · Right mouse to look · Click to arrange\nQUEST  Right trigger to select · Left trigger to teleport",body);
            GUI.matrix=old;
        }
        void DrawMaps()
        {
            GUI.Label(new Rect(90,125,1100,75),"Choose your next space.",title);
            GUI.Label(new Rect(94,205,1100,40),"Choose a floor plan or import your own image. Layouts save separately.",body);
            for(int i=0;i<Maps.Length;i++)
            {
                var map=Maps[i]; float slot=1120f/Maps.Length, card=slot-18; float x=90+i*slot;
                var previous=GUI.color; GUI.color=i==SelectedMap?new Color(.24f,.33f,.29f):new Color(.10f,.15f,.15f);
                GUI.DrawTexture(new Rect(x,268,card,284),Texture2D.whiteTexture); GUI.color=previous;
                if(map.Preview) GUI.DrawTexture(new Rect(x+10,278,card-20,152),map.Preview,ScaleMode.ScaleToFit);
                GUI.Label(new Rect(x+14,438,card-28,30),map.Title,subtitle);
                GUI.Label(new Rect(x+14,472,card-28,80),map.Description,body);
                if(GUI.Button(new Rect(x,268,card,284),GUIContent.none,GUIStyle.none)) SelectMap(i);
            }
            var selected=Maps[SelectedMap];
            GUI.Label(new Rect(94,582,655,32),"SELECTED / "+selected.Title+(selected.Visited?"  ·  Layout kept in this session":""),subtitle);
            if(GUI.Button(new Rect(850,580,342,58),selected.Visited?"RESUME THIS MAP  >":"ENTER THIS MAP  >",button)) Enter();
            GUI.Label(new Rect(94,650,1100,35),"Return with MAIN MENU · SAVE / LOAD are independent for each map",body);
        }
    }
}
