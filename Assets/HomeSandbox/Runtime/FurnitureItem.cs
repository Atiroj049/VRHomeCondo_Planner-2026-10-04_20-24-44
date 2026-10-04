using UnityEngine;
namespace HomeSandbox
{
    public sealed class FurnitureItem : MonoBehaviour
    {
        public int Id;
        public string AssetKey;
        void Awake()
        {
            if(string.IsNullOrEmpty(AssetKey))FurnitureCatalog.FitCollisionToModel(gameObject);
        }
    }
}
