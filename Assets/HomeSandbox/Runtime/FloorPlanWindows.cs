using System;
using System.Collections.Generic;
using UnityEngine;

namespace HomeSandbox
{
    public static class FloorPlanWindows
    {
        // Only suggest framed gaps on the exterior. Interior openings stay unclassified.
        public static List<Rect> Suggest(FloorPlanImport.Plan plan, Func<float,float,float> grey)
        {
            var result=new List<Rect>();
            for(int axis=0;axis<2;axis++) for(int side=0;side<2;side++)
            {
                float extent=axis==0?plan.depth:plan.width;
                float boundary=side==0?float.MaxValue:float.MinValue;
                foreach(var r in plan.walls)
                {
                    float v=axis==0?(side==0?r.yMin:r.yMax):(side==0?r.xMin:r.xMax);
                    boundary=side==0?Mathf.Min(boundary,v):Mathf.Max(boundary,v);
                }
                float inset=extent*.026f;
                float line=boundary+(side==0?inset:-inset);
                var spans=new List<Vector2>();
                foreach(var r in plan.walls)
                {
                    float lo=axis==0?r.yMin:r.xMin,hi=axis==0?r.yMax:r.xMax;
                    if(lo<=Mathf.Max(boundary,line) && hi>=Mathf.Min(boundary,line)) spans.Add(axis==0?new Vector2(r.xMin,r.xMax):new Vector2(r.yMin,r.yMax));
                }
                spans.Sort((a,b)=>a.x.CompareTo(b.x));
                if(spans.Count<2) continue;
                float end=spans[0].y;
                for(int i=1;i<spans.Count;i++)
                {
                    float start=spans[i].x, gap=start-end;
                    // Narrow gaps are ambiguous (door thresholds can also have paired strokes).
                    float span=axis==0?plan.width:plan.depth;
                    if(gap>Mathf.Max(.3f,span*.12f) && gap<span*.4f)
                    {
                        // Two separated long strokes, not a single thresholded gap.
                        var bands=new List<float>(); bool inside=false;
                        float step=extent/1024f;
                        for(float offset=-inset;offset<=inset;offset+=step)
                        {
                            int hits=0;
                            for(int s=0;s<80;s++)
                            {
                                float along=Mathf.Lerp(end,start,(s+.5f)/80f);
                                if((axis==0?grey(along,line+offset):grey(line+offset,along))<.72f) hits++;
                            }
                            bool dark=hits>=70;
                            if(dark && !inside) bands.Add(line+offset);
                            inside=dark;
                        }
                        if(bands.Count>=2)
                        {
                            float centre=(bands[0]+bands[bands.Count-1])*.5f;
                            result.Add(axis==0?new Rect(end,centre-.06f,gap,.12f):new Rect(centre-.06f,end,.12f,gap));
                        }
                    }
                    end=Mathf.Max(end,spans[i].y);
                }
            }
            return result;
        }

        public static void Build(GameObject root, Rect r, Material wall, Material frame, Material glass)
        {
            bool horizontal=r.width>=r.height;
            float length=horizontal?r.width:r.height;
            var window=new GameObject("Plan window"); window.transform.SetParent(root.transform,false);
            window.transform.localPosition=new Vector3(r.center.x,0,r.center.y);
            if(!horizontal) window.transform.localRotation=Quaternion.Euler(0,90,0);
            Part(window,"Sill wall",0,.45f,length,.9f,.12f,wall);
            Part(window,"Lintel",0,2.65f,length,.3f,.12f,wall);
            Part(window,"Glass",0,1.7f,length,1.6f,.025f,glass);
            Part(window,"Bottom frame",0,.94f,length,.08f,.14f,frame);
            Part(window,"Top frame",0,2.46f,length,.08f,.14f,frame);
            Part(window,"Left frame",-length/2+.035f,1.7f,.07f,1.6f,.14f,frame);
            Part(window,"Right frame",length/2-.035f,1.7f,.07f,1.6f,.14f,frame);
            Part(window,"Mullion",0,1.7f,.045f,1.6f,.14f,frame);
        }
        static void Part(GameObject root,string name,float x,float y,float w,float h,float d,Material material)
        {
            var go=FurnitureCatalog.Part(root,name,new Vector3(x,y,0),new Vector3(w,h,d),material);
            go.GetComponent<Collider>().enabled=true; go.AddComponent<RoomObstacle>();
        }
    }
}
