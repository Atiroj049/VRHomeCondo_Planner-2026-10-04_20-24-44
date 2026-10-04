using System;
using System.Collections.Generic;
using UnityEngine;
using Screen = HomeSandbox.DesktopScreen;
using UnityEngine.XR;

namespace HomeSandbox
{
    public static class DesktopScreen
    {
        // Keep the desktop design's 16:9 canvas stable in VR, independent of the mirror window.
        static bool VR => VRDesktopSurface.Current&&VRDesktopSurface.Current.IsActive;
        public static int width => VR?1280:UnityEngine.Screen.width;
        public static int height => VR?720:UnityEngine.Screen.height;
    }
    // The same screen code serves desktop IMGUI and the controller-operated VR surface.
    public static class DesktopGUI
    {
        static VRDesktopSurface surface;
        static VRDesktopSurface.Batch batch;
        static MonoBehaviour owner;
        static Matrix4x4 transform;
        static Color tint;
        static bool active,repaint,allowed;
        static int order;
        static Rect? clip;
        static Event original;
        static readonly Stack<(Matrix4x4,Rect?)> scrolls=new Stack<(Matrix4x4,Rect?)>();
        public static bool KeyboardPass;
        public static GUISkin skin => UnityEngine.GUI.skin;
        public static Matrix4x4 matrix { get=>active?transform:UnityEngine.GUI.matrix; set {if(active){transform=value;UpdateMouse();}else UnityEngine.GUI.matrix=value;} }
        public static Color color { get=>active?tint:UnityEngine.GUI.color; set {if(active)tint=value;else UnityEngine.GUI.color=value;} }
        public static bool enabled { get=>active?allowed:UnityEngine.GUI.enabled;set {if(active)allowed=value;else UnityEngine.GUI.enabled=value;} }
        public static int depth { get=>active?order:UnityEngine.GUI.depth;set {if(active)order=value;else UnityEngine.GUI.depth=value;} }
        public sealed class Scope : IDisposable
        {
            readonly bool vr;
            public Scope(bool value){vr=value;}
            public void Dispose()
            {
                if(!vr)return;
                if(repaint)surface.EndBatch(batch);
                if(Event.current.type==EventType.Used)surface.Consume();
                Event.current=original;active=false;clip=null;KeyboardPass=false;scrolls.Clear();
            }
        }
        public static Scope Begin(MonoBehaviour component)
        {
            active=VRDesktopSurface.Current&&VRDesktopSurface.Current.IsActive;
            if(!active)return new Scope(false);
            surface=VRDesktopSurface.Current;owner=component;
            repaint=Event.current.type==EventType.Repaint;
            transform=Matrix4x4.identity;tint=Color.white;allowed=true;order=0;clip=surface.PresentationRect;
            batch=repaint?surface.BeginBatch(component):null;
            original=Event.current;
            var e=new Event(original);
            if(repaint&&surface.Pressed){e.type=EventType.MouseDown;e.button=surface.Secondary?1:0;}
            Event.current=e;UpdateMouse();
            return new Scope(true);
        }
        static void UpdateMouse(){if(active)Event.current.mousePosition=transform.inverse.MultiplyPoint3x4(surface.Pointer);}
        static Rect RectOnScreen(Rect r)
        {
            Vector2 c=transform.MultiplyPoint3x4(r.center),x=transform.MultiplyVector(new Vector3(r.width,0,0)),y=transform.MultiplyVector(new Vector3(0,r.height,0));
            return new Rect(c.x-x.magnitude/2,c.y-y.magnitude/2,x.magnitude,y.magnitude);
        }
        static bool Visible(Rect r)=>!clip.HasValue||clip.Value.Overlaps(r);
        static void Control(Rect r){if(repaint&&allowed&&Visible(r))batch.Controls.Add(clip.HasValue?Intersect(r,clip.Value):r);}
        static Rect Intersect(Rect a,Rect b)=>Rect.MinMaxRect(Mathf.Max(a.xMin,b.xMin),Mathf.Max(a.yMin,b.yMin),Mathf.Min(a.xMax,b.xMax),Mathf.Min(a.yMax,b.yMax));
        static void Image(Rect r,Texture texture,Rect uv,Color c)
        {
            if(!repaint)return;var rect=RectOnScreen(r);if(!Visible(rect))return;
            if(clip.HasValue)
            {
                var cut=Intersect(rect,clip.Value);
                uv=new Rect(uv.x+(cut.xMin-rect.xMin)/rect.width*uv.width,uv.y+(rect.yMax-cut.yMax)/rect.height*uv.height,uv.width*cut.width/rect.width,uv.height*cut.height/rect.height);rect=cut;
            }
            Vector3 axis=transform.MultiplyVector(Vector3.right);
            surface.Draw(batch,rect,c,texture,uv,Mathf.Atan2(axis.y,axis.x)*Mathf.Rad2Deg,order);
        }
        static void Text(Rect r,string value,GUIStyle style)
        {
            if(!repaint||string.IsNullOrEmpty(value))return;
            var rect=RectOnScreen(r);if(!Visible(rect))return;
            float scale=transform.MultiplyVector(Vector3.up).magnitude;
            var c=style.normal.textColor*tint;if(!allowed)c*=.45f;
            if(style.wordWrap)value=Wrap(value,r.width,style);
            surface.DrawText(batch,rect,value,c,Mathf.Max(10,Mathf.RoundToInt((style.fontSize>0?style.fontSize:14)*scale)),style.alignment,false,order,style.fontStyle);
        }
        static string Wrap(string text,float width,GUIStyle style)
        {
            var output=new System.Text.StringBuilder();
            foreach(var line in text.Split('\n'))
            {
                string current="";
                foreach(var word in line.Split(' '))
                {
                    var next=current.Length==0?word:current+" "+word;
                    if(current.Length>0&&style.CalcSize(new GUIContent(next)).x>width){output.AppendLine(current);current=word;}else current=next;
                }
                output.AppendLine(current);
            }
            return output.ToString().TrimEnd('\r','\n');
        }
        static void Background(Rect r,GUIStyle style)
        {
            if(!repaint)return;
            var state=surface.Drag(RectOnScreen(r))?style.active:style.normal;
            var texture=state.background?state.background:style.normal.background;
            if(!texture)return;
            var border=style.border;
            float left=Mathf.Min(border.left,r.width/2),right=Mathf.Min(border.right,r.width/2);
            float top=Mathf.Min(border.top,r.height/2),bottom=Mathf.Min(border.bottom,r.height/2);
            float[] x={r.x,r.x+left,r.xMax-right,r.xMax},y={r.y,r.y+top,r.yMax-bottom,r.yMax};
            float[] u={0,border.left/(float)texture.width,1-border.right/(float)texture.width,1};
            float[] v={1,1-border.top/(float)texture.height,border.bottom/(float)texture.height,0};
            for(int row=0;row<3;row++)for(int col=0;col<3;col++)
                if(x[col+1]>x[col]&&y[row+1]>y[row])
                    Image(Rect.MinMaxRect(x[col],y[row],x[col+1],y[row+1]),texture,new Rect(u[col],v[row+1],u[col+1]-u[col],v[row]-v[row+1]),tint*(allowed?1:.45f));
        }
        public static bool Button(Rect r,string text)=>Button(r,new GUIContent(text),skin.button);
        public static bool Button(Rect r,string text,GUIStyle style)=>Button(r,new GUIContent(text),style);
        public static bool Button(Rect r,GUIContent text,GUIStyle style)
        {
            if(!active)return UnityEngine.GUI.Button(r,text,style);
            var rect=RectOnScreen(r);Control(rect);
            if(style!=GUIStyle.none)
            {Background(r,style);Text(r,text.text,style);}
            return repaint&&allowed&&Visible(rect)&&surface.Click(clip.HasValue?Intersect(rect,clip.Value):rect);
        }
        public static void Label(Rect r,string text)=>Label(r,new GUIContent(text),skin.label);
        public static void Label(Rect r,string text,GUIStyle style)=>Label(r,new GUIContent(text),style);
        public static void Label(Rect r,GUIContent text)=>Label(r,text,skin.label);
        public static void Label(Rect r,GUIContent text,GUIStyle style){if(!active)UnityEngine.GUI.Label(r,text,style);else Text(r,text.text,style);}
        public static void Box(Rect r,string text)=>Box(r,new GUIContent(text));
        public static void Box(Rect r,GUIContent text)
        {if(!active){UnityEngine.GUI.Box(r,text);return;}Background(r,skin.box);Text(new Rect(r.x+4,r.y+3,r.width-8,25),text.text,skin.box);}
        public static void DrawTexture(Rect r,Texture texture,ScaleMode mode=ScaleMode.StretchToFill)
        {
            if(!active){UnityEngine.GUI.DrawTexture(r,texture,mode);return;}
            if(texture&&mode==ScaleMode.ScaleToFit)
            {float scale=Mathf.Min(r.width/texture.width,r.height/texture.height);var size=new Vector2(texture.width*scale,texture.height*scale);r=new Rect(r.center-size/2,size);}
            Image(r,texture,new Rect(0,0,1,1),tint);
        }
        public static void DrawTextureWithTexCoords(Rect r,Texture texture,Rect uv){if(!active)UnityEngine.GUI.DrawTextureWithTexCoords(r,texture,uv);else Image(r,texture,uv,tint);}
        public static string TextField(Rect r,string value)
        {
            if(!active)return UnityEngine.GUI.TextField(r,value);
            var rect=RectOnScreen(r);Control(rect);Background(r,skin.textField);Text(r,value,skin.textField);
            return repaint&&allowed?surface.Field(owner.GetInstanceID()+":"+r,value,rect):value;
        }
        public static bool Toggle(Rect r,bool value,string text)
        {if(!active)return UnityEngine.GUI.Toggle(r,value,text);return Button(r,(value?"[x] ":"[ ] ")+text)?!value:value;}
        public static float HorizontalSlider(Rect r,float value,float min,float max)
        {
            if(!active)return UnityEngine.GUI.HorizontalSlider(r,value,min,max);
            var rect=RectOnScreen(r);Control(rect);Image(new Rect(r.x,r.center.y-2,r.width,4),Texture2D.whiteTexture,new Rect(0,0,1,1),Color.gray);
            Image(new Rect(r.x+Mathf.InverseLerp(min,max,value)*r.width-5,r.center.y-8,10,16),Texture2D.whiteTexture,new Rect(0,0,1,1),Color.cyan);
            return repaint&&allowed&&surface.Drag(rect)?Mathf.Lerp(min,max,Mathf.Clamp01((surface.Pointer.x-rect.x)/rect.width)):value;
        }
        public static Vector2 BeginScrollView(Rect r,Vector2 position,Rect content)
        {
            if(!active)return UnityEngine.GUI.BeginScrollView(r,position,content);
            var rect=RectOnScreen(r);Control(rect);
            if(repaint)position.y=Mathf.Clamp(position.y-surface.Scroll(rect),0,Mathf.Max(0,content.height-r.height));
            scrolls.Push((transform,clip));clip=clip.HasValue?Intersect(rect,clip.Value):rect;
            matrix=transform*Matrix4x4.Translate(new Vector3(r.x-position.x,r.y-position.y,0));return position;
        }
        public static void EndScrollView(){if(!active){UnityEngine.GUI.EndScrollView();return;}var previous=scrolls.Pop();clip=previous.Item2;matrix=previous.Item1;}
        public static void RotateAroundPivot(float angle,Vector2 pivot)
        {if(!active){GUIUtility.RotateAroundPivot(angle,pivot);return;}matrix=matrix*Matrix4x4.Translate(pivot)*Matrix4x4.Rotate(Quaternion.Euler(0,0,angle))*Matrix4x4.Translate(-pivot);}
    }
}
