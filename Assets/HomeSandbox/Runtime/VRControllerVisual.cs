using UnityEngine;

namespace HomeSandbox
{
    // Official Meta artwork follows the tracked grip pose. Input uses a separate aim pose.
    public sealed class VRControllerVisual : MonoBehaviour
    {
        public static VRControllerVisual Create(Transform rig,bool left)
        {
            var root=new GameObject(left?"Left hand / controller":"Right hand / controller");root.transform.SetParent(rig,false);
            var visual=root.AddComponent<VRControllerVisual>();
            var model=Resources.Load<GameObject>("MetaControllers/QuestController"+(left?"Left":"Right"));
            if(model)Instantiate(model,root.transform,false);
            else Debug.LogWarning("Meta Quest controller models are not prepared. Run Home Sandbox > Prepare Meta Quest Controller Models.");
            root.SetActive(false);return visual;
        }
        public void Track(bool tracked,Vector3 position,Quaternion rotation)
        {gameObject.SetActive(tracked);if(tracked)transform.SetLocalPositionAndRotation(position,rotation);}
    }
}
