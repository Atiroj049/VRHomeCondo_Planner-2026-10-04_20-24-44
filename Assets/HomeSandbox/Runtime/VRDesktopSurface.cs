using System;
using System.Collections.Generic;
using UnityEngine;
using Screen = HomeSandbox.DesktopScreen;
using UnityEngine.XR;

namespace HomeSandbox
{
    // Presents the existing immediate-mode desktop screens in world space.
    public sealed class VRDesktopSurface : MonoBehaviour
    {
        public SandboxInput Player;
        public static VRDesktopSurface Current { get; private set; }
        public sealed class Batch
        {
            public readonly List<Node> Nodes=new List<Node>();
            public readonly List<Rect> Controls=new List<Rect>();
            public int Cursor;
            public int Frame;
        }
        public sealed class Node
        {
            public GameObject Root;
            public Renderer Renderer;
            public TextMesh Text;
            public Material Material;
            public bool IsText;
            public Rect Bounds;
        }
        readonly Dictionary<int,Batch> batches=new Dictionary<int,Batch>();
        Transform surface;
        Vector2 pointer;
        bool pointerValid,pressed,rightClick,held;
        float scrollDelta;
        int screenState=int.MinValue;
        bool positioned;
        string focusKey,focusValue;
        bool edited;
        public const float MenuDistance=1.2f;
        public Rect PresentationRect
        {
            get
            {
                if(!Player||!Player.Room||!Player.Room.StartScreen)return new Rect(0,0,1280,720);
                var flow=Player.Room.StartScreen;
                if(flow.IsOpen)
                {
                    if(flow.GetComponent<FloorPlanImport>()?.IsOpen==true)
                    {return new Rect(0,0,Screen.width,Screen.height);}
                    return new Rect(0,0,1280,720);
                }
                if(Player.IsRoomMenuOpen)return new Rect(280,60,720,630);
                if(Player.Room.AssetMenu&&Player.Room.AssetMenu.IsOpen)
                {float scale=Mathf.Min(Screen.width/900f,Screen.height/700f);return new Rect(25*scale,65*scale,650*scale,585*scale);}
                return new Rect(0,0,1280,720);
            }
        }
        public float PresentationWidth => Player&&!Player.Room.StartScreen.IsOpen&&Player.Room.AssetMenu&&Player.Room.AssetMenu.IsOpen?.9f:1.15f;
        public float PixelScale => PresentationWidth/PresentationRect.width;
        public bool IsTyping => focusKey!=null;
        public bool HasOpenPanel => Player && Player.Room && Player.Room.StartScreen &&
            (Player.Room.StartScreen.IsOpen || Player.IsRoomMenuOpen ||
            (Player.Room.AssetMenu && Player.Room.AssetMenu.IsOpen));
        public bool IsActive => XRSettings.isDeviceActive
#if UNITY_EDITOR
            || PreviewInEditor
#endif
            ;
#if UNITY_EDITOR
        [NonSerialized] public bool PreviewInEditor;
#endif

