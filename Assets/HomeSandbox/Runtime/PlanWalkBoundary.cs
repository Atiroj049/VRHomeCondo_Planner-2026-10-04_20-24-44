using System.Collections.Generic;
using UnityEngine;
namespace HomeSandbox
{
    public static class PlanWalkBoundary
    {
        // Coarse outer safety boundary. Wall colliders still enforce recesses and rooms.
        public static List<Vector2> Build(List<Rect> walls)
        {
            var points=new List<Vector2>();
            foreach(var r in walls) { points.Add(new Vector2(r.xMin,r.yMin));points.Add(new Vector2(r.xMax,r.yMin));points.Add(new Vector2(r.xMax,r.yMax));points.Add(new Vector2(r.xMin,r.yMax)); }
            points.Sort((a,b)=>a.x==b.x?a.y.CompareTo(b.y):a.x.CompareTo(b.x));
            var hull=new List<Vector2>();
            foreach(var p in points) { while(hull.Count>=2 && Cross(hull[hull.Count-2],hull[hull.Count-1],p)<=0) hull.RemoveAt(hull.Count-1);hull.Add(p); }
            int lower=hull.Count;
            for(int i=points.Count-2;i>=0;i--) { var p=points[i];while(hull.Count>lower && Cross(hull[hull.Count-2],hull[hull.Count-1],p)<=0) hull.RemoveAt(hull.Count-1);hull.Add(p); }
            if(hull.Count>1) hull.RemoveAt(hull.Count-1);return hull;
        }
        static float Cross(Vector2 a,Vector2 b,Vector2 p) => (b.x-a.x)*(p.y-a.y)-(b.y-a.y)*(p.x-a.x);
        public static bool Contains(List<Vector2> hull,Vector2 point,float radius)
        {
            if(hull==null || hull.Count<3) return false;
            for(int i=0;i<hull.Count;i++) { var a=hull[i];var b=hull[(i+1)%hull.Count];if(Cross(a,b,point)<radius*(b-a).magnitude) return false; }
            return true;
        }
        public static bool TrySpawn(FloorPlanImport.Plan plan,List<Vector2> hull,out Vector3 spawn)
        {
            spawn=Vector3.zero;float best=float.NegativeInfinity;
            for(float z=-plan.depth/2+.35f;z<plan.depth/2-.35f;z+=.2f)
            for(float x=-plan.width/2+.35f;x<plan.width/2-.35f;x+=.2f)
            {
                var p=new Vector2(x,z);if(!Contains(hull,p,.35f)) continue;
                float clearance=float.PositiveInfinity;
                foreach(var r in plan.walls) clearance=Mathf.Min(clearance,Distance(r,p));
                if(plan.windows!=null) foreach(var r in plan.windows) clearance=Mathf.Min(clearance,Distance(r,p));
                if(plan.doors!=null) foreach(var door in plan.doors) if(door.confirmed) clearance=Mathf.Min(clearance,Distance(door.opening,p));
                if(clearance<.4f) continue;
                // Prefer a roomy interior location rather than the first empty page margin.
                float score=Mathf.Min(clearance,1.2f)-p.magnitude*.025f;
                if(score>best) { best=score;spawn=new Vector3(x,0,z); }
            }
            return !float.IsNegativeInfinity(best);
        }
        static float Distance(Rect r,Vector2 p)
        { float dx=Mathf.Max(r.xMin-p.x,0,p.x-r.xMax),dy=Mathf.Max(r.yMin-p.y,0,p.y-r.yMax);return Mathf.Sqrt(dx*dx+dy*dy); }
    }
}
