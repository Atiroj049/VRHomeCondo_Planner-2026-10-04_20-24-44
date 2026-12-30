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
        static readonly Vector3[] contactAxes={Vector3.right,Vector3.forward};
        public const int Limit = 100;
        // Apartment Kit models use a larger scale than the room's metre-based geometry.
        public const float ApartmentModelScale = 2f / 3f;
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
            ApartmentDimensions.Fit(go,entry.Name);
            var item=go.GetComponent<FurnitureItem>(); Items.Add(item); return item;
        }
        public void BeginAsset(string key)
        {
            Cancel(); if(Items.Count>=Limit) { Message("Room limit reached"); return; }
            Held=AddAsset(key,Vector3.zero,Quaternion.identity); HoldHeight=0; isNew=true;
            Message("Position "+ItemName(Held)+" / Q,E or right stick up,down: height");
        }
        public void Lift(float amount)
        {
            if(!Held) return;
            var p=Held.transform.position;p.y=Mathf.Clamp(HoldHeight+amount,0,2.5f);
            MoveHeld(p);HoldHeight=Held.transform.position.y;
        }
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
            MoveHeld(point);
            if(Snap && IsValid(Held)) SnapToContact();
        }
        void MoveHeld(Vector3 target)
        {
            // While arranging, the preview follows the target freely. Place()
            // validates the final pose; Cancel() restores the original one.
            Held.transform.position=target;
        }
        void SnapToContact()
        {
            // Nearby surfaces override the 25 cm grid so cabinets can meet wall/furniture faces.
            var box=Held.GetComponent<BoxCollider>();
            foreach(var axis in contactAxes)
            {
                float positive=SandboxCollision.BoxTravel(box,axis*.12f);
                float negative=SandboxCollision.BoxTravel(box,-axis*.12f);
                float distance=Mathf.Min(positive,negative);
                if(distance>=.1199f || distance<.0001f) continue;
                var before=Held.transform.position;
                Held.transform.position+=axis*(positive<=negative?distance:-distance);
                if(!IsValid(Held)) Held.transform.position=before;
            }
        }
        public void Rotate(float degrees)
        {
            if(!Held) return;
            Held.transform.rotation=Quaternion.AngleAxis(degrees,Vector3.up)*Held.transform.rotation;
            Message(IsValid(Held)?"Rotated / trigger to place":"Rotated / keep inside room bounds before placing");
        }
        public bool IsValid(FurnitureItem item)
        {
            Physics.SyncTransforms();
            var box=item.GetComponent<BoxCollider>(); var bounds=box.bounds;
            if(bounds.min.y<-.02f || bounds.max.y>3) return false;
            if(bounds.min.x< -HalfSize.x+SandboxCollision.Skin || bounds.max.x>HalfSize.x-SandboxCollision.Skin || bounds.min.z< -HalfSize.y+SandboxCollision.Skin || bounds.max.z>HalfSize.y-SandboxCollision.Skin) return false;
            // Every furniture type may overlap while arranging and when placed.
            // Keep room and height limits consistent with restored layouts.
            return true;
        }
        public void Place()
        {
            if(!Held) return;
            if(!IsValid(Held)) { Message("Keep the piece inside room bounds and below the ceiling"); return; }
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