        void Awake()
        {
            Current=this;
            var go=new GameObject("PC menus / VR screen"); surface=go.transform;
        }
        void LateUpdate()
        {
            bool xr=IsActive;
            surface.gameObject.SetActive(xr && HasOpenPanel);
            if(!xr || !HasOpenPanel) { positioned=false;focusKey=null;pointerValid=false;return; }
            var flow=Player.Room.StartScreen;
            int state=(flow.IsOpen?1:0)+(Player.IsRoomMenuOpen?2:0)+(Player.Room.AssetMenu && Player.Room.AssetMenu.IsOpen?4:0)+(flow.GetComponent<FloorPlanImport>()?.IsOpen==true?8:0);
            if(state!=screenState) { screenState=state;positioned=false;focusKey=null; }
            if(!positioned)
            {
                var head=InputDevices.GetDeviceAtXRNode(XRNode.Head);
                if((head.TryGetFeatureValue(CommonUsages.isTracked,out bool tracked) && tracked)
#if UNITY_EDITOR
                    || PreviewInEditor
#endif
                    )
                {
                    var eye=Player.View.transform;var forward=Vector3.ProjectOnPlane(eye.forward,Vector3.up);
                    if(forward.sqrMagnitude>.001f)
                    {
                        surface.SetPositionAndRotation(eye.position+forward.normalized*MenuDistance,Quaternion.LookRotation(forward,Vector3.up));
                        positioned=true;
                    }
                }
            }
            foreach(var batch in batches.Values)
                if(batch.Frame<Time.frameCount-1) foreach(var node in batch.Nodes) node.Root.SetActive(false);
        }
        public Batch BeginBatch(MonoBehaviour owner)
        {
            int id=owner.GetInstanceID();
            if(!batches.TryGetValue(id,out var batch)) { batch=new Batch();batches.Add(id,batch); }
            batch.Cursor=0; batch.Controls.Clear();batch.Frame=Time.frameCount;return batch;
        }
        public void EndBatch(Batch batch)
        { for(int i=batch.Cursor;i<batch.Nodes.Count;i++)batch.Nodes[i].Root.SetActive(false); }
        Node Next(Batch batch,bool text)
        {
            int index=batch.Cursor++;
            Node n;
            if(index>=batch.Nodes.Count) { n=new Node();batch.Nodes.Add(n); }
            else n=batch.Nodes[index];
            if(!n.Root || n.IsText!=text)
            {
                if(n.Root)Destroy(n.Root);if(n.Material)Destroy(n.Material);
                n.IsText=text;
                if(text)
                {
                    n.Root=new GameObject("Desktop label");n.Text=n.Root.AddComponent<TextMesh>();n.Text.fontSize=64;n.Renderer=n.Root.GetComponent<Renderer>();
                }
                else
                {
                    n.Root=GameObject.CreatePrimitive(PrimitiveType.Quad);n.Root.name="Desktop surface element";
                    n.Root.GetComponent<Collider>().enabled=false;
                    n.Renderer=n.Root.GetComponent<Renderer>();n.Material=new Material(Shader.Find("HomeSandbox/VRDesktopSurface"));n.Renderer.sharedMaterial=n.Material;
                }
                n.Root.transform.SetParent(surface,false);
            }
            n.Root.SetActive(true);return n;
        }
        public void Draw(Batch batch,Rect rect,Color color,Texture texture,Rect uv,float angle,int depth)
        {
            var n=Next(batch,false);float z=-.0002f*batch.Cursor+depth*.003f;
            n.Bounds=rect;
            n.Renderer.sortingOrder=-depth*200+batch.Cursor;
            var center=PresentationRect.center;
            n.Root.transform.localPosition=new Vector3((rect.center.x-center.x)*PixelScale,(center.y-rect.center.y)*PixelScale,z);
            n.Root.transform.localRotation=Quaternion.Euler(0,0,-angle);
            n.Root.transform.localScale=new Vector3(rect.width*PixelScale,rect.height*PixelScale,1);
            n.Material.color=color;n.Material.mainTexture=texture?texture:Texture2D.whiteTexture;
            n.Material.mainTextureScale=uv.size;n.Material.mainTextureOffset=uv.position;
        }
        public void DrawText(Batch batch,Rect rect,string text,Color color,int pixels,TextAnchor anchor,bool wrap,int depth,FontStyle fontStyle=FontStyle.Normal)
        {
            if(wrap)text=Wrap(text,Mathf.Max(1,(int)(rect.width/(pixels*.52f))));
            var n=Next(batch,true);n.Text.text=text;n.Text.color=color;n.Text.anchor=anchor;
            n.Bounds=rect;
            n.Text.fontStyle=fontStyle;
            n.Renderer.sortingOrder=-depth*200+batch.Cursor;
            n.Text.characterSize=pixels*PixelScale*10f/64f;
            bool middle=anchor==TextAnchor.MiddleCenter||anchor==TextAnchor.MiddleLeft||anchor==TextAnchor.MiddleRight;
            bool center=anchor==TextAnchor.UpperCenter||anchor==TextAnchor.MiddleCenter||anchor==TextAnchor.LowerCenter;
            float x=center?rect.center.x:rect.x+3,y=middle?rect.center.y:rect.y+2;
            var centerPoint=PresentationRect.center;
            n.Root.transform.localPosition=new Vector3((x-centerPoint.x)*PixelScale,(centerPoint.y-y)*PixelScale,-.0002f*batch.Cursor-.0001f+depth*.003f);
            n.Root.transform.localRotation=Quaternion.identity;n.Root.transform.localScale=Vector3.one;
        }
        static string Wrap(string value,int limit)
        {
            var lines=value.Split('\n');for(int i=0;i<lines.Length;i++)
            {
                string current="",output="";foreach(var word in lines[i].Split(' '))
                {if(current.Length>0&&current.Length+word.Length+1>limit){output+=current+"\n";current="";}current+=(current.Length>0?" ":"")+word;}
                lines[i]=output+current;
            }return string.Join("\n",lines);
        }
        public bool Point(Ray ray,bool click,bool down,bool secondary,float scroll,out Vector3 end)
        {
            end=ray.GetPoint(4);pointerValid=false;pressed=false;rightClick=false;held=false;
            if(!HasOpenPanel || !surface.gameObject.activeInHierarchy)return false;
            var plane=new Plane(surface.forward,surface.position);
            if(!plane.Raycast(ray,out float distance)||distance>15)return false;
            var center=PresentationRect.center;
            // UI elements sit in front of the screen plane to establish draw order.
            // End the beam on the nearest visible element, including panel backgrounds.
            foreach(var batch in batches.Values)
                if(batch.Frame>=Time.frameCount-1)foreach(var node in batch.Nodes)
                {
                    if(!node.Root||!node.Root.activeInHierarchy)continue;
                    var face=new Plane(surface.forward,node.Root.transform.position);
                    if(!face.Raycast(ray,out float candidate)||candidate>distance)continue;
                    var point=surface.InverseTransformPoint(ray.GetPoint(candidate));
                    var pixel=new Vector2(point.x/PixelScale+center.x,center.y-point.y/PixelScale);
                    if(node.Bounds.Contains(pixel))distance=candidate;
                }
            end=ray.GetPoint(distance);var local=surface.InverseTransformPoint(end);
            pointer=new Vector2(local.x/PixelScale+center.x,center.y-local.y/PixelScale);
            if(!PresentationRect.Contains(pointer))return false;
            bool hit=false;
            foreach(var batch in batches.Values)
                if(batch.Frame>=Time.frameCount-1)foreach(var rect in batch.Controls)if(rect.Contains(pointer)){hit=true;break;}
            var f=Player.Room.StartScreen;
            bool modal=f.IsOpen||Player.IsRoomMenuOpen||(Player.Room.AssetMenu&&Player.Room.AssetMenu.IsOpen);
            bool interactive=hit||modal;
            pointerValid=true;pressed=interactive&&click;rightClick=interactive&&secondary;held=interactive&&down;scrollDelta=interactive?scroll*20:0;
            return true;
        }
        public Vector2 Pointer => pointer;
        public bool Pressed => pointerValid&&pressed;
        public bool Secondary => pointerValid&&rightClick;
        public bool Click(Rect rect,bool consume=true)
        {
            if(!Pressed||!rect.Contains(pointer))return false;
            if(focusKey!=null && KeyboardRect.Contains(pointer) && !DesktopGUI.KeyboardPass)return false;
            if(consume) { pressed=false;rightClick=false; }return true;
        }
        public bool Drag(Rect rect) => pointerValid&&held&&rect.Contains(pointer);
        public float Scroll(Rect rect) { if(!pointerValid||!rect.Contains(pointer))return 0;var delta=scrollDelta;scrollDelta=0;return delta; }
        public void Consume() { pressed=false;rightClick=false; }
        public string Field(string key,string value,Rect rect)
        {
            if(Click(rect)) { focusKey=key;focusValue=value;edited=false; }
            if(key==focusKey&&edited) { edited=false;return focusValue; }
            if(key==focusKey)focusValue=value;
            return value;
        }
        Rect KeyboardRect
        {get{var area=PresentationRect;return new Rect(area.x+area.width*.05f,area.y+area.height*.60f,area.width*.90f,area.height*.37f);}}
        void OnGUI()
        {
            if(!IsActive||focusKey==null)return;
            using(DesktopGUI.Begin(this))
            {
                DesktopGUI.KeyboardPass=true;DesktopGUI.matrix=Matrix4x4.identity;DesktopGUI.depth=-50;
                var area=KeyboardRect;DesktopGUI.Box(area,"CONTROLLER KEYBOARD");
                string[] rows={"1234567890","QWERTYUIOP","ASDFGHJKL","ZXCVBNM./",":\\-_"};
                float unit=area.width/11f,height=area.height/7f;
                for(int row=0;row<rows.Length;row++)for(int i=0;i<rows[row].Length;i++)
                    if(DesktopGUI.Button(new Rect(area.x+unit*(i+.5f),area.y+height*(row+1),unit-4,height-4),rows[row][i].ToString())) { focusValue+=rows[row][i];edited=true; }
                if(DesktopGUI.Button(new Rect(area.x+unit*.5f,area.y+height*6,unit*3-4,height-4),"SPACE")){focusValue+=" ";edited=true;}
                if(DesktopGUI.Button(new Rect(area.x+unit*3.5f,area.y+height*6,unit*3-4,height-4),"BACKSPACE")){if(focusValue.Length>0)focusValue=focusValue.Substring(0,focusValue.Length-1);edited=true;}
                if(DesktopGUI.Button(new Rect(area.x+unit*6.5f,area.y+height*6,unit*4-4,height-4),"DONE"))focusKey=null;
                DesktopGUI.KeyboardPass=false;
            }
        }
        void OnDestroy()
        {
            if(Current==this)Current=null;
            foreach(var batch in batches.Values)foreach(var node in batch.Nodes)if(node.Material)Destroy(node.Material);
            if(surface)Destroy(surface.gameObject);
        }
    }
}
