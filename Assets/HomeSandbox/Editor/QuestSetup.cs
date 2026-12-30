using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

namespace HomeSandbox.Editor
{
    public static class QuestSetup
    {
        [MenuItem("Home Sandbox/Configure Quest OpenXR")]
        public static void Configure()
        {
            const string path="Assets/XR/HomeXRSettings.asset";
            var settings=AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(path);
            if(!settings) { settings=ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>(); AssetDatabase.CreateAsset(settings,path); }
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey,settings,true);
            foreach(var group in new[]{BuildTargetGroup.Android,BuildTargetGroup.Standalone})
            {
                if(!settings.HasManagerSettingsForBuildTarget(group)) settings.CreateDefaultManagerSettingsForBuildTarget(group);
                if(!XRPackageMetadataStore.AssignLoader(settings.ManagerSettingsForBuildTarget(group),"UnityEngine.XR.OpenXR.OpenXRLoader",group)) throw new System.InvalidOperationException("OpenXR assignment failed");
                // Editor Play Mode uses Standalone settings. Keep it on desktop
                // unless VR preview is explicitly enabled in XR Plug-in Management.
                settings.SettingsForBuildTarget(group).InitManagerOnStart=group==BuildTargetGroup.Android;
                var xr=OpenXRSettings.GetSettingsForBuildTargetGroup(group);
                foreach(var feature in xr.GetFeatures<OpenXRFeature>())
                {
                    if(feature.GetType().Name=="OculusTouchControllerProfile" || (group==BuildTargetGroup.Android && feature.GetType().Name=="MetaQuestFeature")) { feature.enabled=true; EditorUtility.SetDirty(feature); }
                }
                EditorUtility.SetDirty(xr); EditorUtility.SetDirty(settings.SettingsForBuildTarget(group)); EditorUtility.SetDirty(settings.ManagerSettingsForBuildTarget(group));
            }
            EditorUtility.SetDirty(settings);
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel32;
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.homesandbox.condoplanner");
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{UnityEngine.Rendering.GraphicsDeviceType.Vulkan});
            AssetDatabase.SaveAssets();
        }
    }
}
