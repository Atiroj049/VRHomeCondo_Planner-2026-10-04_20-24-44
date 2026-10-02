using System.Collections.Generic;
using UnityEngine;

namespace HomeSandbox
{
    // Render only on demand. Preview objects are inactive outside the render call.
    public sealed class FurniturePreview
    {
        readonly Dictionary<string,RenderTexture> images=new Dictionary<string,RenderTexture>();
        GameObject stage;
        Camera camera;
        public Texture Get(ApartmentLibrary.Entry entry)
        {
            if(images.TryGetValue(entry.Key,out var image)) return image;
            if(!entry.Prefab) return null;
            if(!stage)
            {
                stage=new GameObject("Furniture preview stage");stage.SetActive(false);
                stage.transform.position=new Vector3(0,-1000,0);
                var view=new GameObject("Preview camera");view.transform.SetParent(stage.transform,false);
                camera=view.AddComponent<Camera>();camera.enabled=false;camera.cullingMask=1<<31;
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.13f,.19f,.20f);
                camera.stereoTargetEye=StereoTargetEyeMask.None;camera.fieldOfView=32;camera.aspect=1.35f;
                var lightObject=new GameObject("Preview light");lightObject.transform.SetParent(stage.transform,false);
                var light=lightObject.AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.4f;light.cullingMask=1<<31;
                lightObject.transform.localRotation=Quaternion.Euler(45,-30,0);
            }
            var model=Object.Instantiate(entry.Prefab,stage.transform,false);
            foreach(var t in model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer=31;
            foreach(var c in model.GetComponentsInChildren<Collider>(true)) c.enabled=false;
            foreach(var script in model.GetComponentsInChildren<MonoBehaviour>(true)) script.enabled=false;
            RenderTexture target=null;
            try
            {
                stage.SetActive(true);
                var renderers=model.GetComponentsInChildren<Renderer>();
                if(renderers.Length==0) return null;
                Bounds bounds=renderers[0].bounds;foreach(var r in renderers) bounds.Encapsulate(r.bounds);
                float radius=Mathf.Max(.05f,bounds.extents.magnitude);
                float distance=radius/Mathf.Sin(camera.fieldOfView*Mathf.Deg2Rad*.5f)*1.12f;
                camera.transform.position=bounds.center+new Vector3(1,.7f,-1).normalized*distance;
                camera.transform.LookAt(bounds.center);camera.nearClipPlane=.01f;camera.farClipPlane=distance+radius*3;
                target=new RenderTexture(324,240,16){name="Preview / "+entry.Name};target.Create();
                camera.targetTexture=target;camera.Render();images.Add(entry.Key,target);return target;
            }
            catch { if(target) { target.Release();Object.Destroy(target); } throw; }
            finally { camera.targetTexture=null;stage.SetActive(false);model.SetActive(false);Object.Destroy(model); }
        }
        public void Clear()
        {
            foreach(var image in images.Values) { image.Release();Object.Destroy(image); }images.Clear();
        }
        public void Dispose() { Clear();if(stage) Object.Destroy(stage); }
    }
}
