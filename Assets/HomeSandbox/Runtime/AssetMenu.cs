using UnityEngine;
using Screen = HomeSandbox.DesktopScreen;
using GUI = HomeSandbox.DesktopGUI;
using UnityEngine.XR;
namespace HomeSandbox
{
    public sealed class AssetMenu : MonoBehaviour
    {
        public RoomSandbox Room;
        public SandboxInput Player;
        public bool IsOpen { get; private set; }
        GameObject panel;
        Material material;
        int page;
        string search="";
        const int PageSize=8;
        readonly FurniturePreview previews=new FurniturePreview();
        int previewPage=-1;
        string previewSearch;
        GUIStyle cardLabel;
        public void Toggle() { if(Room.StartScreen.IsOpen) return; if(IsOpen) Close(); else { Player.CloseRoomMenu(); IsOpen=true; BuildPanel(); } }
        public void Close() { IsOpen=false;previews.Clear(); if(Player) Player.CloseRoomMenu(); if(panel) { panel.SetActive(false); Destroy(panel); } }
        public void ChangePage(int direction)
        {
            int max=Mathf.Max(0,(Room.Library.Entries.Length-1)/PageSize); page=Mathf.Clamp(page+direction,0,max);
            BuildPanel();
        }
        public void Spawn(int index)
        { if(index<0 || index>=Room.Library.Entries.Length) return; Room.BeginAsset(Room.Library.Entries[index].Key); Close(); }
        void BuildPanel()
        {
            if(panel) { panel.SetActive(false); Destroy(panel); }
            if(!material) { material=new Material(Shader.Find("Standard")); material.color=new Color(.07f,.17f,.16f); }
            panel=new GameObject("Apartment catalog / runtime");
            var forward=Player.View.transform.forward; forward.y=0; if(forward.sqrMagnitude<.01f) forward=Vector3.forward; forward.Normalize();
            panel.transform.position=Player.View.transform.position+forward*1.8f;
            panel.transform.rotation=Quaternion.LookRotation(forward,Vector3.up);
            Label("APARTMENT KIT / "+(page+1),new Vector3(-.95f,.77f,0),.018f);
            for(int row=0;row<PageSize;row++)
            {
                int index=page*PageSize+row; if(index>=Room.Library.Entries.Length) break;
                var entry=Room.Library.Entries[index]; Button(entry.Name,new Vector3(0,.5f-row*.145f,0),14,index);
            }
            Button("< PREVIOUS",new Vector3(-.6f,-.82f,0),13,-1,.58f);
            Button("NEXT >",new Vector3(0,-.82f,0),13,1,.58f);
            Button("CLOSE",new Vector3(.6f,-.82f,0),12,0,.58f);
            panel.SetActive(false);
        }
        void Label(string text,Vector3 position,float size)
        {
            var go=new GameObject(text); go.transform.SetParent(panel.transform,false); go.transform.localPosition=position;
            var mesh=go.AddComponent<TextMesh>(); mesh.text=text; mesh.fontSize=48; mesh.characterSize=size; mesh.anchor=TextAnchor.UpperLeft;
        }
        void Button(string label,Vector3 pos,int command,int id,float width=1.9f)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.transform.SetParent(panel.transform,false); go.transform.localPosition=pos;
            go.transform.localScale=new Vector3(width,.13f,.025f); go.GetComponent<Renderer>().sharedMaterial=material;
            var b=go.AddComponent<RoomButton>(); b.Command=command; b.ItemId=id;
            Label(label,pos+new Vector3(-width/2+.02f,.052f,-.025f),.009f);
        }
        void OnGUI()
        {
            using var screen=DesktopGUI.Begin(this);
            if(Room.StartScreen.IsOpen) return;
            if(!(VRDesktopSurface.Current && VRDesktopSurface.Current.IsActive) &&
                GUI.Button(new Rect(Screen.width-252,12,130,32),IsOpen?"CLOSE ASSETS [Tab]":"ASSETS [Tab]")) Toggle();
            if(!IsOpen) return;
            if(previewPage!=page || previewSearch!=search) { previews.Clear();previewPage=page;previewSearch=search; }
            if(cardLabel==null) cardLabel=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true,fontSize=12};
            var old=GUI.matrix; float scale=Mathf.Min(Screen.width/900f,Screen.height/700f); GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            var backdrop=GUI.color; GUI.color=new Color(.09f,.13f,.14f); GUI.DrawTexture(new Rect(25,65,650,585),Texture2D.whiteTexture); GUI.color=backdrop;
            GUI.Box(new Rect(25,65,650,585),"APARTMENT KIT / FURNITURE LIBRARY");
            GUI.Label(new Rect(45,95,570,24),"Sample prices in THB. Click a model, then click the floor to place it.");
            string next=GUI.TextField(new Rect(45,128,485,28),search); if(next!=search) { search=next; page=0; }
            if(GUI.Button(new Rect(540,128,110,28),"Close")) Close();
            int found=0,shown=0;
            for(int i=0;i<Room.Library.Entries.Length;i++)
            {
                var e=Room.Library.Entries[i]; if(!string.IsNullOrEmpty(search) && (e.Name+e.Category).IndexOf(search,System.StringComparison.OrdinalIgnoreCase)<0) continue;
                if(found++<page*PageSize || shown>=PageSize) continue;
                float x=45+(shown%4)*152,y=170+(shown/4)*187;
                var card=new Rect(x,y,144,179);
                GUI.Box(card,GUIContent.none);
                if(Event.current.type==EventType.Repaint)
                {
                    var texture=previews.Get(e);
                    if(texture) GUI.DrawTexture(new Rect(x+5,y+5,134,104),texture,ScaleMode.ScaleToFit);
                }
                GUI.Label(new Rect(x+5,y+109,134,43),e.Name,cardLabel);
                GUI.Label(new Rect(x+5,y+151,134,23),e.HasPrice?"THB "+e.PriceTHB.ToString("N0"):e.Category,cardLabel);
                if(GUI.Button(card,new GUIContent("",e.Category+" / "+e.Name+" - Click to place"),GUIStyle.none)) Spawn(i);
                shown++;
            }
            if(GUI.Button(new Rect(45,560,150,34),"< Previous")) page=Mathf.Max(0,page-1);
            GUI.Label(new Rect(220,565,200,30),"Page "+(page+1)+" / "+Mathf.Max(1,Mathf.CeilToInt(found/(float)PageSize)));
            if(GUI.Button(new Rect(495,560,150,34),"Next >")) page=Mathf.Min(Mathf.Max(0,(found-1)/PageSize),page+1);
            GUI.Label(new Rect(45,610,580,25),"Click an existing piece to pick it up · R rotate · Delete remove · Esc cancel");
            GUI.matrix=old;
        }
        void OnDestroy() { previews.Dispose();if(panel) Destroy(panel); if(material) Destroy(material); }
    }
}
