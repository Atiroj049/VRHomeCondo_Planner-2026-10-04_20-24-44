using System;
using UnityEngine;
namespace HomeSandbox
{
    [CreateAssetMenu(menuName="Home Sandbox/Apartment Library")]
    public sealed class ApartmentLibrary : ScriptableObject
    {
        [Serializable] public class Entry { public string Key, Name, Category; public GameObject Prefab; public bool HasPrice; [Min(0)] public int PriceTHB; }
        public Entry[] Entries=Array.Empty<Entry>();
        public Entry Find(string key) { foreach(var entry in Entries) if(entry.Key==key) return entry; return null; }
    }
}
