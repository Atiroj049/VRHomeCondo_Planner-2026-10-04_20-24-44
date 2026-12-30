using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace HomeSandbox
{
    [RequireComponent(typeof(RoomSandbox))]
    public sealed class LayoutStore : MonoBehaviour
    {
        [Serializable] public sealed class Entry { public int id; public string assetKey; public Vector3 position; public float yaw; }
        [Serializable] public sealed class Layout { public int version=1; public List<Entry> items=new List<Entry>(); }
        public string SavePath
        {
            get
            {
                var room=GetComponent<RoomSandbox>();
                string key=string.IsNullOrEmpty(room.LayoutKey)?(room.HalfSize.x>4?"modern-condo":"home-sandbox"):room.LayoutKey;
                return Path.Combine(Application.persistentDataPath,key+"-v1.json");
            }
        }
        public static bool Validate(Layout layout)
        {
            if(layout==null || layout.version!=1 || layout.items==null || layout.items.Count>RoomSandbox.Limit) return false;
            foreach(var e in layout.items)
                if(e==null || (string.IsNullOrEmpty(e.assetKey) && (e.id<0 || e.id>=FurnitureCatalog.Names.Length)) || !Finite(e.position.x) || !Finite(e.position.y) || !Finite(e.position.z) || !Finite(e.yaw) || Mathf.Abs(e.position.x)>100 || Mathf.Abs(e.position.z)>100 || e.position.y<0 || e.position.y>2.5f) return false;
            return true;
        }
        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
        public void Save()
        { TrySave(); }
        public bool TrySave()
        {
            var room=GetComponent<RoomSandbox>();
            if(room.Held) { room.Message("Place or cancel the current piece before saving"); return false; }
            try
            {
                var data=new Layout(); foreach(var item in room.Items) data.items.Add(new Entry{id=item.Id,assetKey=item.AssetKey,position=item.transform.position,yaw=item.transform.eulerAngles.y});
                string temp=SavePath+".tmp"; File.WriteAllText(temp,JsonUtility.ToJson(data,true));
                if(File.Exists(SavePath)) File.Copy(SavePath,SavePath+".bak",true);
                File.Copy(temp,SavePath,true); File.Delete(temp); room.Message("Layout saved on this device");
                return true;
            }
            catch(Exception e) { Debug.LogWarning("Save failed: "+e.Message); room.Message("Could not save layout; previous backup retained"); return false; }
        }
        public void Load()
        {
            var room=GetComponent<RoomSandbox>();
            if(room.Held) { room.Message("Place or cancel the current piece before loading"); return; }
            try
            {
                if(!File.Exists(SavePath)) { room.Message("No saved layout on this device yet"); return; }
                if(new FileInfo(SavePath).Length>1000000) throw new InvalidDataException("Save file too large");
                var data=JsonUtility.FromJson<Layout>(File.ReadAllText(SavePath));
                if(!Validate(data)) throw new InvalidDataException("Invalid or unsupported layout");
                foreach(var entry in data.items) if(!string.IsNullOrEmpty(entry.assetKey) && (!room.Library || room.Library.Find(entry.assetKey)==null)) throw new InvalidDataException("Missing asset: "+entry.assetKey);
                // Stage and validate geometry before replacing the user's current room.
                var old=new List<FurnitureItem>(room.Items);
                foreach(var item in old) item.gameObject.SetActive(false);
                var staged=new List<FurnitureItem>(); bool valid=true;
                try
                {
                    foreach(var entry in data.items)
                    {
                        var item=string.IsNullOrEmpty(entry.assetKey)?room.Add(entry.id,entry.position,Quaternion.Euler(0,entry.yaw,0)):room.AddAsset(entry.assetKey,entry.position,Quaternion.Euler(0,entry.yaw,0)); staged.Add(item);
                        if(!room.IsValid(item)) { valid=false; break; }
                    }
                }
                catch { valid=false; }
                if(!valid)
                {
                    foreach(var item in staged) { room.Items.Remove(item); item.gameObject.SetActive(false); Destroy(item.gameObject); }
                    foreach(var item in old) item.gameObject.SetActive(true);
                    throw new InvalidDataException("Layout contains out-of-bounds placements");
                }
                foreach(var item in old) { room.Items.Remove(item); Destroy(item.gameObject); }
                room.Message("Saved layout restored");
            }
            catch(Exception e) { Debug.LogWarning("Load failed: "+e.Message); room.Message("Load failed; current layout preserved"); }
        }
    }
}
