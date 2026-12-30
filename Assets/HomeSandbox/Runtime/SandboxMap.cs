using UnityEngine;
namespace HomeSandbox
{
    public sealed class SandboxMap : MonoBehaviour
    {
        public string Id, Title, Description;
        public bool GroundLevelHouse;
        public int CondoFloor=6;
        public Vector2 HalfSize;
        public Vector3 Spawn;
        public Transform Furniture;
        public Texture2D Preview;
        [System.NonSerialized] public System.Collections.Generic.List<Vector2> WalkBoundary;
        [System.NonSerialized] public bool Visited;
        [System.NonSerialized] public Vector3 ReturnPosition;
        [System.NonSerialized] public Quaternion ReturnRotation=Quaternion.identity;
    }
}
