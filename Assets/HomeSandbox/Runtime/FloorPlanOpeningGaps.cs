using System.Collections.Generic;
using UnityEngine;

namespace HomeSandbox
{
    // Shared geometric candidates. A gap alone is never evidence of a door or window.
    public static class FloorPlanOpeningGaps
    {
        public struct Gap
        {
            public Rect Opening;
            public float Thickness;
            public bool Horizontal,Exterior;
        }
        public static List<Gap> Find(FloorPlanImport.Plan plan,bool subtractWindows=false)
        {
            var result=new List<Gap>();
            if(plan.walls==null || plan.walls.Count==0)return result;
            float minX=float.MaxValue,minY=float.MaxValue,maxX=float.MinValue,maxY=float.MinValue;
            foreach(var r in plan.walls){minX=Mathf.Min(minX,r.xMin);minY=Mathf.Min(minY,r.yMin);maxX=Mathf.Max(maxX,r.xMax);maxY=Mathf.Max(maxY,r.yMax);}
            for(int axis=0;axis<2;axis++)foreach(var wall in plan.walls)
            {
                bool horizontal=axis==0;
                if(horizontal?wall.width<wall.height*2:wall.height<wall.width*2)continue;
                float line=horizontal?wall.center.y:wall.center.x;
                float thickness=horizontal?wall.height:wall.width;
                var spans=new List<Vector2>();
                foreach(var r in plan.walls)
                {
                    float lo=horizontal?r.yMin:r.xMin,hi=horizontal?r.yMax:r.xMax;
                    if(lo<=line+.015f && hi>=line-.015f)spans.Add(horizontal?new Vector2(r.xMin,r.xMax):new Vector2(r.yMin,r.yMax));
                }
                if(subtractWindows && plan.windows!=null)foreach(var r in plan.windows)
                {
                    float lo=horizontal?r.yMin:r.xMin,hi=horizontal?r.yMax:r.xMax;
                    if(lo<=line+.015f && hi>=line-.015f)spans.Add(horizontal?new Vector2(r.xMin,r.xMax):new Vector2(r.yMin,r.yMax));
                }
                spans.Sort((a,b)=>a.x.CompareTo(b.x));if(spans.Count<2)continue;
                float end=spans[0].y;
                for(int i=1;i<spans.Count;i++)
                {
                    float start=spans[i].x,length=start-end;
                    if(length>=.2f && length<=4)
                    {
                        var opening=horizontal?new Rect(end,line-.04f,length,.08f):new Rect(line-.04f,end,.08f,length);
                        bool duplicate=false,blocked=false;
                        foreach(var prior in result)if(prior.Horizontal==horizontal && (prior.Opening.center-opening.center).sqrMagnitude<.012f && Mathf.Abs((horizontal?prior.Opening.width:prior.Opening.height)-length)<.1f)duplicate=true;
                        var interior=opening;
                        if(horizontal){interior.xMin+=.002f;interior.xMax-=.002f;}else{interior.yMin+=.002f;interior.yMax-=.002f;}
                        foreach(var r in plan.walls)if(r.Overlaps(interior)){blocked=true;break;}
                        bool exterior=horizontal?Mathf.Min(Mathf.Abs(line-minY),Mathf.Abs(line-maxY))<=thickness/2+.04f:Mathf.Min(Mathf.Abs(line-minX),Mathf.Abs(line-maxX))<=thickness/2+.04f;
                        if(!exterior)
                        {
                            // Recessed entrances/porches need not lie on the global rectangle.
                            bool before=false,after=false;
                            foreach(var r in plan.walls)
                            {
                                float a=horizontal?r.xMin:r.yMin,b=horizontal?r.xMax:r.yMax;
                                if(Mathf.Min(start,b)-Mathf.Max(end,a)<.05f)continue;
                                float lo=horizontal?r.yMin:r.xMin,hi=horizontal?r.yMax:r.xMax;
                                if(hi<line-thickness*.6f)before=true;
                                if(lo>line+thickness*.6f)after=true;
                            }
                            exterior=!before || !after;
                        }
                        if(!duplicate && !blocked)result.Add(new Gap{Opening=opening,Thickness=thickness,Horizontal=horizontal,Exterior=exterior});
                    }
                    end=Mathf.Max(end,spans[i].y);
                }
            }
            return result;
        }
    }
}
