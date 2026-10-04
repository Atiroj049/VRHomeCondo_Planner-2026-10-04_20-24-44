using UnityEngine;

namespace HomeSandbox
{
    public static class SandboxCollision
    {
        public const float Skin = .002f;
        static readonly Collider[] overlaps = new Collider[256];
        static readonly RaycastHit[] hits = new RaycastHit[256];

        public static bool Solid(Collider collider, FurnitureItem ignored = null)
        {
            if(!collider || !collider.enabled || collider.isTrigger) return false;
            var item=collider.GetComponentInParent<FurnitureItem>();
            return item ? item!=ignored : collider.GetComponentInParent<RoomObstacle>();
        }

        public static bool BoxClear(BoxCollider box)
        {
            Physics.SyncTransforms();
            var t=box.transform;
            var half=Vector3.Scale(box.size*.5f,t.lossyScale);
            int count=Physics.OverlapBoxNonAlloc(t.TransformPoint(box.center),half,overlaps,t.rotation,~0,QueryTriggerInteraction.Ignore);
            if(count==overlaps.Length) return false;
            var item=box.GetComponent<FurnitureItem>();
            for(int i=0;i<count;i++)
                if(Solid(overlaps[i],item) && Physics.ComputePenetration(box,t.position,t.rotation,
                    overlaps[i],overlaps[i].transform.position,overlaps[i].transform.rotation,out _,out float depth) && depth>.001f)
                    return false;
            return true;
        }

        // Sweep the full oriented footprint, excluding floors, visual helpers and the held item.
        public static float BoxTravel(BoxCollider box, Vector3 delta)
        {
            float length=delta.magnitude;
            if(length<.00001f) return length;
            Physics.SyncTransforms();
            var t=box.transform;
            var half=Vector3.Scale(box.size*.5f,t.lossyScale);
            int count=Physics.BoxCastNonAlloc(t.TransformPoint(box.center),half,delta/length,hits,t.rotation,length,~0,QueryTriggerInteraction.Ignore);
            if(count==hits.Length) return 0;
            float travel=length;
            var item=box.GetComponent<FurnitureItem>();
            for(int i=0;i<count;i++) if(Solid(hits[i].collider,item)) travel=Mathf.Min(travel,Mathf.Max(0,hits[i].distance-Skin));
            return travel;
        }
    }
}
