using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace HomeSandbox.Editor
{
    public static class PlanIllustration
    {
        struct Shape
        {
            public Vector2 origin,u,v;
            public Color32 fill,edge;
            public float order;
            public bool wood,round;
        }
        public static void Bake(SandboxMap map)
        {
            const int width=1400;
            float span=2*map.HalfSize.x+.7f,ppu=width/span;
            int height=Mathf.CeilToInt((2*map.HalfSize.y+.7f)*ppu);
            var pixels=new Color32[width*height];
            var shapes=new List<Shape>();
            foreach(var mesh in map.GetComponentsInChildren<MeshFilter>(true))
            {
                if(!mesh.sharedMesh || mesh.GetComponentInParent<CondoExterior>() || mesh.GetComponentInParent<RoomCeiling>())continue;
                var t=mesh.transform;var name=t.name.ToLowerInvariant();
                if(name.Contains("label")||name.Contains("lintel")||name.Contains("ceiling")||name.Contains("handle"))continue;
                var bounds=mesh.sharedMesh.bounds;
                Vector2 Point(float x,float z)
                {
                    var p=map.transform.InverseTransformPoint(t.TransformPoint(new Vector3(x,bounds.center.y,z)));
                    return new Vector2(width*.5f+p.x*ppu,height*.5f+p.z*ppu);
                }
                var a=Point(bounds.min.x,bounds.min.z);
                var u=Point(bounds.max.x,bounds.min.z)-a;var v=Point(bounds.min.x,bounds.max.z)-a;
                if(Mathf.Abs(u.x*v.y-u.y*v.x)<1)continue;
                bool floor=name.Contains("floor"),tile=name.Contains("tile");
                bool wall=name.Contains("wall")||name.Contains("exterior")||name.Contains("partition")||name.StartsWith("bath ")&&name.EndsWith("side");
                var fill=new Color32(207,191,168,255);
                if(floor)fill=tile?new Color32(223,224,216,255):new Color32(234,224,207,255);
                if(name.Contains("rug"))fill=new Color32(211,206,187,255);
                if(name.Contains("seat")||name.Contains("cushion")||name.Contains("mattress"))fill=new Color32(220,217,200,255);
                if(name.Contains("pillow")||name.Contains("basin")||name.Contains("worktop")||name.Contains("tray"))fill=new Color32(245,242,232,255);
                if(name.Contains("window")||name.Contains("glass"))fill=new Color32(183,202,195,255);
                if(wall)fill=new Color32(78,80,73,255);
                shapes.Add(new Shape{origin=a,u=u,v=v,fill=fill,edge=wall?fill:new Color32(141,137,121,255),
                    order=wall?100f:floor?(tile?-9:-10):map.transform.InverseTransformPoint(t.position).y,
                    wood=floor&&!tile,round=mesh.sharedMesh.name=="Cylinder"||mesh.sharedMesh.name=="Sphere"});
            }
            shapes.Sort((a,b)=>a.order.CompareTo(b.order));
            foreach(var s in shapes)
            {
                var a=s.origin;var b=a+s.u;var c=a+s.v;var d=b+s.v;
                var min=Vector2.Min(Vector2.Min(a,b),Vector2.Min(c,d));var max=Vector2.Max(Vector2.Max(a,b),Vector2.Max(c,d));
                float det=s.u.x*s.v.y-s.u.y*s.v.x,ulen=s.u.magnitude,vlen=s.v.magnitude;
                for(int y=Mathf.Max(0,(int)min.y);y<Mathf.Min(height,Mathf.CeilToInt(max.y));y++)
                for(int x=Mathf.Max(0,(int)min.x);x<Mathf.Min(width,Mathf.CeilToInt(max.x));x++)
                {
                    float dx=x+.5f-a.x,dy=y+.5f-a.y,p=(dx*s.v.y-dy*s.v.x)/det,q=(s.u.x*dy-s.u.y*dx)/det;
                    if(p<0||q<0||p>1||q>1)continue;
                    float edge=Mathf.Min(Mathf.Min(p,1-p)*ulen,Mathf.Min(q,1-q)*vlen);
                    if(s.round){float rad=Mathf.Sqrt((p-.5f)*(p-.5f)+(q-.5f)*(q-.5f));if(rad>.5f)continue;edge=(.5f-rad)*Mathf.Min(ulen,vlen);}
                    var color=edge<1.7f?s.edge:s.fill;
                    if(s.wood&&edge>=1.7f && (y%22==0 || (x+(y/22%3)*63)%188==0))color=new Color32(218,208,191,255);
                    pixels[y*width+x]=color;
                }
            }
            var texture=new Texture2D(width,height,TextureFormat.RGBA32,false);
            try
            {
                texture.SetPixels32(pixels);texture.Apply();
                string path="Assets/HomeSandbox/Previews/"+map.Id+".png";
                Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,texture.EncodeToPNG());
                AssetDatabase.ImportAsset(path);
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                importer.npotScale=TextureImporterNPOTScale.None;
                importer.maxTextureSize=2048;importer.alphaIsTransparency=true;
                importer.SaveAndReimport();map.Preview=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }
            finally{Object.DestroyImmediate(texture);}
        }
    }
}
