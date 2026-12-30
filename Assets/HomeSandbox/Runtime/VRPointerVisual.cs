using UnityEngine;
using UnityEngine.Rendering;

namespace HomeSandbox
{
    public sealed class VRPointerVisual : MonoBehaviour
    {
        LineRenderer line;
        GameObject marker;
        Renderer markerRenderer;
        Material material;
        MaterialPropertyBlock tint;
        bool hasTarget;

        public static void Configure(LineRenderer line)
        {
            if(!line||line.GetComponent<VRPointerVisual>())return;
            var visual=line.gameObject.AddComponent<VRPointerVisual>();
            visual.line=line;
            visual.tint=new MaterialPropertyBlock();
            visual.material=new Material(Resources.Load<Shader>("VRPointer")){name="VR pointer and target"};
            line.sharedMaterial=visual.material;
            line.useWorldSpace=true;
            line.shadowCastingMode=ShadowCastingMode.Off;
            line.receiveShadows=false;
            line.sortingOrder=10000;
            visual.marker=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.marker.name="Pointer hit target";
            visual.marker.transform.SetParent(line.transform,false);
            visual.marker.transform.localScale=Vector3.one*.025f;
            visual.marker.GetComponent<Collider>().enabled=false;
            visual.markerRenderer=visual.marker.GetComponent<Renderer>();
            visual.markerRenderer.sharedMaterial=visual.material;
            visual.markerRenderer.shadowCastingMode=ShadowCastingMode.Off;
            visual.markerRenderer.receiveShadows=false;
            visual.markerRenderer.sortingOrder=10001;
            visual.marker.SetActive(false);
        }
        public void SetTarget(Vector3 position,Color color,bool visible)
        {
            hasTarget=visible;
            marker.transform.position=position;
            tint.SetColor("_Color",color);markerRenderer.SetPropertyBlock(tint);
            marker.SetActive(visible&&line.enabled);
        }
        void LateUpdate(){if(marker)marker.SetActive(hasTarget&&line.enabled);}
        void OnDisable(){if(marker)marker.SetActive(false);}
        void OnDestroy(){if(material)Destroy(material);}
    }
}
