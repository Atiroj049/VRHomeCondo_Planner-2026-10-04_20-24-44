using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HomeSandbox.Editor
{
    public static class ImportedDoorValidation
    {
        [MenuItem("Home Sandbox/Validate Imported Door Ownership")]
        public static void Validate()
        {
            Check(false, false);
            Check(true, true);
            Check(true, false);
            Debug.Log("IMPORTED_DOOR_VALIDATION_PASSED: unconfirmed, accepted front, internal door");
        }

        static void Check(bool hasDoor, bool frontDoor)
        {
            var root = new GameObject("Imported door validation fixture");
            try
            {
                var map = root.AddComponent<SandboxMap>();
                map.Id = "plan-regression";
                map.HalfSize = new Vector2(5, 3.57421875f);
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.transform.SetParent(root.transform, false);
                wall.transform.localPosition = new Vector3(.0244140625f, 1.4f, -3.4228515625f);
                wall.transform.localScale = new Vector3(4.619140625f, 2.8f, .107421875f);
                wall.AddComponent<RoomObstacle>();
                if (hasDoor)
                {
                    var door = new GameObject("Accepted imported door");
                    door.transform.SetParent(root.transform, false);
                    door.transform.localPosition = new Vector3(2.333984375f, 0, frontDoor ? -3.4530859f : 0);
                    door.AddComponent<PlanDoor>();
                }
                var exteriorRoot = new GameObject("Exterior fixture");
                exteriorRoot.transform.SetParent(root.transform, false);
                var exterior = exteriorRoot.AddComponent<CondoExterior>();
                if (CondoExterior.UsesPresetCorridor(map) ||
                    root.GetComponentsInChildren<PlanDoor>(true).Length != (hasDoor ? 1 : 0) ||
                    !wall.GetComponent<Renderer>().enabled || !wall.GetComponent<Collider>().enabled ||
                    exteriorRoot.transform.childCount != 0)
                    throw new InvalidOperationException("Imported door ownership failed: hasDoor=" + hasDoor + ", front=" + frontDoor);
                Debug.Log("PASS imported door ownership: hasDoor=" + hasDoor + ", front=" + frontDoor);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }

        public static void BuildQuestFix()
        { BuildQuest("door-fix",false); }

        public static void BuildQuestPointerFix()
        { BuildQuest("pointer-fix",true); }

        public static void BuildQuestLatest()
        { BuildQuest("latest",true); }

        static void BuildQuest(string name,bool pointerValidation)
        {
            string output = Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/HCO_V1-"+name+".apk"));
            string status = Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/"+name+"-status.txt"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.WriteAllText(status,"BUILDING");
            try
            {
                Validate();
                if(pointerValidation)PointerValidation.Validate();
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    locationPathName = output,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                });
                File.WriteAllText(status, report.summary.result + "\nErrors=" + report.summary.totalErrors +
                    "\nWarnings=" + report.summary.totalWarnings + "\nOutput=" + output);
                if (report.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException("Quest door fix build failed: " + report.summary.result);
            }
            catch (Exception e)
            {
                File.WriteAllText(status, "FAILED\n" + e);
                throw;
            }
        }
    }
}
