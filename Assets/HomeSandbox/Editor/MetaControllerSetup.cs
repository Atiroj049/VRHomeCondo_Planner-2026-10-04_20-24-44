using System;
using System.IO;
using UnityEngine;
using UnityEditor;

namespace HomeSandbox.Editor
{
    public static class MetaControllerSetup
    {
        // Only reuse Meta's artwork; keep the existing OpenXR rig and input owner.
        [MenuItem("Home Sandbox/Prepare Meta Quest Controller Models")]
        public static void Build()
        {
            const string package="Packages/com.meta.xr.sdk.core/";
            const string folder="Assets/HomeSandbox/Resources/MetaControllers";
            Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(package+"Textures/OculusTouchForQuest2/OculusTouchForQuest2_AlbedoRoughness.tga");
            if(!texture)throw new InvalidOperationException("Meta XR Core SDK has not finished importing.");
            string materialPath=folder+"/Quest2Controller.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if(!material){material=new Material(Shader.Find("Unlit/Texture"));AssetDatabase.CreateAsset(material,materialPath);}
            material.mainTexture=texture;EditorUtility.SetDirty(material);
            foreach(string side in new[]{"Left","Right"})
            {
                var model=AssetDatabase.LoadAssetAtPath<GameObject>(package+"Meshes/OculusTouchForQuest2/OculusTouchForQuest2_"+side+".fbx");
                if(!model)throw new InvalidOperationException("Missing official Meta controller "+side);
                var root=new GameObject("Meta Quest 2 / "+side+" controller");
                try
                {
                    var visual=UnityEngine.Object.Instantiate(model,root.transform,false);
                    visual.name="Official Meta Quest 2 model";
                    foreach(var animator in visual.GetComponentsInChildren<Animator>(true))UnityEngine.Object.DestroyImmediate(animator);
                    foreach(var collider in visual.GetComponentsInChildren<Collider>(true))UnityEngine.Object.DestroyImmediate(collider);
                    foreach(var renderer in visual.GetComponentsInChildren<Renderer>(true))
                    {
                        var materials=renderer.sharedMaterials;for(int i=0;i<materials.Length;i++)materials[i]=material;renderer.sharedMaterials=materials;
                    }
                    PrefabUtility.SaveAsPrefabAsset(root,folder+"/QuestController"+side+".prefab");
                }
                finally{UnityEngine.Object.DestroyImmediate(root);}
            }
            AssetDatabase.SaveAssets();
            Debug.Log("Prepared official Meta Quest 2 controller models for the existing OpenXR rig.");
        }
    }
}
