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
        // The generated jambs and clearances take 0.11 m of the frame span.
        public const float MaxSingleFrameWidth=1.01f;
        public float PassageWidth => Mathf.Min(Length,Mathf.Min(MaxSingleFrameWidth,passageWidth>0?passageWidth:MaxSingleFrameWidth));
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
            // The visible frame can be shorter than the coarse wall gap (short jambs
            // may be removed by the wall-length filter). Test the measured frame.
            if(plan.windows!=null)foreach(var frame in plan.windows)
            {
                var door=DoorAcrossFrame(frame,grey);
                if(door!=null && result.Count<60 && !result.Exists(other=>other.opening.Overlaps(frame)))result.Add(door);
            }
            foreach(var gap in FloorPlanOpeningGaps.Find(plan,true))
            {
                var opening=gap.Opening;float length=gap.Horizontal?opening.width:opening.height;
                if(length>=.45f && length<=1.8f)
                {
                        bool overlaps=false;
                        if(plan.windows!=null) foreach(var r in plan.windows) if(r.Overlaps(opening)) overlaps=true;
                        foreach(var d in result) if((d.opening.center-opening.center).sqrMagnitude<.09f) overlaps=true;
                        if(!overlaps)
                        {
                            PlanDoorData best=null;int bestScore=0,runnerUp=0,bestArc=0,bestLeaf=0;
                            for(int hinge=0;hinge<2;hinge++) for(int side=0;side<2;side++)
                            {
                                var door=new PlanDoorData{opening=opening,hingeAtEnd=hinge==1,positiveSide=side==1};
                                int arc=ArcScore(door,grey),leaf=LeafScore(door,grey);
                                int score=arc>=7 && leaf>=14?arc+leaf:0;
                                if(score>bestScore) { runnerUp=bestScore;bestScore=score;best=door;bestArc=arc;bestLeaf=leaf; }
                                else runnerUp=Mathf.Max(runnerUp,score);
                            }
                            if(best!=null && result.Count<60)
                            {
                                best.confirmed=bestArc>=14 && bestLeaf>=20 && bestScore-runnerUp>=8;
                                best.passageWidth=Mathf.Min(best.Length,PlanDoorData.MaxSingleFrameWidth);
                                result.Add(best);
                            }
                        }
                }
            }
            // Some plans draw a glazed sidelight directly beside an entrance. Their
            // threshold strokes span both, so look for a smaller swing at either jamb.
            foreach(var gap in FloorPlanOpeningGaps.Find(plan))
            {
                float total=gap.Horizontal?gap.Opening.width:gap.Opening.height;
                if(!gap.Exterior || total<.45f || plan.windows==null)continue;
                bool alreadyFound=false;foreach(var existing in result)if(existing.confirmed && existing.opening.Overlaps(gap.Opening))alreadyFound=true;
                if(alreadyFound)continue;
                bool framed=false;foreach(var window in plan.windows)if(window.Overlaps(gap.Opening))framed=true;
                if(!framed)continue;
                PlanDoorData best=null;int bestScore=0;
                // A threshold can span an entire doorway, just like two glazing rails.
                // Test the actual jamb-to-jamb swing before fitting a shorter sidelight.
                if(total<1.2f)continue;
                for(int end=0;end<2;end++)for(int side=0;side<2;side++)
                    for(float width=.5f;width<=Mathf.Min(4f,total-.25f);width+=Mathf.Max(.025f,total/120f))
                    {
                        var opening=gap.Opening;
                        if(gap.Horizontal){opening.width=width;if(end==1)opening.x=gap.Opening.xMax-width;}
                        else {opening.height=width;if(end==1)opening.y=gap.Opening.yMax-width;}
                        var door=new PlanDoorData{opening=opening,hingeAtEnd=end==1,positiveSide=side==1};
                        int arc=ArcScore(door,grey,true),leaf=LeafScore(door,grey);
                        var latch=door.Arc(0);
                        var across=gap.Horizontal?Vector2.up:Vector2.right;
                        float jamb=0;
                        for(int j=-2;j<=2;j++){var q=latch+across*(j*.15f*gap.Thickness);jamb+=1-grey(q.x,q.y);}
                        int score=arc>=24 && leaf>=24?arc+leaf+Mathf.RoundToInt(3*jamb):0;
                        if(score>bestScore){bestScore=score;best=door;}
                    }
                if(best!=null && result.Count<60)
                {
                    // A texture can imitate part of a swing. Splitting glass also needs
                    // a visible jamb at the split, or a nearly complete drawn arc.
                    var latch=best.Arc(0);
                    var normal=gap.Horizontal?Vector2.up:Vector2.right;
                    float darkness=0;
                    for(int j=-2;j<=2;j++){var q=latch+normal*j*.15f*gap.Thickness;darkness+=1-grey(q.x,q.y);}
                    // Use the same single-door limit as for an isolated doorway.
                    if(best.Length>1.8f || (darkness<1.5f && ArcScore(best,grey,true)<46))continue;
                    best.confirmed=true;best.passageWidth=Mathf.Min(PlanDoorData.MaxSingleFrameWidth,best.Length);result.Add(best);
                }
            }
            return result;
        }
        static PlanDoorData DoorAcrossFrame(Rect frame,Func<float,float,float> grey)
        {
            float width=Mathf.Max(frame.width,frame.height);
            if(width<.45f || width>1.8f)return null;
            PlanDoorData best=null;
            int bestScore=0,runnerUp=0;
            for(int hinge=0;hinge<2;hinge++)for(int side=0;side<2;side++)
            {
                var d=new PlanDoorData{opening=frame,hingeAtEnd=hinge==1,positiveSide=side==1};
                int leaf=LeafScore(d,grey);
                if(leaf<29)continue;
                int arc=Mathf.Max(ArcScore(d,grey,true),ArcScore(d,grey));
                if(arc<24)continue;
                int score=arc+leaf;
                if(score>bestScore){runnerUp=bestScore;bestScore=score;best=d;}
                else runnerUp=Mathf.Max(runnerUp,score);
            }
            if(best==null || bestScore-runnerUp<8)return null;
            best.confirmed=true;
            best.passageWidth=Mathf.Min(width,PlanDoorData.MaxSingleFrameWidth);
            return best;
        }
        static int ArcScore(PlanDoorData door,Func<float,float,float> grey,bool fittingWidth=false)
        {
            int bestHits=0;
            // Drawing arcs can be inset from the opening ends by jambs and rasterization.
            for(int radius=0;radius<(fittingWidth?1:5);radius++)
            {
                int hits=0;float scale=fittingWidth?1f:.90f+radius*.04f;
                for(int i=0;i<48;i++)
                {
                    var radial=(door.Arc(.15f+i*1.25f/47)-door.Hinge).normalized;
                    var p=door.Hinge+radial*door.Length*scale;
                    float centre=1;Vector2 matched=p;
                    for(int j=-2;j<=2;j++){var q=p+radial*j*door.Length*.012f;float c=grey(q.x,q.y);if(c<centre){centre=c;matched=q;}}
                    var a=matched-radial*door.Length*.055f;var b=matched+radial*door.Length*.055f;
                    if(centre<.94f && centre+.035f<(grey(a.x,a.y)+grey(b.x,b.y))*.5f)hits++;
                }
                bestHits=Mathf.Max(bestHits,hits);
            }
            return bestHits;
        }
        public static int LeafScore(PlanDoorData door,Func<float,float,float> grey)
        {
            int hits=0;var direction=(door.Arc(Mathf.PI/2)-door.Hinge).normalized;var side=new Vector2(-direction.y,direction.x);
            for(int i=0;i<32;i++)
            {
                var p=door.Hinge+direction*door.Length*(.15f+i*.7f/31);float centre=1;
                for(int j=-4;j<=4;j++) { var q=p+side*j*door.Length*.014f;centre=Mathf.Min(centre,grey(q.x,q.y)); }
                var a=p-side*door.Length*.08f;var b=p+side*door.Length*.08f;
                if(centre<.94f && centre+.04f<(grey(a.x,a.y)+grey(b.x,b.y))*.5f) hits++;
            }
            return hits;
        }
    }
}
