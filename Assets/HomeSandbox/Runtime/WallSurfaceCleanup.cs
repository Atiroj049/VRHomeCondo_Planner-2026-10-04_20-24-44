using System.Collections.Generic;
using UnityEngine;

namespace HomeSandbox
{
    // Remove only covered portions of wall triangles. All coordinates and UVs stay
    // in the original mesh's local frame, including for rotated walls.
    public sealed class WallSurfaceCleanup : MonoBehaviour
    {
        readonly List<Mesh> owned=new List<Mesh>();
        struct Vertex
        {
            public Vector3 p;
            public Vector2 uv;
            public Vertex(Vector3 point,Vector2 texture){p=point;uv=texture;}
        }
        public static void Ensure(SandboxMap map)
        {
            if(map.GetComponent<WallSurfaceCleanup>())return;
            map.gameObject.AddComponent<WallSurfaceCleanup>().Build();
        }
        void Build()
        {
            var prior=new List<MeshRenderer>();
            foreach(var filter in GetComponentsInChildren<MeshFilter>())
            {
                var mesh=filter.sharedMesh;
                var renderer=filter.GetComponent<MeshRenderer>();
                if(!mesh || mesh.name!="Cube" || !renderer || !renderer.enabled ||
                    filter.name.IndexOf("wall",System.StringComparison.OrdinalIgnoreCase)<0 ||
                    filter.GetComponentInParent<FurnitureItem>())continue;
                var cutters=new List<Matrix4x4>();
                var contactBounds=renderer.bounds;
                contactBounds.Expand(.0002f);
                foreach(var other in prior)if(contactBounds.Intersects(other.bounds))
                    cutters.Add(other.transform.worldToLocalMatrix*filter.transform.localToWorldMatrix);
                prior.Add(renderer);
                if(cutters.Count==0)continue;
                var positions=mesh.vertices;var normals=mesh.normals;var tex=mesh.uv;var indices=mesh.triangles;
                var vertices=new List<Vector3>();var normalList=new List<Vector3>();
                var uv=new List<Vector2>();var triangles=new List<int>();bool changed=false;
                for(int i=0;i<indices.Length;i+=3)
                {
                    var triangle=new List<Vertex>();
                    for(int j=0;j<3;j++){int k=indices[i+j];triangle.Add(new Vertex(positions[k],tex[k]));}
                    var polygons=new List<List<Vertex>>{triangle};
                    foreach(var cutter in cutters)
                    {
                        var next=new List<List<Vertex>>();
                        foreach(var polygon in polygons)changed|=Subtract(polygon,cutter,next);
                        polygons=next;
                    }
                    foreach(var polygon in polygons)
                    {
                        int first=vertices.Count;
                        foreach(var v in polygon){vertices.Add(v.p);normalList.Add(normals[indices[i]]);uv.Add(v.uv);}
                        for(int j=1;j+1<polygon.Count;j++){triangles.Add(first);triangles.Add(first+j);triangles.Add(first+j+1);}
                    }
                }
                if(!changed)continue;
                var surface=new Mesh{name="Clipped wall surface"};
                if(vertices.Count>65535)surface.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                surface.SetVertices(vertices);surface.SetNormals(normalList);surface.SetUVs(0,uv);
                surface.SetTriangles(triangles,0);surface.RecalculateBounds();surface.RecalculateTangents();
                owned.Add(surface);filter.sharedMesh=surface;
            }
        }
        static bool Subtract(List<Vertex> polygon,Matrix4x4 toBox,List<List<Vertex>> output)
        {
            var inside=polygon;var outside=new List<List<Vertex>>();
            for(int axis=0;axis<3;axis++)for(int sign=-1;sign<=1;sign+=2)
            {
                var keep=new List<Vertex>();var cut=new List<Vertex>();
                var a=inside[inside.Count-1];float da=Distance(a,toBox,axis,sign);
                foreach(var b in inside)
                {
                    float db=Distance(b,toBox,axis,sign);
                    if((da>0)!=(db>0))
                    {
                        float t=da/(da-db);
                        var v=new Vertex(Vector3.Lerp(a.p,b.p,t),Vector2.Lerp(a.uv,b.uv,t));
                        keep.Add(v);cut.Add(v);
                    }
                    if(db>0)keep.Add(b);else cut.Add(b);
                    a=b;da=db;
                }
                if(cut.Count<3){output.Add(polygon);return false;}
                if(keep.Count>=3)outside.Add(keep);
                inside=cut;
            }
            Vector3 area=Vector3.zero;
            for(int i=1;i+1<inside.Count;i++)area+=Vector3.Cross(inside[i].p-inside[0].p,inside[i+1].p-inside[0].p);
            if(area.sqrMagnitude<1e-16f){output.Add(polygon);return false;}
            output.AddRange(outside);return true;
        }
        static float Distance(Vertex v,Matrix4x4 toBox,int axis,int sign)
        {
            float d=toBox.MultiplyPoint3x4(v.p)[axis]*sign-.5f;
            return Mathf.Abs(d)<.00001f?0:d;
        }
        void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}
    }
}
