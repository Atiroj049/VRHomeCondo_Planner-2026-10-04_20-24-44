using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;
using Debug=UnityEngine.Debug;

namespace HomeSandbox.Editor
{
    public static class OpeningDetectionValidation
    {
        [MenuItem("Home Sandbox/Validate Automatic Openings")]
        public static void Validate()
        {
            CheckSynthetic(false,false,false);
            CheckSynthetic(true,false,false);
            CheckSynthetic(true,true,false);
            CheckSynthetic(true,true,true);
            CheckBlank(false);CheckBlank(true);
            var old=new PlanDoorData{opening=new Rect(0,0,.8f,.08f)};
            Require(!JsonUtility.FromJson<PlanDoorData>(JsonUtility.ToJson(old)).confirmed,"Old unconfirmed doors changed on serialization");
            Debug.Log("AUTO_OPENINGS_VALIDATION_PASSED: normal, rotated, mirrored, glazed entry, blank gap, solid gray band, legacy confirmation");
        }

        static FloorPlanImport.Plan Fixture(bool compound)
        {
            var p=new FloorPlanImport.Plan{width=8,depth=6,key="plan-00000001"};
            float end=compound?.8f:-.1f;
            p.walls.Add(new Rect(-4,-3.07f,3,.14f));p.walls.Add(new Rect(end,-3.07f,4-end,.14f));
            p.walls.Add(new Rect(-4,2.93f,3.7f,.14f));p.walls.Add(new Rect(.3f,2.93f,3.7f,.14f));
            p.walls.Add(new Rect(-4.07f,-3,.14f,6));p.walls.Add(new Rect(3.93f,-3,.14f,6));
            return p;
        }
        static float Symbol(float x,float y,bool compound,bool symbols=true,bool solid=false)
        {
            if(Mathf.Abs(x)<.30f && Mathf.Abs(y-3)<.055f)
            {
                if(solid)return .6f;
                if(symbols && Mathf.Abs(Mathf.Abs(y-3)-.035f)<.005f)return .6f;
            }
            if(!symbols)return 1;
            var v=new Vector2(x+1,y+3);
            if(compound && x>=-1 && x<=.8f && Mathf.Abs(Mathf.Abs(y+3)-.035f)<.005f)return .6f;
            if(Mathf.Abs(x+1)<.006f && y>-3 && y<-2.1f)return .6f;
            if(v.x>=0 && v.y>=0 && Mathf.Abs(v.magnitude-.9f)<.006f)return .6f;
            return 1;
        }
        static Vector2 TransformPoint(Vector2 p,bool rotate,bool mirror)
        {if(mirror)p.x=-p.x;return rotate?new Vector2(-p.y,p.x):p;}
        static void TransformPlan(FloorPlanImport.Plan p,bool rotate,bool mirror)
        {
            for(int i=0;i<p.walls.Count;i++)
            {
                var r=p.walls[i];var a=TransformPoint(new Vector2(r.xMin,r.yMin),rotate,mirror);var b=TransformPoint(new Vector2(r.xMax,r.yMax),rotate,mirror);
                p.walls[i]=Rect.MinMaxRect(Mathf.Min(a.x,b.x),Mathf.Min(a.y,b.y),Mathf.Max(a.x,b.x),Mathf.Max(a.y,b.y));
            }
            if(rotate){float w=p.width;p.width=p.depth;p.depth=w;}
        }
        static void Detect(FloorPlanImport.Plan p,Func<float,float,float> grey)
        {p.windows=FloorPlanWindows.Suggest(p,grey);p.doors=FloorPlanDoors.Suggest(p,grey);FloorPlanWindows.TrimAcceptedDoors(p);}
        static void CheckSynthetic(bool compound,bool rotate,bool mirror)
        {
            var p=Fixture(compound);TransformPlan(p,rotate,mirror);
            Detect(p,(x,y)=>{var q=rotate?new Vector2(y,-x):new Vector2(x,y);if(mirror)q.x=-q.x;return Symbol(q.x,q.y,compound);});
            Require(p.windows.Count==(compound?2:1),"Wrong synthetic window count: "+p.windows.Count+" compound="+compound+" rotated="+rotate+" mirrored="+mirror);
            Require(p.doors.Count==1 && p.doors[0].confirmed,"Synthetic door was not automatically ready");
            Require(Mathf.Abs(p.doors[0].Length-.9f)<.15f,"Door width swallowed its adjacent window");
            Require(p.doors[0].opening.Contains(TransformPoint(new Vector2(-.55f,-3),rotate,mirror)),"Door moved from the source gap");
            foreach(var w in p.windows)Require(!w.Overlaps(p.doors[0].opening),"Door and window overlap");
            Debug.Log("PASS auto openings compound="+compound+" rotated="+rotate+" mirrored="+mirror);
        }
        static void CheckBlank(bool solid)
        {
            var p=Fixture(false);Detect(p,(x,y)=>Symbol(x,y,false,false,solid));
            Require(p.windows.Count==0 && p.doors.Count==0,"Blank/solid gap created a false opening");
        }
        public static void ValidateSchematicPlan(string path)
        {
            var image=new Texture2D(2,2);var watch=Stopwatch.StartNew();
            try
            {
                image.LoadImage(File.ReadAllBytes(path));var p=FloorPlanDetector.Detect(image,5.8f,.35f,.35f);
                Require(p.windows.Count==6 && p.doors.Count==2,"Schematic expected six windows and two doors, got "+p.windows.Count+" / "+p.doors.Count);
                foreach(var d in p.doors)Require(d.confirmed,"Schematic door still needs Accept");
                foreach(var point in new[]{new Vector2(312,175),new Vector2(630,175),new Vector2(166,338),new Vector2(166,551),new Vector2(626,684),new Vector2(355,625)})
                {
                    var q=SourcePoint(p,image,point);Require(p.windows.Exists(w=>w.Contains(q)),"Missing window at source "+point);
                }
                foreach(var point in new[]{new Vector2(270,625),new Vector2(673,355)})
                {
                    var q=SourcePoint(p,image,point);Require(p.doors.Exists(d=>d.opening.Contains(q)),"Missing door at source "+point);
                    Require(!p.windows.Exists(w=>w.Contains(q)),"Door mistaken for glazing at "+point);
                }
                foreach(var w in p.windows)foreach(var d in p.doors)Require(!w.Overlaps(d.opening),"Overlapping schematic openings");
                Require(FloorPlanImport.ValidPlan(p),"Auto plan rejected by importer validation");
                Debug.Log("SCHEMATIC_AUTO_OPENINGS_PASSED: "+p.walls.Count+" walls / 6 windows / 2 auto-ready doors; "+watch.ElapsedMilliseconds+" ms");
            }
            finally{UnityEngine.Object.DestroyImmediate(image);}
        }
        static Vector2 SourcePoint(FloorPlanImport.Plan p,Texture2D image,Vector2 source)
        {return new Vector2(((source.x/image.width-p.sourceCrop.x)/p.sourceCrop.width-.5f)*p.width,(((1-source.y/image.height)-p.sourceCrop.y)/p.sourceCrop.height-.5f)*p.depth);}
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    }
}
