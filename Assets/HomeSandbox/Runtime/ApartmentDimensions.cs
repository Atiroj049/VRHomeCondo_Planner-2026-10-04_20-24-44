using System.Collections.Generic;
using UnityEngine;

namespace HomeSandbox
{
    // Outer model envelopes in metres, in the catalog prefab's X, Y (up), Z axes.
    // Setup variants include the surrounding accessories and chairs.
    internal static class ApartmentDimensions
    {
        static readonly Dictionary<string,Vector3> sizes=new Dictionary<string,Vector3>
        {
            {"BR Cabinet 01",new Vector3(.12f,.68f,.90f)},
            {"BR Vanity 01",new Vector3(.50f,1.05f,.90f)},
            {"BathTub Base 01",new Vector3(.85f,1.95f,1.75f)},
            {"Hamper 01",new Vector3(.40f,.60f,.40f)},
            {"Shower Base 01",new Vector3(.90f,2.05f,.90f)},
            {"Toilet Apt 01",new Vector3(.71f,.77f,.42f)},
            {"Bed Apt 01 01",new Vector3(2.05f,.98f,1.05f)},
            {"Bed Apt 01 02",new Vector3(2.05f,.98f,1.05f)},
            {"Bed Apt 02 01",new Vector3(2.12f,1.12f,1.72f)},
            {"Dresser Apt 01",new Vector3(.48f,.80f,1.20f)},
            {"Dresser Closet 01",new Vector3(.60f,2.10f,1.05f)},
            {"Table End 01",new Vector3(.44f,.55f,.55f)},
            {"Table End 02",new Vector3(.42f,.55f,.42f)},
            {"Cabinet Base Corner 01",new Vector3(.90f,.90f,.90f)},
            {"Cabinet Base DD 01",new Vector3(.60f,.90f,.80f)},
            {"Cabinet Base SD 01",new Vector3(.60f,.90f,.55f)},
            {"Cabinet Base Sink 01",new Vector3(.60f,1.24f,.90f)},
            {"Cabinet Shelf 01",new Vector3(.35f,.04f,.90f)},
            {"Cabinet Tall DD 01",new Vector3(.60f,2.10f,.80f)},
            {"Cabinet Wall Corner 01",new Vector3(.75f,.75f,.75f)},
            {"Cabinet Wall DD 01",new Vector3(.35f,.75f,.80f)},
            {"Cabinet Wall DD 02",new Vector3(.35f,.42f,.80f)},
            {"Cabinet Wall DD 03",new Vector3(.35f,.75f,.90f)},
            {"Cabinet Wall SD 01",new Vector3(.35f,.75f,.55f)},
            {"Fridge 01",new Vector3(.72f,1.75f,.70f)},
            {"Range Hood",new Vector3(.50f,.15f,.75f)},
            {"Stove 01",new Vector3(.66f,1.10f,.76f)},
            {"Bench Apt 01",new Vector3(.55f,.82f,1.80f)},
            {"Chair Apt 01",new Vector3(.50f,.90f,.46f)},
            {"Shelf Apt 01",new Vector3(.38f,1.90f,1.05f)},
            {"Sofa Apt 01",new Vector3(.88f,.84f,2.10f)},
            {"Sofa Apt 02",new Vector3(.88f,.84f,2.10f)},
            {"Table Coffee 01",new Vector3(.60f,.42f,1.15f)},
            {"Table Computer 01",new Vector3(.65f,.75f,1.45f)},
            {"Table Computer 01 Setup",new Vector3(1.16f,1.16f,1.45f)},
            {"Table Dining Apt 01",new Vector3(1.20f,.75f,1.20f)},
            {"Table Dining Apt 01 Setup Variant",new Vector3(1.48f,.98f,1.52f)},
            {"Table Media 01",new Vector3(.45f,.50f,1.65f)},
            {"Table Side Apt 01",new Vector3(.43f,.50f,.48f)},
            {"WallShelf Apt 01",new Vector3(.24f,.26f,.36f)},
            {"WallShelf Apt 02",new Vector3(.36f,.55f,1.65f)},
            {"Bench Apt 02",new Vector3(1.32f,.44f,.70f)},
            {"BarCabinet Apt 01",new Vector3(.48f,.98f,.62f)},
            {"BarCabinet Apt 01 Filled Variant",new Vector3(.48f,1.37f,.62f)},
            {"BarCabinet Apt 02",new Vector3(1.95f,1.78f,.52f)},
            {"BarCabinet Apt 02 Filled",new Vector3(1.95f,1.78f,.52f)},
            {"BarCabinet Apt 02 Base",new Vector3(.52f,.89f,.52f)},
            {"BarCabinet Apt 02 Center",new Vector3(.93f,.89f,.52f)},
            {"BarCabinet Apt 02 CenterBase",new Vector3(1.95f,.89f,.52f)},
            {"BarCabinet Apt 02 CenterTower",new Vector3(1.44f,1.78f,.52f)},
            {"BarCabinet Apt 02 Side",new Vector3(.52f,.89f,.50f)},
            {"BarCabinet Apt 02 Tower",new Vector3(.52f,1.78f,.52f)},
            {"BarCabinet Apt 03",new Vector3(.60f,1.85f,.60f)},
            {"BarCabinet Apt 03 Filled",new Vector3(.60f,1.85f,.60f)},
            {"BarCabinet Apt 04",new Vector3(1.40f,1.15f,.78f)},
            {"BarCabinet Apt 04 Filled",new Vector3(.60f,1.85f,.60f)}
        };

        public static void Fit(GameObject item,string name)
        {
            var box=item.GetComponent<BoxCollider>();
            var original=box.size;
            if(!sizes.TryGetValue(name,out var target))target=original*RoomSandbox.ApartmentModelScale;
            var scale=new Vector3(target.x/original.x,target.y/original.y,target.z/original.z);
            var envelope=new GameObject("Furniture dimensions").transform;
            envelope.SetParent(item.transform,false);
            for(int i=item.transform.childCount-1;i>=0;i--)
            {
                var child=item.transform.GetChild(i);
                if(child!=envelope)child.SetParent(envelope,false);
            }
            envelope.localScale=scale;
            box.center=Vector3.Scale(box.center,scale);
            box.size=target;
        }
    }
}
