using System.Collections.Generic;
using UnityEngine;

namespace HomeSandbox
{
    public sealed class RoomSandbox : MonoBehaviour
    {
        public Transform FurnitureRoot;
        public Material Wood, Fabric, Dark, Accent;
        public TextMesh StatusLabel;
        public readonly List<FurnitureItem> Items = new List<FurnitureItem>();
        public FurnitureItem Held { get; private set; }
        public bool Snap = true;
        public Vector2 HalfSize = new Vector2(4,3);
        public StartScreen StartScreen;
        public string LayoutKey;
        public ApartmentLibrary Library;
        public AssetMenu AssetMenu;
        public float HoldHeight { get; private set; }
        public string Status { get; private set; } = "Choose a piece to start designing";
        Vector3 originalPosition;
        Quaternion originalRotation;
        bool isNew;
        readonly Collider[] overlaps = new Collider[128];
        public const int Limit = 100;
        public bool IsPlaced(FurnitureItem item) => item && !(isNew && Held==item);
        public bool TryGetPrice(FurnitureItem item,out int price)
        {
            price=0;
            if(string.IsNullOrEmpty(item.AssetKey)) { price=FurnitureCatalog.Prices[item.Id];return true; }
            var entry=Library?Library.Find(item.AssetKey):null;
            if(entry==null || !entry.HasPrice || entry.PriceTHB<0) return false;
            price=entry.PriceTHB;return true;
        }
        public long Total { get { long total=0; foreach(var item in Items) if(IsPlaced(item) && TryGetPrice(item,out int price)) total+=price; return total; } }
        public string ItemName(FurnitureItem item) => string.IsNullOrEmpty(item.AssetKey)?FurnitureCatalog.Names[item.Id]:Library.Find(item.AssetKey)?.Name??"Apartment asset";
        public FurnitureItem AddAsset(string key,Vector3 position,Quaternion rotation)
        {
            var entry=Library?Library.Find(key):null;
            if(entry==null || !entry.Prefab) throw new System.ArgumentException("Missing catalog asset: "+key);
            var go=Instantiate(entry.Prefab,position,rotation,FurnitureRoot);
            var item=go.GetComponent<FurnitureItem>(); Items.Add(item); return item;
        }
        public void BeginAsset(string key)
        {
            Cancel(); if(Items.Count>=Limit) { Message("Room limit reached"); return; }
            Held=AddAsset(key,Vector3.zero,Quaternion.identity); HoldHeight=0; isNew=true;
            Message("Position "+ItemName(Held)+" / Q,E or right stick up,down: height");
        }
        public void Lift(float amount) { if(Held) { HoldHeight=Mathf.Clamp(HoldHeight+amount,0,2.5f); var p=Held.transform.position; p.y=HoldHeight; Held.transform.position=p; } }
        public void Message(string text) { Status=text; Refresh(); }
        public void Refresh()
        {
            if(StatusLabel) StatusLabel.text = "YOUR SPACE / YOUR RULES\n" + Items.Count + " pieces   |   THB " + Total.ToString("N0") + "\n" + Status + "\nGrid: " + (Snap?"0.25 m":"free") + "   |   Room: " + HalfSize.x*2 + " x " + HalfSize.y*2 + " m";
        }
        public FurnitureItem Add(int id,Vector3 position,Quaternion rotation)
        {
            var go = FurnitureCatalog.Create(id,FurnitureRoot,Wood,Fabric,Dark);
            go.transform.SetPositionAndRotation(position,rotation);
            var item=go.GetComponent<FurnitureItem>(); Items.Add(item); return item;
        }
        public void BeginNew(int id)
        {
            Cancel();
            if(Items.Count>=Limit) { Message("Room limit reached (100 pieces)"); return; }
            Held=Add(id,new Vector3(0,0,0),Quaternion.identity); HoldHeight=0; isNew=true;
            Message("Position " + FurnitureCatalog.Names[id] + " / trigger to place");
        }
        public void Pick(FurnitureItem item)
        {
            if(!item || !Items.Contains(item)) return;
            Cancel(); Held=item; isNew=false; originalPosition=item.transform.position; originalRotation=item.transform.rotation;
            HoldHeight=item.transform.position.y; Message("Moving " + ItemName(item));
        }
        public void Move(Vector3 point)
        {
            if(!Held) return;
            point.y=HoldHeight;
            if(Snap) { point.x=Mathf.Round(point.x*4)/4; point.z=Mathf.Round(point.z*4)/4; }
            Held.transform.position=point;
        }
        public void Rotate(float degrees) { if(Held) Held.transform.Rotate(0,degrees,0,Space.World); }
        public bool IsValid(FurnitureItem item)
        {
            Physics.SyncTransforms();
            var box=item.GetComponent<BoxCollider>(); var bounds=box.bounds;
            if(bounds.min.y<-.02f || bounds.max.y>3) return false;
            if(bounds.min.x< -HalfSize.x+.05f || bounds.max.x>HalfSize.x-.05f || bounds.min.z< -HalfSize.y+.05f || bounds.max.z>HalfSize.y-.05f) return false;
            int count=Physics.OverlapBoxNonAlloc(box.transform.TransformPoint(box.center),box.size*.49f,overlaps,item.transform.rotation,~0,QueryTriggerInteraction.Ignore);
            if(count==overlaps.Length) return false;
            for(int i=0;i<count;i++) if(overlaps[i]!=box && (overlaps[i].GetComponent<FurnitureItem>() || overlaps[i].GetComponent<RoomObstacle>())) return false;
            return true;
        }
        public void Place()
        {
            if(!Held) return;
            if(!IsValid(Held)) { Message("Blocked: keep inside room and clear of furniture"); return; }
            Held=null; isNew=false; Message("Placed / point at a piece to move it");
        }
        public void Cancel()
        {
            if(!Held) return;
            if(isNew) { Items.Remove(Held); Held.gameObject.SetActive(false); Destroy(Held.gameObject); }
            else Held.transform.SetPositionAndRotation(originalPosition,originalRotation);
            Held=null; isNew=false; Refresh();
        }
        public void Delete()
        {
            if(!Held) { Message("Select a piece before deleting"); return; }
            Items.Remove(Held); Held.gameObject.SetActive(false); Destroy(Held.gameObject); Held=null; isNew=false; Message("Piece removed");
        }
        public void Clear()
        {
            Held=null; isNew=false;
            foreach(var item in Items) { item.gameObject.SetActive(false); Destroy(item.gameObject); }
            Items.Clear(); Message("Room cleared");
        }
        public void Command(RoomButton button)
        {
            switch(button.Command)
            {
                case 0: BeginNew(button.ItemId); break;
                case 1: GetComponent<LayoutStore>().Save(); break;
                case 2: GetComponent<LayoutStore>().Load(); break;
                case 3: Snap=!Snap; Refresh(); break;
                case 4: Delete(); break;
                case 5: Cancel(); Message("Move cancelled"); break;
                case 6: Rotate(45); break;
                case 7: StartScreen.Show(); break;
                case 10: StartScreen.Enter(); break;
                case 11: StartScreen.SelectMap(button.ItemId); break;
                case 12: AssetMenu.Toggle(); break;
                case 13: AssetMenu.ChangePage(button.ItemId); break;
                case 14: AssetMenu.Spawn(button.ItemId); break;
            }
        }
        void OnEnable() { if(!FurnitureRoot) return; Items.Clear(); Items.AddRange(FurnitureRoot.GetComponentsInChildren<FurnitureItem>(true)); Refresh(); }
    }
}
