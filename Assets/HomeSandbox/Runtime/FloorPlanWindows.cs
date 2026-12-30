using System;
using System.Collections.Generic;
using UnityEngine;

namespace HomeSandbox
{
    public static class FloorPlanWindows
    {
        // Classify exterior gaps by parallel frame strokes, independent of plan width.
        public static List<Rect> Suggest(FloorPlanImport.Plan plan, Func<float,float,float> grey)
        {
            var result=new List<Rect>();
            foreach(var gap in FloorPlanOpeningGaps.Find(plan))
            {
                if(!gap.Exterior)continue;
                var opening=gap.Opening;
                bool horizontal=gap.Horizontal;
                float line=horizontal?opening.center.y:opening.center.x;
                float start=horizontal?opening.xMin:opening.yMin,end=horizontal?opening.xMax:opening.yMax;
                float step=Mathf.Max(.002f,(horizontal?plan.depth:plan.width)/1024f);
                float reach=Mathf.Max(.10f,gap.Thickness*.8f);
                // Test paired frame strokes along the gap. This also separates an adjacent
                // door and window, rather than classifying their combined span as one opening.
                const int samples=96;int runStart=-1,lastHit=-1,hits=0;
                for(int sample=0;sample<=samples;sample++)
                {
                    float along=Mathf.Lerp(start,end,(sample+.5f)/samples);
                    int bands=0;float first=0,last=0,firstTone=1,lastTone=1;bool inside=false;
                    if(sample<samples)for(float offset=-reach;offset<=reach;offset+=step)
                    {
                        float across=line+offset;
                        float centre=horizontal?grey(along,across):grey(across,along);
                        float a=horizontal?grey(along,across-step*2):grey(across-step*2,along);
                        float b=horizontal?grey(along,across+step*2):grey(across+step*2,along);
                        bool dark=centre<.94f && centre+.025f<(a+b)*.5f;
                        if(dark && !inside){if(bands==0){first=offset;firstTone=centre;}last=offset;lastTone=centre;bands++;}
                        inside=dark;
                    }
                    bool framed=bands>=2 && last-first>=step*2.5f;
                    float pane=0;
                    for(int s=1;s<8;s++)
                    {
                        float across=line+Mathf.Lerp(first,last,s/8f);
                        pane=Mathf.Max(pane,horizontal?grey(along,across):grey(across,along));
                    }
                    framed=framed && pane>Mathf.Min(firstTone,lastTone)+.025f;
                    if(framed){if(runStart<0)runStart=sample;lastHit=sample;hits++;}
                    int mullionSamples=Mathf.Max(2,Mathf.CeilToInt(.16f/(end-start)*samples));
                    if(runStart>=0 && (sample==samples || sample-lastHit>mullionSamples))
                    {
                        float a=Mathf.Lerp(start,end,runStart/(float)samples),b=Mathf.Lerp(start,end,(lastHit+1f)/samples);
                        if(a-start<.08f)a=start;if(end-b<.08f)b=end;
                        if(b-a>=.22f && hits>=(lastHit-runStart+1)*.72f)
                            result.Add(horizontal?new Rect(a,line-.04f,b-a,.08f):new Rect(line-.04f,a,.08f,b-a));
                        runStart=-1;lastHit=-1;hits=0;
                    }
                }
            }
            return result;
        }

        public static void TrimAcceptedDoors(FloorPlanImport.Plan plan)
        {
            foreach(var door in plan.doors)if(door.confirmed)
                for(int i=plan.windows.Count-1;i>=0;i--)
                {
                    var window=plan.windows[i];if(!window.Overlaps(door.opening))continue;
                    bool horizontal=window.width>=window.height;
                    float a=horizontal?window.xMin:window.yMin,b=horizontal?window.xMax:window.yMax;
                    float left=horizontal?door.opening.xMin:door.opening.yMin,right=horizontal?door.opening.xMax:door.opening.yMax;
                    plan.windows.RemoveAt(i);
                    if(left-a>=.22f)plan.windows.Add(horizontal?new Rect(a,window.y,left-a,window.height):new Rect(window.x,a,window.width,left-a));
                    if(b-right>=.22f)plan.windows.Add(horizontal?new Rect(right,window.y,b-right,window.height):new Rect(window.x,right,window.width,b-right));
                }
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
