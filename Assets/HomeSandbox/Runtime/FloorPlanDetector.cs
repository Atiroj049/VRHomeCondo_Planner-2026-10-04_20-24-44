using System;
using System.Collections.Generic;
using UnityEngine;
namespace HomeSandbox
{
    public static class FloorPlanDetector
    {
        // Connected architectural strokes define the crop; separate logo letters do not.
        public static Rect FindCrop(Texture2D image)
        {
            int w=512,h=Mathf.RoundToInt(w*(float)image.height/image.width);
            if(h<1 || h>2048) return new Rect(0,0,1,1);
            bool[] mask=new bool[w*h];
            for(int y=0;y<h;y++) for(int x=0;x<w;x++) { Color c=image.GetPixelBilinear((x+.5f)/w,(y+.5f)/h); mask[y*w+x]=c.a>.5f && c.grayscale<.4f; }
            int minX=w,minY=h,maxX=0,maxY=0; var queue=new int[w*h];
            for(int i=0;i<mask.Length;i++)
            {
                if(!mask[i]) continue; int head=0,tail=1; queue[0]=i; mask[i]=false;
                int l=i%w,r=l,b=i/w,t=b;
                while(head<tail)
                {
                    int p=queue[head++],x=p%w,y=p/w; l=Mathf.Min(l,x);r=Mathf.Max(r,x);b=Mathf.Min(b,y);t=Mathf.Max(t,y);
                    for(int dy=-1;dy<=1;dy++) for(int dx=-1;dx<=1;dx++)
                    { int nx=x+dx,ny=y+dy; if(nx<0||nx>=w||ny<0||ny>=h) continue; int n=ny*w+nx; if(mask[n]) { mask[n]=false;queue[tail++]=n; } }
                }
                if(tail<35 || (r-l<w*.12f && t-b<h*.12f)) continue;
                minX=Mathf.Min(minX,l);maxX=Mathf.Max(maxX,r);minY=Mathf.Min(minY,b);maxY=Mathf.Max(maxY,t);
            }
            if(minX>=maxX || minY>=maxY) return new Rect(0,0,1,1);
            minX=Mathf.Max(0,minX-2);minY=Mathf.Max(0,minY-2);maxX=Mathf.Min(w,maxX+3);maxY=Mathf.Min(h,maxY+3);
            return new Rect(minX/(float)w,minY/(float)h,(maxX-minX)/(float)w,(maxY-minY)/(float)h);
        }
        public static FloorPlanImport.Plan Detect(Texture2D image,float metres,float cutoff,float minimum)
        {
            if(!image || metres<3 || metres>30) throw new ArgumentException("Choose an image and a plan width from 3 to 30 m.");
            Rect crop=FindCrop(image);
            int w=Mathf.Min(1024,Mathf.RoundToInt(image.width*crop.width));
            int h=Mathf.Max(1,Mathf.RoundToInt(w*image.height*crop.height/(image.width*crop.width)));
            float depth=metres*h/w;
            if(depth<3 || depth>30 || h>2048) throw new ArgumentException("Cropped plan depth must be 3-30 m.");
            bool[] source=new bool[w*h];
            for(int y=0;y<h;y++) for(int x=0;x<w;x++) { var c=image.GetPixelBilinear(crop.x+(x+.5f)/w*crop.width,crop.y+(y+.5f)/h*crop.height); source[y*w+x]=c.a>.5f && c.grayscale<cutoff; }
            var result=new FloorPlanImport.Plan{width=metres,depth=depth,sourceCrop=crop};
            result.walls=ExtractWalls(source,w,h,metres,depth,minimum);
            if(result.walls.Count==0 || result.walls.Count>300) throw new ArgumentException("Detection needs adjustment: "+result.walls.Count+" sections. Change threshold/minimum length.");
            // A long minimum length may suppress short jambs while deliberately
            // simplifying the wall mesh. Retain those supports for symbol matching.
            var supports=result;
            if(minimum>.35f)
            {
                var detail=ExtractWalls(source,w,h,metres,depth,.35f);
                if(detail.Count<=300)supports=new FloorPlanImport.Plan{width=metres,depth=depth,walls=detail};
            }
            Func<float,float,float> grey=(x,y)=>image.GetPixelBilinear(crop.x+(x/metres+.5f)*crop.width,crop.y+(y/depth+.5f)*crop.height).grayscale;
            supports.windows=FloorPlanWindows.Suggest(supports,grey);
            supports.doors=FloorPlanDoors.Suggest(supports,grey);
            FloorPlanWindows.TrimAcceptedDoors(supports);
            result.windows=supports.windows;result.doors=supports.doors;
            if(supports!=result)
            {
                result.windows.RemoveAll(opening=>BlockedOpening(result.walls,opening));
                result.doors.RemoveAll(door=>BlockedOpening(result.walls,door.opening));
            }
            UpdateKey(result); return result;
        }
        static bool BlockedOpening(List<Rect> walls,Rect opening)
        {
            opening.xMin+=.002f;opening.xMax-=.002f;
            opening.yMin+=.002f;opening.yMax-=.002f;
            return walls.Exists(wall=>wall.Overlaps(opening));
        }
        static List<Rect> ExtractWalls(bool[] source,int w,int h,float metres,float depth,float minimum)
        {
            var walls=new List<Rect>();
            int length=Mathf.Max(8,Mathf.CeilToInt(minimum*w/metres));
            int stroke=Mathf.Max(3,Mathf.RoundToInt(w*.003f));
            for(int axis=0;axis<2;axis++)
            {
                // Each orientation sees the original pixels, preserving T-junctions.
                var mask=(bool[])source.Clone(); int rows=axis==0?h:w,cols=axis==0?w:h;
                for(int row=0;row<rows;row++) for(int col=0;col<cols;col++)
                {
                    if(!mask[Index(axis,row,col,w)]) continue;
                    int end=col; while(end<cols && mask[Index(axis,row,end,w)]) end++;
                    if(end-col<length) { col=end-1;continue; }
                    int thick=1;
                    while(row+thick<rows)
                    {
                        int hits=0;for(int c=col;c<end;c++) if(mask[Index(axis,row+thick,c,w)]) hits++;
                        if(hits<(end-col)*.94f) break; thick++;
                    }
                    if(thick>=stroke)
                    {
                        for(int r=row;r<row+thick;r++) for(int c=col;c<end;c++) mask[Index(axis,r,c,w)]=false;
                        var box=axis==0?new Rect(col*metres/w-metres/2,row*depth/h-depth/2,(end-col)*metres/w,thick*depth/h):new Rect(row*metres/w-metres/2,col*depth/h-depth/2,thick*metres/w,(end-col)*depth/h);
                        walls.Add(box);
                    }
                    col=end-1;
                }
            }
            // Remove duplicate contained blocks, without joining gaps that may be doors.
            for(int i=walls.Count-1;i>=0;i--)
                for(int j=0;j<walls.Count;j++) if(i!=j && Contains(walls[j],walls[i])) { walls.RemoveAt(i);break; }
            return walls;
        }
        static int Index(int axis,int row,int col,int w) => axis==0?row*w+col:col*w+row;
        static bool Contains(Rect a,Rect b) => a.xMin<=b.xMin+.001f && a.yMin<=b.yMin+.001f && a.xMax>=b.xMax-.001f && a.yMax>=b.yMax-.001f;
        public static void UpdateKey(FloorPlanImport.Plan plan)
        { plan.key=null; string json=JsonUtility.ToJson(plan); uint hash=2166136261;foreach(char c in json) hash=unchecked((hash^c)*16777619);plan.key="plan-"+hash.ToString("x8"); }
    }
}
