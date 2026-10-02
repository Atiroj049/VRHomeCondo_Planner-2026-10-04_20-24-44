using System;
using System.Collections.Generic;
using UnityEngine;
namespace HomeSandbox
{
    [Serializable] public sealed class PlanDoorData
    {
        public Rect opening;
        public bool hingeAtEnd,positiveSide=true;
        public bool confirmed;
        // Clear frame span in metres, independent of map enlargement. Zero uses the default.
        public float passageWidth;
        public bool Horizontal => opening.width>=opening.height;
        public float Length => Horizontal?opening.width:opening.height;
        public float PassageWidth => Mathf.Min(Length,passageWidth>0?passageWidth:1.1f);
        public Rect Passage
        {
            get { var r=opening;if(Horizontal) { if(hingeAtEnd) r.x=r.xMax-PassageWidth;r.width=PassageWidth; }else { if(hingeAtEnd) r.y=r.yMax-PassageWidth;r.height=PassageWidth; }return r; }
        }
        public Vector2 Hinge => Horizontal?new Vector2(hingeAtEnd?opening.xMax:opening.xMin,opening.center.y):new Vector2(opening.center.x,hingeAtEnd?opening.yMax:opening.yMin);
        public Vector2 Arc(float angle)
        {
            float along=(hingeAtEnd?-1:1)*Length*Mathf.Cos(angle),side=(positiveSide?1:-1)*Length*Mathf.Sin(angle);
            return Hinge+(Horizontal?new Vector2(along,side):new Vector2(side,along));
        }
        public Vector2 BuiltArc(float angle) => Hinge+(Arc(angle)-Hinge)*(PassageWidth/Length);
        public float ClosedYaw => (Horizontal?0:-90)+(hingeAtEnd?180:0);
        public float SwingYaw => (Horizontal?-90:90)*(hingeAtEnd?-1:1)*(positiveSide?1:-1);
    }
    public static class FloorPlanDoors
    {
        public static List<PlanDoorData> Suggest(FloorPlanImport.Plan plan,Func<float,float,float> grey)
        {
            var result=new List<PlanDoorData>();
            for(int axis=0;axis<2;axis++) foreach(var wall in plan.walls)
            {
                if(axis==0?wall.width<wall.height*2:wall.height<wall.width*2) continue;
                float line=axis==0?wall.center.y:wall.center.x;
                var spans=new List<Vector2>();
                foreach(var r in plan.walls)
                {
                    float lo=axis==0?r.yMin:r.xMin,hi=axis==0?r.yMax:r.xMax;
                    if(lo<=line && hi>=line) spans.Add(axis==0?new Vector2(r.xMin,r.xMax):new Vector2(r.yMin,r.yMax));
                }
                spans.Sort((a,b)=>a.x.CompareTo(b.x));if(spans.Count<2) continue;
                float end=spans[0].y;
                for(int i=1;i<spans.Count;i++)
                {
                    float start=spans[i].x,gap=start-end;
                    if(gap>=.55f && gap<=1.6f)
                    {
                        var opening=axis==0?new Rect(end,line-.04f,gap,.08f):new Rect(line-.04f,end,.08f,gap);
                        bool overlaps=false;
                        if(plan.windows!=null) foreach(var r in plan.windows) if(r.Overlaps(opening)) overlaps=true;
                        foreach(var d in result) if((d.opening.center-opening.center).sqrMagnitude<.09f) overlaps=true;
                        if(!overlaps)
                        {
                            PlanDoorData best=null;int bestScore=0;
                            for(int hinge=0;hinge<2;hinge++) for(int side=0;side<2;side++)
                            {
                                var door=new PlanDoorData{opening=opening,hingeAtEnd=hinge==1,positiveSide=side==1};
                                int arc=ArcScore(door,grey),leaf=LeafScore(door,grey);
                                int score=arc>=8 && leaf>=22?arc+leaf:0;
                                if(score>bestScore) { bestScore=score;best=door; }
                            }
                            if(best!=null && result.Count<60) result.Add(best);
                        }
                    }
                    end=Mathf.Max(end,spans[i].y);
                }
            }
            return result;
        }
        static int ArcScore(PlanDoorData door,Func<float,float,float> grey)
        {
            int hits=0;
            for(int i=0;i<48;i++)
            {
                Vector2 p=door.Arc(.15f+i*1.25f/47),radial=(p-door.Hinge).normalized;
                float centre=1;
                for(int j=-1;j<=1;j++) { var q=p+radial*j*door.Length*.014f;centre=Mathf.Min(centre,grey(q.x,q.y)); }
                var a=p-radial*door.Length*.055f;var b=p+radial*door.Length*.055f;
                if(centre<.8f && centre+.065f<(grey(a.x,a.y)+grey(b.x,b.y))*.5f) hits++;
            }
            return hits;
        }
        public static int LeafScore(PlanDoorData door,Func<float,float,float> grey)
        {
            int hits=0;var direction=(door.Arc(Mathf.PI/2)-door.Hinge).normalized;var side=new Vector2(-direction.y,direction.x);
            for(int i=0;i<32;i++)
            {
                var p=door.Hinge+direction*door.Length*(.15f+i*.7f/31);float centre=1;
                for(int j=-3;j<=3;j++) { var q=p+side*j*door.Length*.014f;centre=Mathf.Min(centre,grey(q.x,q.y)); }
                var a=p-side*door.Length*.08f;var b=p+side*door.Length*.08f;
                if(centre<.8f && centre+.08f<(grey(a.x,a.y)+grey(b.x,b.y))*.5f) hits++;
            }
            return hits;
        }
    }
}
