using UnityEngine;

namespace HomeSandbox
{
    public static class FurnitureCatalog
    {
        public static readonly string[] Names = { "Linen sofa", "Lounge chair", "Coffee table", "Dining table", "Dining chair", "Queen bed", "Wardrobe", "Writing desk", "Low cabinet", "Plant stand" };
        public static readonly Vector3[] Sizes = { new Vector3(2.2f,.9f,.95f), new Vector3(.85f,.9f,.85f), new Vector3(1.1f,.42f,.6f), new Vector3(1.5f,.76f,.85f), new Vector3(.5f,.9f,.55f), new Vector3(1.65f,.85f,2.1f), new Vector3(1.5f,2.1f,.6f), new Vector3(1.3f,.76f,.65f), new Vector3(1.8f,.65f,.45f), new Vector3(.45f,1.1f,.45f) };
        public static readonly int[] Prices = { 18900,6900,2900,5900,1900,15900,12900,4900,6900,1200 };

        public static GameObject Create(int id, Transform parent, Material wood, Material fabric, Material dark)
        {
            var root = new GameObject(Names[id]); root.transform.SetParent(parent, false);
            var size = Sizes[id];
            if (id == 0 || id == 1)
            {
                Part(root,"Seat",new Vector3(0,.4f,0),new Vector3(size.x,.25f,size.z),fabric);
                Part(root,"Back",new Vector3(0,.72f,size.z*.4f),new Vector3(size.x,.36f,.18f),fabric);
                foreach (float sign in new[]{-1f,1f}) Part(root,"Arm",new Vector3(sign*(size.x/2-.08f),.57f,0),new Vector3(.16f,.25f,size.z),fabric);
                Legs(root,size.x,size.z,.28f,wood);
            }
            else if (id == 2 || id == 3 || id == 7)
            {
                Part(root,"Top",new Vector3(0,size.y-.04f,0),new Vector3(size.x,.08f,size.z),wood);
                Legs(root,size.x,size.z,size.y-.08f,dark);
            }
            else if (id == 4)
            {
                Part(root,"Seat",new Vector3(0,.45f,0),new Vector3(.5f,.1f,.5f),fabric);
                Part(root,"Back",new Vector3(0,.7f,.22f),new Vector3(.5f,.4f,.06f),wood);
                Legs(root,.5f,.5f,.4f,wood);
            }
            else if (id == 5)
            {
                Part(root,"Frame",new Vector3(0,.22f,0),new Vector3(size.x,.32f,size.z),wood);
                Part(root,"Mattress",new Vector3(0,.45f,-.04f),new Vector3(1.55f,.22f,1.95f),fabric);
                Part(root,"Headboard",new Vector3(0,.5f,.99f),new Vector3(size.x,.7f,.12f),wood);
                for(int p=0;p<2;p++) Part(root,"Pillow",new Vector3(p==0?-.4f:.4f,.6f,.65f),new Vector3(.6f,.12f,.4f),fabric);
            }
            else if(id == 9)
            {
                Part(root,"Pot",new Vector3(0,.22f,0),new Vector3(.32f,.44f,.32f),fabric);
                Part(root,"Stem",new Vector3(0,.6f,0),new Vector3(.05f,.6f,.05f),wood);
                Part(root,"Foliage",new Vector3(0,.87f,0),new Vector3(.45f,.45f,.45f),dark,PrimitiveType.Sphere);
            }
            else
            {
                Part(root,"Cabinet",new Vector3(0,size.y/2,0),size,wood);
                for(int p=0;p<2;p++) Part(root,"Door",new Vector3((p==0?-.25f:.25f)*size.x,size.y/2,-size.z/2-.006f),new Vector3(size.x*.48f,size.y*.94f,.015f),fabric);
            }
            var collider = root.AddComponent<BoxCollider>(); collider.center=Vector3.up*size.y/2;collider.size=size;
            var item = root.AddComponent<FurnitureItem>(); item.Id = id;
            return root;
        }

        public static void FitCollisionToModel(GameObject root)
        {
            // Include protruding doors/arms in the placement footprint so visible geometry stays clear.
            var bounds=new Bounds();bool first=true;
            foreach(var mesh in root.GetComponentsInChildren<MeshFilter>())
            {
                var b=mesh.sharedMesh.bounds;
                var matrix=root.transform.worldToLocalMatrix*mesh.transform.localToWorldMatrix;
                for(int corner=0;corner<8;corner++)
                {
                    var point=matrix.MultiplyPoint3x4(b.center+Vector3.Scale(b.extents,
                        new Vector3((corner&1)==0?-1:1,(corner&2)==0?-1:1,(corner&4)==0?-1:1)));
                    if(first){bounds=new Bounds(point,Vector3.zero);first=false;}else bounds.Encapsulate(point);
                }
            }
            var collider=root.GetComponent<BoxCollider>();
            if(!first && collider){collider.center=bounds.center;collider.size=bounds.size;}
        }

        static void Legs(GameObject root,float x,float z,float h,Material mat)
        {
            foreach(float a in new[]{-1f,1f}) foreach(float b in new[]{-1f,1f})
                Part(root,"Leg",new Vector3(a*(x/2-.09f),h/2,b*(z/2-.09f)),new Vector3(.065f,h,.065f),mat);
        }
        public static GameObject Part(GameObject root,string name,Vector3 position,Vector3 scale,Material mat,PrimitiveType type=PrimitiveType.Cube)
        {
            var go = GameObject.CreatePrimitive(type); go.name = name; go.transform.SetParent(root.transform,false);
            go.transform.localPosition = position; go.transform.localScale = scale; go.GetComponent<Renderer>().sharedMaterial = mat;
            var collider = go.GetComponent<Collider>(); collider.enabled = false;
            return go;
        }
    }
}
