using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace HomeSandbox.Editor
{
    public static class ApartmentSetup
    {
        [MenuItem("Home Sandbox/Rebuild Apartment Catalog")]
        public static void Setup()
        {
            if(EditorApplication.isPlaying) throw new System.InvalidOperationException("Exit Play Mode before catalog setup");
            const string folder="Assets/HomeSandbox/ApartmentCatalog";
            Directory.CreateDirectory(folder); AssetDatabase.Refresh();
            string path=folder+"/ApartmentLibrary.asset";
            var library=AssetDatabase.LoadAssetAtPath<ApartmentLibrary>(path);
            if(!library) { library=ScriptableObject.CreateInstance<ApartmentLibrary>(); AssetDatabase.CreateAsset(library,path); }
            var entries=new List<ApartmentLibrary.Entry>();
            var guids=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Brick Project Studio/Apartment Kit/_Prefabs/Furniture"});
            System.Array.Sort(guids,System.StringComparer.Ordinal);
            foreach(string guid in guids)
            {
                string source=AssetDatabase.GUIDToAssetPath(guid);
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(source);
                var root=new GameObject(prefab.name); var model=(GameObject)PrefabUtility.InstantiatePrefab(prefab); model.transform.SetParent(root.transform,false);
                model.transform.localPosition=Vector3.zero; model.transform.localRotation=Quaternion.identity;
                foreach(var script in model.GetComponentsInChildren<MonoBehaviour>(true)) if(script) Object.DestroyImmediate(script);
                foreach(var animation in model.GetComponentsInChildren<Animator>(true)) Object.DestroyImmediate(animation);
                foreach(var animation in model.GetComponentsInChildren<Animation>(true)) Object.DestroyImmediate(animation);
                foreach(var rb in model.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
                foreach(var c in model.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
                var renderers=model.GetComponentsInChildren<Renderer>();
                if(renderers.Length==0) { Object.DestroyImmediate(root); continue; }
                var bounds=renderers[0].bounds; foreach(var r in renderers) bounds.Encapsulate(r.bounds);
                if(bounds.size.sqrMagnitude<.001f) { Object.DestroyImmediate(root); continue; }
                float fit=Mathf.Min(1,2.8f/bounds.size.y,8/Mathf.Max(bounds.size.x,bounds.size.z));
                if(fit<1)
                {
                    model.transform.localScale*=fit;
                    bounds=renderers[0].bounds; foreach(var r in renderers) bounds.Encapsulate(r.bounds);
                }
                model.transform.localPosition-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
                var box=root.AddComponent<BoxCollider>(); box.size=bounds.size; box.center=new Vector3(0,bounds.size.y/2,0);
                var item=root.AddComponent<FurnitureItem>(); item.Id=0; item.AssetKey=guid;
                string target=folder+"/"+guid+".prefab";
                var wrapper=PrefabUtility.SaveAsPrefabAsset(root,target); Object.DestroyImmediate(root);
                string relative=source.Substring(source.IndexOf("/Furniture/")+11); string category=relative.Split('/')[0];
                var previous=library.Find(guid);
                entries.Add(new ApartmentLibrary.Entry{Key=guid,Name=prefab.name.Replace('_',' '),Category=category,Prefab=wrapper,HasPrice=previous!=null && previous.HasPrice,PriceTHB=previous!=null?previous.PriceTHB:0});
            }
            entries.Sort((a,b)=>string.Compare(a.Category+"/"+a.Name,b.Category+"/"+b.Name,System.StringComparison.Ordinal));
            library.Entries=entries.ToArray(); EditorUtility.SetDirty(library);
            var room=Object.FindFirstObjectByType<RoomSandbox>(); room.Library=library;
            var menu=room.GetComponent<AssetMenu>(); if(!menu) menu=room.gameObject.AddComponent<AssetMenu>();
            menu.Room=room; menu.Player=Object.FindFirstObjectByType<SandboxInput>(); room.AssetMenu=menu;
            var importer=room.GetComponent<FloorPlanImport>(); if(!importer) importer=room.gameObject.AddComponent<FloorPlanImport>(); importer.Flow=room.StartScreen;
            EditorUtility.SetDirty(room); EditorUtility.SetDirty(menu); EditorUtility.SetDirty(importer);
            var catalog=room.StartScreen.SharedCatalog;
            if(catalog && !catalog.Find("APARTMENT ASSETS")) SandboxSetup.Button(catalog.gameObject,"APARTMENT ASSETS",new Vector3(0,1.4f,-.07f),new Vector2(2.5f,.3f),12,0,room.Dark);
            EditorSceneManager.MarkSceneDirty(room.gameObject.scene); EditorSceneManager.SaveScene(room.gameObject.scene); AssetDatabase.SaveAssets();
            Debug.Log("Apartment catalog ready: "+entries.Count+" normalized prefabs");
        }
    }
}
