using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace HomeSandbox.Editor
{
    public static class PointerValidation
    {
        [MenuItem("Home Sandbox/Validate VR Pointer Targets")]
        public static void Validate()
        {
            var fixture=new GameObject("Pointer regression fixture");
            GameObject screenRoot=null;
            Material pointerMaterial=null,screenMaterial=null;
            try
            {
                fixture.transform.position=new Vector3(1000,100,1000);
                var room=fixture.AddComponent<RoomSandbox>();
                var input=fixture.AddComponent<SandboxInput>();input.Room=room;
                var pointerObject=new GameObject("Pointer");pointerObject.transform.SetParent(fixture.transform,false);
                var line=pointerObject.AddComponent<LineRenderer>();line.positionCount=2;line.enabled=true;
                VRPointerVisual.Configure(line);
                pointerMaterial=line.sharedMaterial;
                var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.transform.position=fixture.transform.position+Vector3.forward*2;
                var ray=new Ray(fixture.transform.position,Vector3.forward);
                try
                {
                    Physics.SyncTransforms();
                    typeof(SandboxInput).GetMethod("DrawBlockedPointer",BindingFlags.Instance|BindingFlags.NonPublic)
                        .Invoke(input,new object[]{line,ray,6f});
                    Require(Mathf.Abs(Vector3.Distance(ray.origin,line.GetPosition(1))-1.5f)<.01f,"Blocked beam must stop at first surface");
                    Require(pointerObject.transform.Find("Pointer hit target").gameObject.activeSelf,"Hit marker visible");
                    var own=GameObject.CreatePrimitive(PrimitiveType.Cube);own.transform.SetParent(fixture.transform,false);own.transform.localPosition=Vector3.forward*.75f;own.transform.localScale=Vector3.one*.2f;
                    Physics.SyncTransforms();
                    object[] args={ray,6f,default(RaycastHit)};
                    bool hit=(bool)typeof(SandboxInput).GetMethod("TryPointerHit",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(input,args);
                    Require(hit&&((RaycastHit)args[2]).collider==wall.GetComponent<Collider>(),"Rig geometry ignored");
                    UnityEngine.Object.DestroyImmediate(own);
                }
                finally {UnityEngine.Object.DestroyImmediate(wall);}
                Physics.SyncTransforms();
                typeof(SandboxInput).GetMethod("DrawBlockedPointer",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(input,new object[]{line,ray,4f});
                Require(!pointerObject.transform.Find("Pointer hit target").gameObject.activeSelf,"No target marker in empty space");

                var flow=fixture.AddComponent<StartScreen>();room.StartScreen=flow;
                var surface=fixture.AddComponent<VRDesktopSurface>();surface.Player=input;
                if(typeof(VRDesktopSurface).GetField("surface",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(surface)==null)
                    typeof(VRDesktopSurface).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(surface,null);
                screenRoot=GameObject.Find("PC menus / VR screen");screenRoot.transform.position=ray.origin+Vector3.forward*1.2f;
                var batch=surface.BeginBatch(flow);
                surface.Draw(batch,new Rect(0,0,1280,720),Color.white,null,new Rect(0,0,1,1),0,-10);
                screenMaterial=batch.Nodes[0].Material;
                surface.EndBatch(batch);
                bool ui=surface.Point(ray,false,false,false,0,out var end);
                float renderedDepth=batch.Nodes[0].Root.transform.position.z-ray.origin.z;
                Require(ui&&Mathf.Abs(end.z-ray.origin.z-renderedDepth)<.001f,"Beam ends on rendered UI background, not behind screen");
                Require(!surface.Pressed,"Hover does not click");
                Require(surface.Point(ray,true,true,false,0,out end)&&surface.Pressed,"Menu input still works");
                Require(surface.Point(new Ray(ray.origin,Vector3.back),false,false,false,0,out end)==false,"Ray pointing away misses UI");
                Debug.Log("VR_POINTER_VALIDATION_PASSED: nearest blocker, rig exclusion, hit marker, empty ray, UI background depth, click, UI miss");
            }
            finally
            {
                if(pointerMaterial)UnityEngine.Object.DestroyImmediate(pointerMaterial);
                if(screenMaterial)UnityEngine.Object.DestroyImmediate(screenMaterial);
                if(screenRoot)UnityEngine.Object.DestroyImmediate(screenRoot);
                UnityEngine.Object.DestroyImmediate(fixture);
            }
        }
        static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    }
}
