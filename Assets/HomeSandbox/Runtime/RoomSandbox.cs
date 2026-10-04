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
            // Keep the placement root at unit scale; geometry and its collision box agree.
            foreach(Transform model in go.transform)
            {
                model.localPosition*=ApartmentModelScale;
                model.localScale*=ApartmentModelScale;
            }
            var box=go.GetComponent<BoxCollider>();
            box.center*=ApartmentModelScale;
            box.size*=ApartmentModelScale;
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
            var start=Held.transform.position;
            bool validStart=IsValid(Held);
            if(!validStart && isNew)
            {
                // A new preview may start in occupied space. Accept its first clear floor target.
                Held.transform.position=target;
                if(!IsValid(Held)) Held.transform.position=start;
                return;
            }
            var delta=target-start;
            float length=delta.magnitude;
            if(length<.00001f) return;
            float travel=SandboxCollision.BoxTravel(Held.GetComponent<BoxCollider>(),delta);
            Held.transform.position=start+delta/length*travel;
            if(!IsValid(Held)) Held.transform.position=start;
            if(travel<length)
            {
                // Preserve tangential motion when a drag reaches a wall or another piece.
                SlideHeld(new Vector3(target.x-Held.transform.position.x,0,0));
                SlideHeld(new Vector3(0,0,target.z-Held.transform.position.z));
                SlideHeld(new Vector3(0,target.y-Held.transform.position.y,0));
            }
        }
        void SlideHeld(Vector3 delta)
        {
            float length=delta.magnitude;if(length<.00001f)return;
            var before=Held.transform.position;
            float travel=SandboxCollision.BoxTravel(Held.GetComponent<BoxCollider>(),delta);
            Held.transform.position+=delta/length*travel;
            if(!IsValid(Held))Held.transform.position=before;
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
            var before=Held.transform.rotation;
            int steps=Mathf.Max(1,Mathf.CeilToInt(Mathf.Abs(degrees)));
            for(int i=1;i<=steps;i++)
            {
                Held.transform.rotation=Quaternion.AngleAxis(degrees*i/steps,Vector3.up)*before;
                if(!IsValid(Held)) { Held.transform.rotation=before;Message("Rotation blocked by wall or furniture");return; }
            }
        }
        public bool IsValid(FurnitureItem item)
        {
            Physics.SyncTransforms();
            var box=item.GetComponent<BoxCollider>(); var bounds=box.bounds;
            if(bounds.min.y<-.02f || bounds.max.y>3) return false;
            if(bounds.min.x< -HalfSize.x+SandboxCollision.Skin || bounds.max.x>HalfSize.x-SandboxCollision.Skin || bounds.min.z< -HalfSize.y+SandboxCollision.Skin || bounds.max.z>HalfSize.y-SandboxCollision.Skin) return false;
            return SandboxCollision.BoxClear(box);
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
