// สำเนาสำหรับบอสอ่านคำอธิบายใน VS Code — ไม่ใช่ไฟล์ที่เกมนำไปใช้งาน
// ต้นฉบับ: D:\VRHomeCondo_Planner\Assets\HomeSandbox\Runtime\FloorPlanImport.cs
// อ้างอิงโค้ดที่อ่านวันที่ 11 ตุลาคม 2026
// วิธีอ่าน: [ต้นฉบับ Lxxx] คือเลขบรรทัดในไฟล์จริง ไม่ใช่เลขบรรทัดในสำเนานี้
// โค้ดแต่ละบรรทัดคัดลอกตามต้นฉบับ; เพิ่มเฉพาะคอมเมนต์อธิบายด้านบน
// ไฟล์อยู่ใน Docs นอก Assets เพื่อให้ไม่เกิดคลาสซ้ำในการคอมไพล์ Unity
// เปิด Word Wrap ด้วย Alt+Z เพื่ออ่านบรรทัดยาวได้สะดวก
// ภาพรวม: รับไฟล์ภาพ → วิเคราะห์เป็น draft → ให้ผู้ใช้ตรวจและแก้ → สร้างแมพ 3D → บันทึก JSON/รูป และกู้กลับได้
// SHA-256 ต้นฉบับ: 03c853910ef4bc1667a8e88c6ef25c75c7414689be4d4e8ee73fbbad059bd019

// [ต้นฉบับ L001] นำเข้าชื่อจาก System เช่น Serializable, Array, Action และ Exception เพื่อใช้ชนิดข้อมูลและจัดการข้อผิดพลาด
using System;
// [ต้นฉบับ L002] นำเข้าคอลเลกชันแบบระบุชนิด เช่น List<Rect> ซึ่งเป็นรายการกรอบสี่เหลี่ยมที่เพิ่มหรือลบสมาชิกได้
using System.Collections.Generic;
// [ต้นฉบับ L003] นำเข้าเครื่องมืออ่านเขียนไฟล์และโฟลเดอร์ เช่น File, Directory, Path และ FileInfo
using System.IO;
// [ต้นฉบับ L004] นำเข้าชนิดของ Unity เช่น MonoBehaviour, Texture2D, Vector2, Rect, GameObject และ Material
using UnityEngine;
// [ต้นฉบับ L005] ตั้งชื่อย่อ Screen ให้หมายถึง DesktopScreen ของโปรเจกต์ ดังนั้น Screen ในไฟล์นี้ไม่ใช่ UnityEngine.Screen โดยตรง
using Screen = HomeSandbox.DesktopScreen;
// [ต้นฉบับ L006] ตั้งชื่อย่อ GUI ให้หมายถึง DesktopGUI ของโปรเจกต์ เพื่อให้คำสั่งวาดหน้าจอผ่านระบบ UI ที่โปรเจกต์ใช้ร่วมกันบน Desktop/VR
using GUI = HomeSandbox.DesktopGUI;
// [ต้นฉบับ L007] นำเข้า namespace ของ XR; ในโค้ดไฟล์นี้ไม่มีการเรียกชื่อที่ต้องพึ่ง using นี้โดยตรง
using UnityEngine.XR;
// [ต้นฉบับ L008] จัดคลาสทั้งหมดในไฟล์เข้า namespace HomeSandbox เพื่อแยกกลุ่มชื่อของโปรเจกต์
namespace HomeSandbox
// [ต้นฉบับ L009] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
{
    // [ต้นฉบับ L010] ประกาศคลาส FloorPlanImport ให้ติดกับ GameObject ได้ผ่าน MonoBehaviour; public คือเรียกใช้จากภายนอกได้ และ sealed คือห้ามสร้างคลาสสืบทอดจากคลาสนี้
    public sealed class FloorPlanImport : MonoBehaviour
    // [ต้นฉบับ L011] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
    {
        // [ต้นฉบับ L012] ประกาศชนิดข้อมูล Plan และทำให้ Unity serialize ได้ด้วย [Serializable] / width,depth คือขนาดแปลนหน่วยเมตร / key คือรหัสแปลน / sourceCrop คือบริเวณภาพที่ใช้ (พิกัด 0–1) / walls และ windows เก็บ Rect บนระนาบแปลน / doors เก็บรายละเอียดประตู / new List สร้างรายการว่างพร้อมใช้งาน ยังไม่ได้สร้างโมเดล 3D
        [Serializable] public class Plan { public float width,depth; public string key; public Rect sourceCrop; public List<Rect> walls=new List<Rect>(); public List<Rect> windows=new List<Rect>(); public List<PlanDoorData> doors=new List<PlanDoorData>(); }
        // [ต้นฉบับ L013] เก็บ reference ไปยัง StartScreen ชื่อ Flow เพื่อเข้าถึงเมนู รายการแมพ ผู้เล่น และพื้นที่ภายใน; ต้องมีการกำหนด reference นี้ก่อนเรียกใช้งาน
        public StartScreen Flow;
        // [ต้นฉบับ L014] เก็บรูปที่โหลดล่าสุดในตัวแปร image ชนิด Texture2D; ยังเป็น null จนกว่าจะโหลดรูป
        Texture2D image;
        // [ต้นฉบับ L015] เก็บข้อมูลแปลนฉบับร่างใน draft เพื่อให้ตรวจและแก้ก่อนสร้างแมพ
        Plan draft;
        // [ต้นฉบับ L016] กำหนดกรอบภาพเริ่มต้นเป็น (x=0,y=0,width=1,height=1) หมายถึงใช้ทั้งภาพในพิกัด normalized
        Rect imageCrop=new Rect(0,0,1,1);
        // [ต้นฉบับ L017] ประกาศสถานะสองตัว: open คือเปิดหน้า Import และ browse คือเปิดหน้าต่างเลือกไฟล์; ค่าเริ่มต้นของ bool เป็น false
        bool open,browse;
        // [ต้นฉบับ L018] เก็บว่ากำลังอยู่ในโหมดแก้หน้าต่างหรือไม่
        bool editWindows;
        // [ต้นฉบับ L019] เก็บว่ากำลังอยู่ในโหมดแก้ประตูหรือไม่
        bool editDoors;
        // [ต้นฉบับ L020] เก็บ index ประตูที่เลือก; -1 หมายถึงยังไม่เลือก เพราะ index ที่ใช้จริงเริ่มจาก 0
        int selectedDoor=-1;
        // [ต้นฉบับ L021] เก็บจุดคลิกแรกของการเพิ่มประตู; Vector2? เป็น nullable จึงใช้ null แทนยังไม่มีจุดได้
        Vector2? doorStart;
        // [ต้นฉบับ L022] เก็บจุดคลิกแรกของการเพิ่มหน้าต่าง และใช้ null แทนยังไม่มีจุดเช่นเดียวกัน
        Vector2? windowStart;
        // [ต้นฉบับ L023] เปิดให้อ่านสถานะ open ผ่าน property IsOpen; => คือเขียนการคืนค่าแบบสั้น และไม่มี setter ให้ภายนอกเปลี่ยนค่าโดยตรง
        public bool IsOpen => open;
        // [ต้นฉบับ L024] เมธอด Open เปิดหน้า Import โดยตั้ง open=true และปิดหน้าต่างเลือกไฟล์ด้วย browse=false
        public void Open() { open=true; browse=false; }
        // [ต้นฉบับ L025] เก็บพาธรูป โฟลเดอร์ปัจจุบัน และข้อความสถานะเริ่มต้นที่แนะนำภาพ PNG/JPG มุมบน มีผนังมืดบนพื้นสว่าง
        string filePath="",folder="",status="PNG/JPG, top-down, dark walls on a white background.";
        // [ต้นฉบับ L026] ค่าเริ่มต้น: ความกว้างแปลน 10 เมตร, เกณฑ์ความมืด .35 และความยาวผนังขั้นต่ำ .35 เมตร; f หมายถึงค่าทศนิยมชนิด float
        float width=10,threshold=.35f,minWall=.35f;
        // [ต้นฉบับ L027] เก็บความกว้างในรูปข้อความสำหรับช่องกรอก UI แยกจากตัวเลข width เพื่อรองรับขณะผู้ใช้กำลังพิมพ์
        string widthText="10.00";
        // [ต้นฉบับ L028] เก็บตำแหน่งเลื่อนแนวนอนและแนวตั้งของรายการเลือกไฟล์
        Vector2 scroll;
        // [ต้นฉบับ L029] สร้างอาร์เรย์ข้อความว่างสองชุดสำหรับรายชื่อไฟล์และโฟลเดอร์ ทำให้ใช้อ่าน Length และวนลูปได้โดยไม่เป็น null
        string[] files=Array.Empty<string>(),directories=Array.Empty<string>();
        // [ต้นฉบับ L030] เก็บวัสดุสำหรับผนัง พื้น กรอบหน้าต่าง และกระจก ซึ่งจะสร้างขึ้นเมื่อจำเป็น
        Material wallMaterial,floorMaterial,frameMaterial,glassMaterial;
        // [ต้นฉบับ L031] รายการรูปที่คลาสสร้างและเป็นผู้ดูแล ใช้ทำลายตอนเลิกใช้งาน; readonly ห้ามเปลี่ยน reference ของรายการ แต่ยัง Add สมาชิกได้
        readonly List<Texture2D> ownedImages=new List<Texture2D>();
        // [ต้นฉบับ L032] property สร้างพาธไฟล์ JSON ในพื้นที่ข้อมูลถาวรของแอพด้วย Path.Combine; พาธจริงขึ้นกับแพลตฟอร์ม ไม่ใช่พาธ Windows ที่ใช้ได้ทุกเครื่อง
        string StorePath => Path.Combine(Application.persistentDataPath,"imported-plan-map.json");
        // [ต้นฉบับ L033] Unity เรียก Start เมื่อคอมโพเนนต์เริ่มทำงาน ใช้กำหนดโฟลเดอร์เริ่มต้น
        void Start()
        // [ต้นฉบับ L034] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L035] ใช้เงื่อนไข ?: เลือกโฟลเดอร์: Android ใช้พื้นที่ข้อมูลของแอพ ส่วนแพลตฟอร์มอื่นใช้โฟลเดอร์ Pictures ของผู้ใช้
            folder=Application.platform==RuntimePlatform.Android?Application.persistentDataPath:Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            // [ต้นฉบับ L036] ถ้าหาโฟลเดอร์เริ่มต้นไม่ได้ ให้ใช้พื้นที่ข้อมูลของแอพเป็นทางสำรอง
            if(string.IsNullOrEmpty(folder)) folder=Application.persistentDataPath;
        // [ต้นฉบับ L037] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L038] เมธอดสาธารณะ Restore สำหรับโหลดแปลนที่เคยบันทึก; เมธอดนี้ต้องถูกเรียกจากระบบอื่น ไม่ใช่ Unity callback อัตโนมัติ
        public void Restore()
        // [ต้นฉบับ L039] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L040] เริ่ม try เพื่อดักข้อผิดพลาดจากการอ่านไฟล์ แปลง JSON ตรวจข้อมูล หรือสร้างแมพ
            try
            // [ต้นฉบับ L041] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L042] หากไม่มีไฟล์แปลนที่บันทึก ให้ออกจากเมธอดทันที; return ตรงนี้เป็นการจบ Restore
                if(!File.Exists(StorePath)) return;
                // [ต้นฉบับ L043] อ่านไฟล์ JSON ทั้งหมดเป็นข้อความ แล้วแปลงเป็นออบเจ็กต์ Plan ด้วย JsonUtility.FromJson<Plan>
                var plan=JsonUtility.FromJson<Plan>(File.ReadAllText(StorePath));
                // [ต้นฉบับ L044] เรียก ValidPlan ตรวจข้อมูล หากไม่ผ่านให้โยน InvalidDataException ไปที่ catch
                if(!ValidPlan(plan)) throw new InvalidDataException("Invalid saved plan");
                // [ต้นฉบับ L045] ประกอบพาธของรูป preview ที่เคยบันทึกชื่อ imported-plan.png
                string preview=Path.Combine(Application.persistentDataPath,"imported-plan.png");
                // [ต้นฉบับ L046] ถ้ามีรูป ให้สร้าง Texture2D เริ่มต้น 2×2 แล้ว LoadImage จากไบต์ไฟล์ ซึ่งปรับขนาด texture ตามภาพจริง; เพิ่มลง ownedImages / บรรทัดนี้ไม่ได้ตรวจผล bool ของ LoadImage แบบเมธอด LoadImageFile
                if(File.Exists(preview)) { image=new Texture2D(2,2); image.LoadImage(File.ReadAllBytes(preview)); ownedImages.Add(image); }
                // [ต้นฉบับ L047] รองรับข้อมูลเก่าที่ไม่มีรายการหน้าต่าง โดยเปลี่ยน null เป็นรายการว่าง
                if(plan.windows==null) plan.windows=new List<Rect>();
                // [ต้นฉบับ L048] รองรับข้อมูลเก่าที่ไม่มีรายการประตู ด้วยการสร้างรายการว่าง
                if(plan.doors==null) plan.doors=new List<PlanDoorData>();
                // [ต้นฉบับ L049] ใช้แปลนที่โหลดเป็น draft และตั้ง width ตามแปลน; แปลงเป็นข้อความทศนิยมสองตำแหน่ง โดย InvariantCulture ใช้จุดเป็นตัวคั่นทศนิยม
                draft=plan; width=plan.width;widthText=width.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture);
                // [ต้นฉบับ L050] ใช้กรอบ crop ที่บันทึก ถ้าความกว้างกรอบมากกว่า 0; มิฉะนั้นใช้ทั้งภาพ
                imageCrop=plan.sourceCrop.width>0?plan.sourceCrop:new Rect(0,0,1,1);
                // [ต้นฉบับ L051] สร้างแมพจากแปลนด้วย Install; false หมายถึงไม่สั่งเลือกแมพนี้อัตโนมัติในขั้นตอนนี้
                Install(plan,false);
            // [ต้นฉบับ L052] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L053] จับ Exception ที่เกิดใน try แล้วเปลี่ยนเป็นข้อความสถานะ เพื่อแจ้งว่ากู้แปลนไม่ได้
            catch(Exception e) { status="Saved plan could not be restored: "+e.Message; }
        // [ต้นฉบับ L054] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L055] เมธอด static ตรวจ Plan แล้วคืน bool; เรียกได้โดยไม่ต้องมี instance ของ FloorPlanImport
        public static bool ValidPlan(Plan p)
        // [ต้นฉบับ L056] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L057] ปฏิเสธเมื่อไม่มี Plan, ขนาดเป็น NaN, กว้าง/ลึกนอก 3–30 เมตร, key ไม่ตรงรูปแบบ plan- ตามด้วยเลขฐานสิบหกตัวเล็ก 8 ตัว, ไม่มีรายการผนัง หรือจำนวนผนังนอก 1–300; || หมายถึงผิดข้อใดข้อหนึ่งก็คืน false
            if(p==null || float.IsNaN(p.width+p.depth) || p.width<3 || p.width>30 || p.depth<3 || p.depth>30 || string.IsNullOrEmpty(p.key) || !System.Text.RegularExpressions.Regex.IsMatch(p.key,"^plan-[0-9a-f]{8}$") || p.walls==null || p.walls.Count==0 || p.walls.Count>300) return false;
            // [ต้นฉบับ L058] ตรวจผนังทุกชิ้น: พิกัด/ขนาดต้องไม่เป็น NaN หรือ Infinity, ขนาดต้องบวก, กรอบต้องไม่เกินแปลน โดยเผื่อคลาดเคลื่อนขอบ .01 เมตร; ศูนย์แปลนอยู่กลางห้อง จึงใช้ขอบ ±ครึ่งขนาด
            foreach(var r in p.walls) if(float.IsNaN(r.x+r.y+r.width+r.height) || float.IsInfinity(r.x+r.y+r.width+r.height) || r.width<=0 || r.height<=0 || r.xMin< -p.width/2-.01f || r.xMax>p.width/2+.01f || r.yMin< -p.depth/2-.01f || r.yMax>p.depth/2+.01f) return false;
            // [ต้นฉบับ L059] ตรวจรายการหน้าต่างต่อเมื่อรายการไม่เป็น null
            if(p.windows!=null)
            // [ต้นฉบับ L060] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L061] หากมีหน้าต่างเกิน 100 รายการ ให้ไม่ผ่าน
                if(p.windows.Count>100) return false;
                // [ต้นฉบับ L062] ตรวจทุกหน้าต่างว่าพิกัดมีค่าจำกัด ขนาดบวก และอยู่ในขอบแปลน; ต่างจากผนังตรงที่ไม่เผื่อขอบ .01 เมตร
                foreach(var r in p.windows) if(float.IsNaN(r.x+r.y+r.width+r.height) || float.IsInfinity(r.x+r.y+r.width+r.height) || r.width<=0 || r.height<=0 || r.xMin< -p.width/2 || r.xMax>p.width/2 || r.yMin< -p.depth/2 || r.yMax>p.depth/2) return false;
            // [ต้นฉบับ L063] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L064] ตรวจประตูต่อเมื่อรายการไม่เป็น null
            if(p.doors!=null)
            // [ต้นฉบับ L065] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L066] จำกัดจำนวนประตูไม่เกิน 60 รายการ
                if(p.doors.Count>60) return false;
                // [ต้นฉบับ L067] วนอ่านข้อมูลประตูแต่ละรายการเป็นตัวแปร d
                foreach(var d in p.doors)
                // [ต้นฉบับ L068] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
                {
                    // [ต้นฉบับ L069] ถ้าออบเจ็กต์ประตูเป็น null ให้ไม่ผ่าน; หากมี ให้เก็บกรอบช่องเปิด d.opening ใน r
                    if(d==null) return false;var r=d.opening;
                    // [ต้นฉบับ L070] ตรวจค่าความกว้างทางผ่านที่เก็บไว้ ต้องไม่เป็น NaN/Infinity และอยู่ในช่วง 0–1.6; บรรทัดนี้ยอมให้ค่าดิบเป็น 0 และยังไม่ได้อธิบายว่าค่าใช้งานจริงใน PassageWidth คำนวณอย่างไร
                    if(float.IsNaN(d.passageWidth) || float.IsInfinity(d.passageWidth) || d.passageWidth<0 || d.passageWidth>1.6f) return false;
                    // [ต้นฉบับ L071] ตรวจกรอบช่องเปิดว่ามีค่าจำกัดและขนาดบวก, ความยาวช่องเปิด .4–4 เมตร และกรอบอยู่ในแปลน; ไม่ได้บังคับว่าประตูต้อง confirmed ในการตรวจนี้
                    if(float.IsNaN(r.x+r.y+r.width+r.height) || float.IsInfinity(r.x+r.y+r.width+r.height) || r.width<=0 || r.height<=0 || d.Length<.4f || d.Length>4 || r.xMin< -p.width/2 || r.xMax>p.width/2 || r.yMin< -p.depth/2 || r.yMax>p.depth/2) return false;
                // [ต้นฉบับ L072] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
                }
            // [ต้นฉบับ L073] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L074] ถ้าผ่านทุกเงื่อนไข ให้คืน true หมายถึงข้อมูลผ่านข้อกำหนดที่เมธอดนี้ตรวจ
            return true;
        // [ต้นฉบับ L075] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L076] ประกาศเมธอดรับรูป ความกว้างจริง เกณฑ์ความมืด และความยาวขั้นต่ำ แล้วคืน Plan
        public static Plan Detect(Texture2D texture,float metres,float cutoff,float minimum)
        // [ต้นฉบับ L077] ส่งงานวิเคราะห์ให้ FloorPlanDetector.Detect ด้วยพารามิเตอร์เดิม แล้วคืนผล; เป็นตัวกลาง ไม่ได้วิเคราะห์พิกเซลในบรรทัดนี้
        { return FloorPlanDetector.Detect(texture,metres,cutoff,minimum); }
        // [ต้นฉบับ L078] ประกาศเมธอดโหลดรูปจากพาธไฟล์ ซึ่งรับ path เป็น string และไม่มีค่าคืน
        public void LoadImageFile(string path)
        // [ต้นฉบับ L079] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L080] ตรวจว่ามีไฟล์และขนาดไม่เกิน 10×1024×1024 ไบต์; ถ้าไม่ผ่านโยน ArgumentException / || ทำให้กรณีไฟล์ไม่มีไม่ต้องตรวจความยาวไฟล์ต่อ
            if(!File.Exists(path) || new FileInfo(path).Length>10*1024*1024) throw new ArgumentException("Image missing or larger than 10 MB.");
            // [ต้นฉบับ L081] อ่านนามสกุลและเปลี่ยนเป็นตัวเล็ก จากนั้นยอมรับเฉพาะ .png, .jpg, .jpeg; && คือถ้าไม่ตรงทั้งสามแบบจึงปฏิเสธ
            string ext=Path.GetExtension(path).ToLowerInvariant(); if(ext!=".png" && ext!=".jpg" && ext!=".jpeg") throw new ArgumentException("Choose a PNG or JPG image.");
            // [ต้นฉบับ L082] สร้าง texture ชั่วคราว 2×2 แล้วโหลดไบต์รูป; หากถอดรหัสไม่ได้ หรือกว้าง/สูงเกิน 4096 พิกเซล ให้ Destroy texture แล้วโยนข้อผิดพลาด; 2×2 ไม่ใช่ขนาดรูปสุดท้าย
            var next=new Texture2D(2,2); if(!next.LoadImage(File.ReadAllBytes(path)) || next.width>4096 || next.height>4096) { Destroy(next); throw new ArgumentException("Invalid image or image larger than 4096 px."); }
            // [ต้นฉบับ L083] คอมเมนต์เดิมอธิบายว่าเก็บ texture เก่าไว้ เพราะ preview ของแมพก่อนหน้าอาจยังใช้รูปนั้นอยู่
            // Old map previews keep their texture while another image is being reviewed.
            // [ต้นฉบับ L084] ตั้งรูปใหม่, หา crop, ลงทะเบียนรูปใน ownedImages, ล้าง draft เก่า, จำพาธ และแจ้งให้ตั้งความกว้างจริงของบริเวณแปลนที่ crop ก่อนตรวจผนัง
            image=next; imageCrop=FloorPlanDetector.FindCrop(image); ownedImages.Add(next); draft=null; filePath=path; status="Image loaded. Set actual cropped PLAN width in metres, then Detect walls.";
        // [ต้นฉบับ L085] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L086] เมธอดช่วยสำหรับโหลดรูปและเปิดหน้าตรวจแก้ในคำสั่งเดียว; ถ้าโหลดโยนข้อผิดพลาด open=true จะยังไม่ถูกทำ
        public void ReviewImage(string path) { LoadImageFile(path); open=true; }
        // [ต้นฉบับ L087] ประกาศเมธอดวิเคราะห์รูปปัจจุบันและคืนแปลนฉบับร่าง
        public Plan PreviewCurrent()
        // [ต้นฉบับ L088] เรียก Detect ด้วยค่าปัจจุบัน, เก็บ draft/crop, ล้างจุดคลิกค้างและประตูที่เลือก, แสดงจำนวนผนัง/หน้าต่าง/ข้อเสนอประตู แล้วคืน draft; ตรวจใหม่จึงแทนที่การแก้ draft เดิม
        { draft=Detect(image,width,threshold,minWall);imageCrop=draft.sourceCrop;windowStart=null;doorStart=null;selectedDoor=-1;status=draft.walls.Count+" walls / "+draft.windows.Count+" windows / "+draft.doors.Count+" door suggestions. Check orange swing arcs before generating.";return draft; }
        // [ต้นฉบับ L089] ประกาศเมธอดตั้งความกว้างแปลนใหม่เป็นเมตรผ่านพารามิเตอร์ next
        public void SetPlanWidth(float next)
        // [ต้นฉบับ L090] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L091] หาอัตราส่วนลึกต่อกว้างจากบริเวณ crop ของภาพ; ถ้าไม่มีภาพให้ใช้สัดส่วน draft หรือ 1 เมื่อยังไม่มีข้อมูลทั้งคู่
            float aspect=image?image.height*imageCrop.height/(image.width*imageCrop.width):(draft!=null?draft.depth/draft.width:1);
            // [ต้นฉบับ L092] ตรวจความกว้างใหม่ว่าเป็นตัวเลขมีค่าจำกัดและอยู่ใน 3–30 เมตร พร้อมตรวจความลึก next×aspect ให้อยู่ช่วงเดียวกัน
            if(float.IsNaN(next) || float.IsInfinity(next) || next<3 || next>30 || next*aspect<3 || next*aspect>30)
                // [ต้นฉบับ L093] โยนข้อผิดพลาดถ้าความกว้างหรือความลึกไม่ผ่านเงื่อนไขบรรทัดก่อนหน้า
                throw new ArgumentException("Width and depth must both be 3-30 m. Enter the cropped plan width.");
            // [ต้นฉบับ L094] ถ้ามี draft แล้ว ต้องปรับข้อมูลเรขาคณิตใน draft ตามขนาดใหม่ด้วย
            if(draft!=null)
            // [ต้นฉบับ L095] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L096] คำนวณอัตราขยาย = ความกว้างใหม่ / ความกว้างเดิม เช่น 12/10 = 1.2
                float factor=next/draft.width;
                // [ต้นฉบับ L097] ตรวจความยาวช่องประตูหลังขยายทุกบานก่อนเริ่มแก้ข้อมูล; หากนอก .4–4 เมตร ให้หยุดและขอให้แก้หรือลบประตูนั้นก่อน
                if(draft.doors!=null) foreach(var door in draft.doors) if(door.Length*factor<.4f || door.Length*factor>4) throw new ArgumentException("Resizing would make a door smaller than 0.4 m or larger than 4 m. Remove or adjust that door first.");
                // [ต้นฉบับ L098] วนทุกผนังแล้วเขียน Rect ใหม่ที่ปรับตำแหน่งและขนาดด้วย ScaleRect; Rect เป็น value type จึงกำหนดกลับเข้ารายการ
                for(int i=0;i<draft.walls.Count;i++) draft.walls[i]=ScaleRect(draft.walls[i],factor);
                // [ต้นฉบับ L099] ถ้ามีรายการหน้าต่าง ให้ปรับ Rect ทุกหน้าต่างด้วยอัตราเดียวกัน
                if(draft.windows!=null) for(int i=0;i<draft.windows.Count;i++) draft.windows[i]=ScaleRect(draft.windows[i],factor);
                // [ต้นฉบับ L100] ถ้ามีประตู ให้ขยายกรอบ opening ของแต่ละประตู; บรรทัดนี้ไม่ได้คูณค่าดิบ passageWidth
                if(draft.doors!=null) foreach(var door in draft.doors) door.opening=ScaleRect(door.opening,factor);
                // [ต้นฉบับ L101] อัปเดตความกว้าง/ความลึกของ draft แล้วคำนวณ key ใหม่ เพราะเนื้อหาแปลนเปลี่ยน
                draft.width=next;draft.depth*=factor;FloorPlanDetector.UpdateKey(draft);
            // [ต้นฉบับ L102] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L103] อัปเดต width กับข้อความช่องกรอก และล้างจุดหน้าต่างที่กำลังคลิกค้าง
            width=next;widthText=width.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture);windowStart=null;
            // [ต้นฉบับ L104] แจ้งขนาดใหม่และบอกว่าขนาดเฟอร์นิเจอร์คงเดิม; การเปลี่ยน draft ต้องกด Generate จึงนำไปสร้างแมพ
            status="Plan resized to "+width.ToString("0.00")+" x "+(width*aspect).ToString("0.00")+" m. Furniture keeps its size. Generate to apply to the map.";
        // [ต้นฉบับ L105] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L106] เมธอดสั้นที่คืน Rect ใหม่ โดยคูณ x, y, width, height ด้วย factor เท่ากัน จึงขยายรอบจุดกำเนิดแปลน
        static Rect ScaleRect(Rect r,float factor) => new Rect(r.x*factor,r.y*factor,r.width*factor,r.height*factor);
        // [ต้นฉบับ L107] เมธอดสร้างแมพจาก Plan; persist=true เป็นค่าปริยาย หมายถึงบันทึกลงไฟล์ด้วยถ้าไม่ได้ส่งค่าอื่น
        public void Generate(Plan plan,bool persist=true)
        // [ต้นฉบับ L108] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L109] อนุญาตให้ Generate เมื่อเมนูหลักเปิดและข้อมูล Plan ผ่าน ValidPlan; หากไม่ผ่านให้หยุดด้วยข้อผิดพลาด
            if(!Flow.IsOpen || !ValidPlan(plan)) throw new ArgumentException("Review a valid plan from the main menu first.");
            // [ต้นฉบับ L110] เรียก Install ให้สร้างแมพและเลือกแมพใหม่ด้วย select=true
            Install(plan,true);
            // [ต้นฉบับ L111] ถ้า persist ให้ serialize Plan เป็น JSON แบบจัดย่อหน้าแล้วเขียน StorePath; หากมีภาพ ให้ encode เป็น PNG และบันทึก imported-plan.png / บันทึกข้อมูลแปลนและรูป ไม่ได้บันทึกโมเดลเป็นไฟล์ FBX
            if(persist) { File.WriteAllText(StorePath,JsonUtility.ToJson(plan,true)); if(image) File.WriteAllBytes(Path.Combine(Application.persistentDataPath,"imported-plan.png"),image.EncodeToPNG()); }
        // [ต้นฉบับ L112] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L113] เมธอดภายในที่นำ Plan ไปสร้าง GameObject จริง; select บอกว่าต้องเลือกแมพหลังติดตั้งหรือไม่
        void Install(Plan plan,bool select)
        // [ต้นฉบับ L114] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L115] อ่าน Room จากผู้เล่นมาเก็บใน room; ตัวแปร local นี้ไม่ได้ถูกใช้อีกภายใน Install เวอร์ชันนี้
            var room=Flow.Player.Room;
            // [ต้นฉบับ L116] ถ้ายังไม่มีวัสดุผนัง ให้สร้างวัสดุ Standard สำหรับผนังสีอ่อนและพื้นสีน้ำตาล; เก็บ reference ไว้ใช้ซ้ำ
            if(!wallMaterial) { wallMaterial=new Material(Shader.Find("Standard")); wallMaterial.color=new Color(.82f,.82f,.77f); floorMaterial=new Material(Shader.Find("Standard")); floorMaterial.color=new Color(.49f,.43f,.34f); }
            // [ต้นฉบับ L117] สร้าง GameObject แม่ชื่อ Imported floor plan และวางใต้ Flow.Interior; false ของ SetParent คือไม่รักษา world transform เดิม
            var root=new GameObject("Imported floor plan"); root.transform.SetParent(Flow.Interior.transform,false);
            // [ต้นฉบับ L118] เพิ่ม SandboxMap และตั้ง key/ชื่อ/คำอธิบาย, เก็บ HalfSize เป็นครึ่งความกว้างกับครึ่งความลึกเพื่อใช้อ้างอิงขอบ, กำหนดรูป preview
            var map=root.AddComponent<SandboxMap>(); map.Id=plan.key; map.Title="Imported Plan"; map.Description=plan.width.ToString("0.0")+" x "+plan.depth.ToString("0.0")+" m / image draft"; map.HalfSize=new Vector2(plan.width/2,plan.depth/2); map.Preview=image;
            // [ต้นฉบับ L119] สร้าง GameObject ลูกไว้รวมเฟอร์นิเจอร์ของแมพนี้ แยกจากโครงสร้างพื้นและผนัง
            map.Furniture=new GameObject("Imported plan furniture").transform; map.Furniture.SetParent(root.transform,false);
            // [ต้นฉบับ L120] สร้างพื้นกว้างและลึกตามแปลน หนา .2 เมตร มีจุดกลางที่ y=-.1 จึงให้ผิวบนอยู่ y=0; false คือไม่เพิ่ม RoomObstacle ผ่าน Make แต่ Collider ยังเปิดอยู่
            Make(root,"Floor",new Vector3(0,-.1f,0),new Vector3(plan.width,.2f,plan.depth),floorMaterial,false);
            // [ต้นฉบับ L121] สร้างผนังทุก Rect: x,z จากจุดกลางกรอบแปลน, จุดกลางสูง 1.4 และสูง 2.8 เมตร จึงเริ่มที่พื้น y=0; Rect.y กลายเป็นแกน Z ในโลก 3D และ true ให้เพิ่ม RoomObstacle
            foreach(var r in plan.walls) Make(root,"Detected wall",new Vector3(r.center.x,1.4f,r.center.y),new Vector3(r.width,2.8f,r.height),wallMaterial,true);
            // [ต้นฉบับ L122] เข้าส่วนสร้างหน้าต่างเมื่อมีรายการและมีสมาชิกอย่างน้อยหนึ่งชิ้น
            if(plan.windows!=null && plan.windows.Count>0)
            // [ต้นฉบับ L123] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L124] สร้างวัสดุหน้าต่างเฉพาะเมื่อยังไม่มี frameMaterial
                if(!frameMaterial)
                // [ต้นฉบับ L125] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
                {
                    // [ต้นฉบับ L126] สร้างวัสดุกรอบหน้าต่างด้วย Standard shader และตั้งสีเทาเข้ม
                    frameMaterial=new Material(Shader.Find("Standard")); frameMaterial.color=new Color(.12f,.15f,.17f);
                    // [ต้นฉบับ L127] สร้างวัสดุกระจกสีฟ้าอ่อน โดย alpha .25 เป็นค่าความโปร่งใสที่นำไปใช้กับโหมดโปร่งใสต่อไป
                    glassMaterial=new Material(Shader.Find("Standard")); glassMaterial.color=new Color(.55f,.82f,.9f,.25f);
                    // [ต้นฉบับ L128] ตั้งโหมด Standard เป็น Transparent ด้วย _Mode=3 และตั้งตัวคูณสีต้นทางเป็น One สำหรับการผสมสี
                    glassMaterial.SetFloat("_Mode",3); glassMaterial.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.One);
                    // [ต้นฉบับ L129] ตั้งตัวคูณสีฉากด้านหลังเป็น OneMinusSrcAlpha เพื่อผสมผ่านความโปร่งใสของกระจก
                    glassMaterial.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    // [ต้นฉบับ L130] ปิดการเขียน depth, เปิด keyword สำหรับ premultiplied alpha และกำหนดคิววาด 3000 ซึ่งเป็นกลุ่มวัตถุโปร่งใส
                    glassMaterial.SetInt("_ZWrite",0); glassMaterial.EnableKeyword("_ALPHAPREMULTIPLY_ON"); glassMaterial.renderQueue=3000;
                // [ต้นฉบับ L131] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
                }
                // [ต้นฉบับ L132] ส่งแต่ละกรอบหน้าต่างไปให้ FloorPlanWindows.Build สร้างชิ้นส่วน โดยใช้วัสดุผนัง กรอบ และกระจก
                foreach(var r in plan.windows) FloorPlanWindows.Build(root,r,wallMaterial,frameMaterial,glassMaterial);
            // [ต้นฉบับ L133] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L134] ส่งรายการผนังให้ PlanWalkBoundary.Build สร้างข้อมูลขอบเขตเดิน แล้วเก็บไว้ในแมพ; อัลกอริทึมขอบเขตจริงอยู่ในคลาสนั้น
            map.WalkBoundary=PlanWalkBoundary.Build(plan.walls);
            // [ต้นฉบับ L135] สร้างประตูเฉพาะรายการที่ผู้ใช้ยืนยันแล้ว (confirmed=true); ส่ง root, ข้อมูลประตู, วัสดุ และผู้เล่นให้ PlanDoor.Build
            if(plan.doors!=null) foreach(var door in plan.doors) if(door.confirmed) PlanDoor.Build(root,door,floorMaterial,wallMaterial,Flow.Player);
            // [ต้นฉบับ L136] พยายามหาจุดเกิดผู้เล่นด้วย TrySpawn; bool found บอกสำเร็จหรือไม่ และ out safeSpawn รับตำแหน่งผลลัพธ์
            bool found=PlanWalkBoundary.TrySpawn(plan,map.WalkBoundary,out var safeSpawn);
            // [ต้นฉบับ L137] เก็บตำแหน่งที่ได้เป็น Spawn ของแมพ
            map.Spawn=safeSpawn;
            // [ต้นฉบับ L138] หากหาจุดเกิดไม่ได้ ให้ทำลาย root ที่เพิ่งสร้างและโยนข้อผิดพลาด ก่อนนำแมพนี้เข้ารายการ
            if(!found) { Destroy(root); throw new ArgumentException("No safe player spawn found. Adjust detection."); }
            // [ต้นฉบับ L139] ปิด root ใหม่ไว้ก่อน เพื่อให้ระบบเลือกแมพเป็นผู้กำหนดว่าแมพใดแสดง
            root.SetActive(false);
            // [ต้นฉบับ L140] คัดลอกรายการแมพเป็น List ที่แก้สมาชิกได้ แล้วหา index แมพนำเข้าเดิมจาก Id ที่ขึ้นต้น plan-; หาไม่พบได้ -1
            var list=new List<SandboxMap>(Flow.Maps); int index=list.FindIndex(m=>m.Id.StartsWith("plan-"));
            // [ต้นฉบับ L141] ถ้ามีแมพนำเข้าเดิม ให้เข้าส่วนแทนที่แมพนั้น
            if(index>=0)
            // [ต้นฉบับ L142] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L143] คอมเมนต์เดิมระบุเจตนาว่าจะไม่ทิ้งการจัดวางที่ผู้ใช้แก้ไว้โดยเงียบ ๆ
                // Refuse to silently discard a layout the player has already edited.
                // [ต้นฉบับ L144] ถ้ากำลังสร้างและเลือกแมพใหม่ แต่แมพเดิมยังมีลูกใน Furniture ให้ทำลาย root ใหม่และแจ้งให้จัดการของเดิมก่อน; เป็นการตรวจ childCount ไม่ใช่การตรวจว่าไฟล์เซฟมีอยู่หรือไม่
                if(select && list[index].Furniture.childCount>0) { Destroy(root); throw new InvalidOperationException("Imported map contains furniture. Save it, then remove those pieces before replacing the plan."); }
                // [ต้นฉบับ L145] ปิดแมพเดิม, สั่ง Destroy แมพเดิม และแทนช่องใน list ด้วยแมพใหม่; Destroy ทำงานตามวงจรของ Unity ส่วน SetActive(false) ซ่อนทันที
                list[index].gameObject.SetActive(false); Destroy(list[index].gameObject); list[index]=map;
            // [ต้นฉบับ L146] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L147] ถ้าไม่มีแมพนำเข้าเดิม ให้ใช้ index ท้ายรายการแล้วเพิ่มแมพใหม่เข้าไป
            else { index=list.Count; list.Add(map); }
            // [ต้นฉบับ L148] แปลง List กลับเป็นอาร์เรย์และส่งคืนให้ Flow.Maps
            Flow.Maps=list.ToArray();
            // [ต้นฉบับ L149] ถ้า select=true ให้สั่ง Flow เลือกแมพที่เพิ่งใส่; false ใช้ตอนกู้ข้อมูลโดยไม่เปลี่ยนการเลือกตรงนี้
            if(select) Flow.SelectMap(index);
            // [ต้นฉบับ L150] คอมเมนต์เดิมบอกว่าหน้าการ์ด Desktop/VR อ่านอาร์เรย์ Maps ที่อัปเดตแล้ว จึงไม่ต้องสร้างการ์ดในเมธอดนี้
            // The shared desktop/VR card screen reads the updated Maps array.
        // [ต้นฉบับ L151] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L152] ประกาศตัวช่วยสร้างชิ้นส่วน โดยรับแม่ ชื่อ ตำแหน่ง ขนาด วัสดุ และสถานะว่าจะเป็น RoomObstacle หรือไม่
        static void Make(GameObject root,string name,Vector3 pos,Vector3 size,Material mat,bool obstacle)
        // [ต้นฉบับ L153] ให้ FurnitureCatalog.Part สร้างชิ้นส่วน, เปิด Collider เพื่อให้ตรวจชน/ยิง ray ได้ และเพิ่ม RoomObstacle เมื่อ obstacle=true
        { var go=FurnitureCatalog.Part(root,name,pos,size,mat); go.GetComponent<Collider>().enabled=true; if(obstacle) go.AddComponent<RoomObstacle>(); }
        // [ต้นฉบับ L154] ประกาศเมธอดอ่านรายการไฟล์และโฟลเดอร์จาก folder ปัจจุบัน
        void ReadFolder()
        // [ต้นฉบับ L155] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L156] อ่านโฟลเดอร์ลูกลง directories และเตรียม List สำหรับเก็บพาธรูปที่ยอมรับ
            directories=Directory.GetDirectories(folder); var result=new List<string>();
            // [ต้นฉบับ L157] อ่านไฟล์ในโฟลเดอร์ทีละรายการ แล้วเก็บเฉพาะ PNG/JPG/JPEG โดยเทียบนามสกุลแบบตัวเล็ก
            foreach(var file in Directory.GetFiles(folder)) { string ext=Path.GetExtension(file).ToLowerInvariant(); if(ext==".png" || ext==".jpg" || ext==".jpeg") result.Add(file); }
            // [ต้นฉบับ L158] แปลงผลรายการไฟล์เป็นอาร์เรย์ files สำหรับวาดในหน้าต่างเลือกไฟล์
            files=result.ToArray();
        // [ต้นฉบับ L159] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L160] Unity เรียก OnGUI เพื่อวาดและจัดการ event ของหน้าจอแบบ immediate mode; อาจเรียกหลายครั้งต่อเฟรมสำหรับ event ต่างกัน
        void OnGUI()
        // [ต้นฉบับ L161] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L162] เริ่มขอบเขตวาดผ่าน DesktopGUI ของโปรเจกต์; using var ทำให้ scope ที่คืนมาถูก Dispose เมื่อออกจากเมธอด แม้ออกด้วย return
            using var screen=DesktopGUI.Begin(this);
            // [ต้นฉบับ L163] ถ้าเมนูหลักไม่ได้เปิด ให้ออก ไม่วาดหน้า Import ในรอบนี้
            if(!Flow.IsOpen) return;
            // [ต้นฉบับ L164] ถ้าสถานะหน้า Import ปิดอยู่ ให้ออกเช่นกัน
            if(!open) return;
            // [ต้นฉบับ L165] ตั้งลำดับชั้น GUI เป็น -10 สำหรับหน้าต่างนี้; ค่าติดลบใช้ลำดับวาดด้านหน้าในระบบ GUI
            GUI.depth=-10;
            // [ต้นฉบับ L166] จำ matrix เดิม, หาอัตราย่อจากพื้นที่อ้างอิง 1100×760 โดยเลือกด้านที่จำกัดกว่า, แล้วตั้ง matrix ให้สเกลพิกัด UI ตามขนาดหน้าจอ
            var old=GUI.matrix; float scale=Mathf.Min(Screen.width/1100f,Screen.height/760f); GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            // [ต้นฉบับ L167] จำสีเดิม, ตั้งสีพื้นเข้ม, วาด texture สีขาวให้ถูกย้อมเป็นสีพื้นในกรอบที่กำหนด แล้วคืนสีเดิม
            var backdrop=GUI.color; GUI.color=new Color(.09f,.13f,.14f); GUI.DrawTexture(new Rect(20,65,1060,675),Texture2D.whiteTexture); GUI.color=backdrop;
            // [ต้นฉบับ L168] วาดกรอบหน้าต่างและชื่อ IMPORT FLOOR PLAN; Rect ระบุ x,y,width,height ในพิกัด UI ก่อนสเกล
            GUI.Box(new Rect(20,65,1060,675),"IMPORT FLOOR PLAN / orthogonal dark wall lines");
            // [ต้นฉบับ L169] วาดช่องข้อความพาธรูปและเก็บข้อความที่ผู้ใช้แก้กลับใน filePath
            filePath=GUI.TextField(new Rect(40,100,750,28),filePath);
            // [ต้นฉบับ L170] ปุ่ม Load path เรียก LoadImageFile เมื่อกด โดยส่งเป็น lambda ()=>... ให้ Attempt ดักข้อผิดพลาด
            if(GUI.Button(new Rect(800,100,110,28),"Load path")) Attempt(()=>LoadImageFile(filePath));
            // [ต้นฉบับ L171] ปุ่ม Browse images อ่านโฟลเดอร์ก่อนแล้วเปิด browse; ถ้าอ่านล้มเหลว Attempt รับข้อผิดพลาดและไม่ถึงคำสั่ง browse=true
            if(GUI.Button(new Rect(920,100,130,28),"Browse images")) Attempt(()=>{ReadFolder();browse=true;});
            // [ต้นฉบับ L172] ถ้ามีรูป ให้วาดเฉพาะ imageCrop ลงกรอบ preview 650×440 ที่ตำแหน่ง (40,150)
            if(image) GUI.DrawTextureWithTexCoords(new Rect(40,150,650,440),image,imageCrop);
            // [ต้นฉบับ L173] ถ้ามี draft ให้วนกรอบผนังทั้งหมดเพื่อวาดทับบนรูป
            if(draft!=null) foreach(var r in draft.walls)
            // [ต้นฉบับ L174] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L175] เก็บสี GUI เดิมแล้วตั้งสีแดงอมส้มโปร่งแสงสำหรับพื้นที่ผนังที่ตรวจพบ
                Color before=GUI.color; GUI.color=new Color(1,.15f,.05f,.6f);
                // [ต้นฉบับ L176] แปลง Rect ผนังจากเมตรเป็นพิกัด preview: เลื่อนจุดกำเนิดกลางแปลนไปขอบภาพ, หารด้วยขนาดแปลน, คูณ 650/440 และกลับแกน Y เพราะ UI ลงล่าง; วาดสูงอย่างน้อย 2 แล้วคืนสีเดิม
                GUI.DrawTexture(new Rect(40+(r.x+draft.width/2)/draft.width*650,150+(1-(r.y+r.height+draft.depth/2)/draft.depth)*440,r.width/draft.width*650,Mathf.Max(2,r.height/draft.depth*440)),Texture2D.whiteTexture); GUI.color=before;
            // [ต้นฉบับ L177] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L178] ถ้ามี draft และรายการหน้าต่าง ให้วนวาดหน้าต่างทั้งหมด
            if(draft!=null && draft.windows!=null) foreach(var r in draft.windows)
            // [ต้นฉบับ L179] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L180] ใช้สีฟ้าอมเขียววาดกรอบหน้าต่างผ่าน PreviewRect แล้วคืนสี GUI เดิม
                var before=GUI.color; GUI.color=new Color(0,.85f,1,.85f); GUI.DrawTexture(PreviewRect(r),Texture2D.whiteTexture); GUI.color=before;
            // [ต้นฉบับ L181] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L182] แสดงและรับคำสั่งตัวแก้หน้าต่างเมื่อมี draft และไม่ได้เปิดหน้าต่างเลือกไฟล์
            if(draft!=null && !browse) WindowEditor();
            // [ต้นฉบับ L183] แสดงและรับคำสั่งตัวแก้ประตูภายใต้เงื่อนไขเดียวกัน
            if(draft!=null && !browse) DoorEditor();
            // [ต้นฉบับ L184] วาดข้อความกำกับว่าช่องถัดไปคือความกว้างจริงของบริเวณแปลนที่ crop หน่วยเมตร
            GUI.Label(new Rect(720,150,320,25),"Cropped PLAN width (metres)");
            // [ต้นฉบับ L185] วาดช่องกรอก widthText และเก็บข้อความที่ผู้ใช้พิมพ์
            widthText=GUI.TextField(new Rect(720,178,110,27),widthText);
            // [ต้นฉบับ L186] เมื่อกด Apply ให้เริ่ม lambda หลายคำสั่งภายใต้ Attempt เพื่อดักข้อผิดพลาด
            if(GUI.Button(new Rect(838,178,62,27),"Apply")) Attempt(()=>{
                // [ต้นฉบับ L187] พยายามอ่าน widthText เป็น float ด้วยวัฒนธรรมตัวเลขคงที่; out typed รับตัวเลขเมื่อสำเร็จ และถ้าอ่านไม่ได้ให้แจ้งรูปแบบตัวอย่าง 12.50
                if(!float.TryParse(widthText,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out float typed)) throw new ArgumentException("Enter a width such as 12.50 metres.");
                // [ต้นฉบับ L188] ส่งตัวเลขที่อ่านได้ให้ SetPlanWidth เพื่อตรวจขอบเขตและปรับ draft
                SetPlanWidth(typed);
            // [ต้นฉบับ L189] ปิดบล็อก lambda และปิดการเรียก Attempt ของปุ่ม Apply
            });
            // [ต้นฉบับ L190] ปุ่ม -10% ตั้งความกว้างเป็น 90% ของปัจจุบัน โดยยังผ่านข้อกำหนด SetPlanWidth
            if(GUI.Button(new Rect(908,178,59,27),"-10%")) Attempt(()=>SetPlanWidth(width*.9f));
            // [ต้นฉบับ L191] ปุ่ม +10% ตั้งความกว้างเป็น 110% ของปัจจุบัน
            if(GUI.Button(new Rect(975,178,59,27),"+10%")) Attempt(()=>SetPlanWidth(width*1.1f));
            // [ต้นฉบับ L192] คำนวณสัดส่วนสูง/กว้างของบริเวณ crop เพื่อแสดงขนาด; ถ้าไม่มีรูปใช้ 1
            float aspect=image?image.height*imageCrop.height/(image.width*imageCrop.width):1;
            // [ต้นฉบับ L193] แสดงความกว้าง×ความลึก และพื้นที่กรอบแปลน width²×aspect; footprint นี้เป็นพื้นที่สี่เหลี่ยมกรอบรวม ไม่ใช่ผลรวมพื้นที่ใช้สอยจริงทุกห้อง
            GUI.Label(new Rect(720,209,320,35),width.ToString("0.00")+" x "+(width*aspect).ToString("0.00")+" m | footprint "+(width*width*aspect).ToString("0.0")+" m2");
            // [ต้นฉบับ L194] แสดงชื่อเกณฑ์ความมืดพร้อมค่าทศนิยมสองตำแหน่ง
            GUI.Label(new Rect(720,250,320,30),"Dark-pixel threshold: "+threshold.ToString("0.00"));
            // [ต้นฉบับ L195] สไลเดอร์ threshold อยู่ใน .05–.75; ถ้าค่าเปลี่ยนให้ล้าง draft เพื่อบังคับตรวจใหม่ เพราะผลเดิมมาจากเกณฑ์เก่า
            float value=GUI.HorizontalSlider(new Rect(720,285,310,25),threshold,.05f,.75f); if(value!=threshold) { threshold=value;draft=null; }
            // [ต้นฉบับ L196] แสดงความยาวผนังขั้นต่ำหน่วยเมตร
            GUI.Label(new Rect(720,325,320,30),"Minimum wall length: "+minWall.ToString("0.00")+" m");
            // [ต้นฉบับ L197] สไลเดอร์ความยาวขั้นต่ำอยู่ใน .3–2 เมตร; เมื่อเปลี่ยนก็ล้าง draft เช่นกัน
            value=GUI.HorizontalSlider(new Rect(720,360,310,25),minWall,.3f,2); if(value!=minWall) { minWall=value;draft=null; }
            // [ต้นฉบับ L198] ปุ่ม DETECT เรียก PreviewCurrent ซึ่งวิเคราะห์และเตรียมภาพทับแสดงผล
            if(GUI.Button(new Rect(720,405,310,40),"1. DETECT / PREVIEW WALLS")) Attempt(()=>PreviewCurrent());
            // [ต้นฉบับ L199] เปิดปุ่มต่อไปได้เฉพาะเมื่อ draft ไม่เป็น null
            GUI.enabled=draft!=null;
            // [ต้นฉบับ L200] ปุ่ม GENERATE เรียก Generate(draft) แล้วปิดหน้า Import เมื่อสร้างสำเร็จ; ถ้ามี exception จะไม่ถึง open=false
            if(GUI.Button(new Rect(720,462,310,45),"2. GENERATE MAP")) Attempt(()=>{Generate(draft);open=false;});
            // [ต้นฉบับ L201] คืน GUI.enabled=true เพื่อให้ตัวควบคุมถัดไปใช้งานได้ตามปกติ
            GUI.enabled=true;
            // [ต้นฉบับ L202] แสดงคำอธิบายสีประตูและขั้นตอนปรับบานพับ ทิศเปิด ความกว้าง แล้วกดยืนยัน; \n ในข้อความขึ้นบรรทัดใหม่
            GUI.Label(new Rect(720,530,320,58),"ORANGE suggestion / GREEN accepted\nSet hinge, swing and door width, then Accept.\nExtra opening width is filled with wall.");
            // [ต้นฉบับ L203] แสดง status ซึ่งอาจเป็นคำแนะนำ ผลทำงาน หรือข้อความข้อผิดพลาดล่าสุด
            GUI.Label(new Rect(40,688,840,45),status);
            // [ต้นฉบับ L204] ปุ่ม CLOSE เปลี่ยน open=false เพื่อปิดหน้า Import
            if(GUI.Button(new Rect(900,680,150,35),"CLOSE")) open=false;
            // [ต้นฉบับ L205] ถ้า browse=true ให้วาดหน้าต่างเลือกไฟล์ซ้อนขึ้นมา
            if(browse)
            // [ต้นฉบับ L206] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L207] วาดกรอบเลือกภาพและช่องกรอกพาธ folder
                GUI.Box(new Rect(35,140,1025,535),"Choose image"); folder=GUI.TextField(new Rect(55,175,800,28),folder);
                // [ต้นฉบับ L208] ปุ่ม Go เรียก ReadFolder เพื่ออ่านพาธที่กรอก โดย Attempt รับข้อผิดพลาด
                if(GUI.Button(new Rect(870,175,80,28),"Go")) Attempt(ReadFolder);
                // [ต้นฉบับ L209] ปุ่ม Up เปลี่ยนไปโฟลเดอร์แม่แล้วอ่านใหม่; ?. อ่าน FullName เฉพาะเมื่อมี parent และ ?? ใช้ folder เดิมเมื่อ parent เป็น null
                if(GUI.Button(new Rect(960,175,80,28),"Up")) Attempt(()=>{folder=Directory.GetParent(folder)?.FullName??folder;ReadFolder();});
                // [ต้นฉบับ L210] เริ่มพื้นที่เลื่อนรายการ เก็บ scroll ที่เปลี่ยน และกำหนดความสูงเนื้อหา 32 ต่อแถว; row เริ่มที่ 0 สำหรับวางรายการตามลำดับ
                scroll=GUI.BeginScrollView(new Rect(55,220,980,390),scroll,new Rect(0,0,940,(directories.Length+files.Length)*32)); int row=0;
                // [ต้นฉบับ L211] วาดปุ่มโฟลเดอร์ทีละแถวโดย row++ เพิ่มแถว; เมื่อกดให้ตั้ง folder แล้วอ่านใหม่ จากนั้น break เพื่อหยุดลูปที่กำลังใช้รายการเดิม
                foreach(string dir in directories) { if(GUI.Button(new Rect(0,row++*32,920,30),"[Folder] "+Path.GetFileName(dir))) { string chosen=dir;Attempt(()=>{folder=chosen;ReadFolder();});break; } }
                // [ต้นฉบับ L212] วาดปุ่มชื่อไฟล์ทีละแถว; เมื่อกดให้โหลดรูปและปิด browse ถ้าสำเร็จ แล้วหยุดลูป
                foreach(string file in files) { if(GUI.Button(new Rect(0,row++*32,920,30),Path.GetFileName(file))) { string chosen=file;Attempt(()=>{LoadImageFile(chosen);browse=false;});break; } }
                // [ต้นฉบับ L213] จบพื้นที่เลื่อน และปุ่ม Back ปิดเฉพาะหน้าต่าง browse
                GUI.EndScrollView(); if(GUI.Button(new Rect(880,625,150,30),"Back")) browse=false;
            // [ต้นฉบับ L214] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L215] คืน matrix ที่จำไว้ และตั้ง GUI.depth กลับ 0 เพื่อจบการวาดหน้าต่างนี้
            GUI.matrix=old; GUI.depth=0;
        // [ต้นฉบับ L216] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L217] ตัวช่วยรับ Action (ชุดคำสั่งที่ไม่มีค่าคืน) แล้วรันใน try; ถ้าล้มเหลวเก็บข้อความ e.Message ใน status เพื่อแสดงบน UI
        void Attempt(Action action) { try { action(); } catch(Exception e) { status=e.Message; } }
        // [ต้นฉบับ L218] แปลงกรอบจากเมตรเป็นพิกัด preview; กลับแกน Y และกำหนดความกว้าง/สูงอย่างน้อย 3 หน่วย UI เพื่อให้กรอบเล็กมองเห็นได้ / ขนาดที่ขยายนี้เป็นเพียงภาพแสดงผล
        Rect PreviewRect(Rect r) => new Rect(40+(r.x+draft.width/2)/draft.width*650,150+(1-(r.y+r.height+draft.depth/2)/draft.depth)*440,Mathf.Max(3,r.width/draft.width*650),Mathf.Max(3,r.height/draft.depth*440));
        // [ต้นฉบับ L219] เมธอดวาดและรับการแก้หน้าต่างบนภาพแปลนด้วยการคลิกสองจุด
        void WindowEditor()
        // [ต้นฉบับ L220] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L221] วาดสวิตช์แก้หน้าต่าง โดย next รับสถานะใหม่จาก UI
            bool next=GUI.Toggle(new Rect(40,590,220,24),editWindows,"EDIT WINDOWS (2 clicks)");
            // [ต้นฉบับ L222] ถ้าสวิตช์เปลี่ยน ให้บันทึกสถานะและล้างจุดค้าง; เมื่อเปิดแก้หน้าต่างจะปิดแก้ประตูและล้างจุดประตู เพื่อไม่ให้สองโหมดรับคลิกพร้อมกัน
            if(next!=editWindows) { editWindows=next;windowStart=null;if(next) { editDoors=false;doorStart=null; } }
            // [ต้นฉบับ L223] ปุ่ม Clear windows ลบรายการหน้าต่างทั้งหมดใน draft, ล้างจุดคลิกค้าง แล้วอัปเดต key
            if(GUI.Button(new Rect(270,590,160,24),"Clear windows")) { draft.windows.Clear();windowStart=null;FloorPlanDetector.UpdateKey(draft); }
            // [ต้นฉบับ L224] ปุ่ม Cancel pending point ยกเลิกจุดหน้าต่างที่คลิกครั้งแรก โดยไม่ลบหน้าต่างที่สร้างไว้
            if(GUI.Button(new Rect(440,590,245,24),"Cancel pending point")) windowStart=null;
            // [ต้นฉบับ L225] ถ้ามีจุดหน้าต่างครั้งแรกแล้ว ให้วาดเครื่องหมายให้ผู้ใช้เห็น
            if(windowStart.HasValue)
            // [ต้นฉบับ L226] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L227] อ่านพิกัดจาก nullable .Value, จำสีเดิม และตั้งสีฟ้า
                Vector2 p=windowStart.Value; var before=GUI.color; GUI.color=Color.cyan;
                // [ต้นฉบับ L228] วาดสี่เหลี่ยม 8×8 โดยให้จุดคลิกอยู่ตรงกลาง แล้วคืนสีเดิม
                GUI.DrawTexture(new Rect(p.x-4,p.y-4,8,8),Texture2D.whiteTexture);GUI.color=before;
            // [ต้นฉบับ L229] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L230] อ่าน event UI ปัจจุบัน เช่น การกดเมาส์และตำแหน่งคลิก
            var e=Event.current;
            // [ต้นฉบับ L231] ออกทันทีถ้าไม่ได้อยู่โหมดหน้าต่าง, event ไม่ใช่ MouseDown หรือคลิกนอกพื้นที่ preview
            if(!editWindows || e.type!=EventType.MouseDown || !new Rect(40,150,650,440).Contains(e.mousePosition)) return;
            // [ต้นฉบับ L232] แยกกรณีคลิกขวา (button=1) เพื่อใช้ลบหน้าต่าง
            if(e.button==1)
            // [ต้นฉบับ L233] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L234] ไล่รายการหน้าต่างจากท้ายมาหน้า, ขยายกรอบรับคลิกด้านละ 5 หน่วย UI, ลบรายการแรกที่โดนคลิกแล้วอัปเดต key และหยุด; ไล่ย้อนช่วยจัดการการลบจากรายการ
                for(int i=draft.windows.Count-1;i>=0;i--) { var hit=PreviewRect(draft.windows[i]);hit.xMin-=5;hit.xMax+=5;hit.yMin-=5;hit.yMax+=5;if(hit.Contains(e.mousePosition)) { draft.windows.RemoveAt(i);FloorPlanDetector.UpdateKey(draft);break; } }
                // [ต้นฉบับ L235] ล้างจุดค้าง, ใช้ e.Use() ทำเครื่องหมายว่า event นี้ถูกจัดการแล้ว และจบเมธอด
                windowStart=null;e.Use();return;
            // [ต้นฉบับ L236] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L237] ถ้าไม่ใช่คลิกซ้าย (button=0) ให้เลิกทำงาน เช่น กรณีคลิกปุ่มกลาง
            if(e.button!=0) return;
            // [ต้นฉบับ L238] คลิกซ้ายครั้งแรก: จำตำแหน่งและแจ้งให้คลิกอีกปลาย พร้อมบอกว่าคลิกขวาลบและ Detect ใหม่จะรีเซ็ตการแก้
            if(!windowStart.HasValue) { windowStart=e.mousePosition; status="Click the other end of the window. Right-click cyan to remove. Detect resets edits."; }
            // [ต้นฉบับ L239] กรณีมีจุดแรกแล้ว ให้จัดการเป็นการคลิกปลายที่สอง
            else
            // [ต้นฉบับ L240] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L241] แปลงพิกัดคลิกสองจุดจาก UI เป็นเมตรในแปลนด้วย ToPlan แล้วล้างจุดค้าง
                Vector2 a=ToPlan(windowStart.Value),b=ToPlan(e.mousePosition);windowStart=null;
                // [ต้นฉบับ L242] เปรียบเทียบระยะเปลี่ยนแนว X กับ Y เพื่อเลือกหน้าต่างแนวนอนหรือแนวตั้ง; ถ้าเท่ากันเลือกแนวนอน
                bool horizontal=Mathf.Abs(b.x-a.x)>=Mathf.Abs(b.y-a.y);
                // [ต้นฉบับ L243] เลือกความยาวตามแกนหลักที่เพิ่งตัดสิน โดยใช้ค่าสัมบูรณ์เพื่อให้ความยาวเป็นบวก
                float length=horizontal?Mathf.Abs(b.x-a.x):Mathf.Abs(b.y-a.y);
                // [ต้นฉบับ L244] เพิ่มได้เมื่อยาวอย่างน้อย .2 เมตร และยังมีหน้าต่างน้อยกว่า 100 ชิ้น
                if(length>=.2f && draft.windows.Count<100)
                // [ต้นฉบับ L245] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
                {
                    // [ต้นฉบับ L246] สร้าง Rect หน้าต่างหนา .12 เมตรตามแกนรอง และยาวตามปลายสองจุด; ใช้ Min หาจุดเริ่ม ใช้ Clamp จำกัดศูนย์แนวรองให้กรอบไม่ล้นขอบแปลน
                    Rect r=horizontal?new Rect(Mathf.Min(a.x,b.x),Mathf.Clamp(a.y,-draft.depth/2+.06f,draft.depth/2-.06f)-.06f,length,.12f):new Rect(Mathf.Clamp(a.x,-draft.width/2+.06f,draft.width/2-.06f)-.06f,Mathf.Min(a.y,b.y),.12f,length);
                    // [ต้นฉบับ L247] ตรวจว่ากรอบใหม่ทับผนังใดหรือไม่ ถ้าพบตั้ง overlap=true แล้วหยุดค้นผนัง
                    bool overlap=false;foreach(var wall in draft.walls) if(wall.Overlaps(r)) { overlap=true;break; }
                    // [ต้นฉบับ L248] ตรวจเพิ่มว่าทับช่องเปิดของประตูที่ยืนยันแล้วหรือไม่; ประตูที่ยังไม่ยืนยันไม่ถูกนำมาปิดกั้นในบรรทัดนี้
                    if(draft.doors!=null) foreach(var door in draft.doors) if(door.confirmed && door.opening.Overlaps(r)) overlap=true;
                    // [ต้นฉบับ L249] ถ้าทับ ให้แสดงคำแนะนำเลือกช่องว่าง; ข้อความพูดถึงผนัง แม้ overlap อาจมาจากประตูในบรรทัดก่อนหน้า
                    if(overlap) status="Window overlaps a red wall. Select endpoints inside the empty opening.";
                    // [ต้นฉบับ L250] ถ้าไม่ทับ ให้เพิ่ม Rect หน้าต่าง, อัปเดต key และแจ้งว่าตอน Generate จะสร้างกรอบ กระจก และผนังใต้หน้าต่าง
                    else { draft.windows.Add(r);FloorPlanDetector.UpdateKey(draft);status="Window added. Cyan windows generate frames, glass and sill walls."; }
                // [ต้นฉบับ L251] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
                }
            // [ต้นฉบับ L252] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L253] ทำเครื่องหมายว่าใช้ event คลิกนี้แล้ว เพื่อไม่ให้ส่วนอื่นรับต่อโดยไม่ตั้งใจ
            e.Use();
        // [ต้นฉบับ L254] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L255] เมธอดวาดประตูและจัดการการเลือก เพิ่ม ลบ ปรับบานพับ/ทิศเปิด และยืนยัน
        void DoorEditor()
        // [ต้นฉบับ L256] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
        {
            // [ต้นฉบับ L257] ถ้ารายการประตูยังไม่มี ให้สร้างรายการว่างก่อนใช้
            if(draft.doors==null) draft.doors=new List<PlanDoorData>();
            // [ต้นฉบับ L258] วนประตูทุกบานเพื่อวาด preview
            for(int i=0;i<draft.doors.Count;i++)
            // [ต้นฉบับ L259] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L260] อ่านประตู d และจำสีเดิม; สีเหลืองคือบานที่เลือก, ถ้าไม่ได้เลือกใช้เขียวเมื่อยืนยันแล้ว หรือส้มเมื่อยังเป็นข้อเสนอ
                var d=draft.doors[i];var before=GUI.color;GUI.color=i==selectedDoor?Color.yellow:(d.confirmed?Color.green:new Color(1,.55f,.05f));
                // [ต้นฉบับ L261] วาดกรอบช่องทางผ่านจริง d.Passage บน preview โดยใช้สีที่ตั้งไว้
                GUI.DrawTexture(PreviewRect(d.Passage),Texture2D.whiteTexture);
                // [ต้นฉบับ L262] แปลงตำแหน่งบานพับ d.Hinge เป็นพิกัด UI แล้ววาดจุด 8×8 ตรงบานพับ
                var h=ToPreview(d.Hinge);GUI.DrawTexture(new Rect(h.x-4,h.y-4,8,8),Texture2D.whiteTexture);
                // [ต้นฉบับ L263] วาดเส้นจากบานพับไปปลายบานที่มุมเปิด π/2 เรเดียน หรือ 90 องศา
                DrawLine(h,ToPreview(d.BuiltArc(Mathf.PI/2)));
                // [ต้นฉบับ L264] วาดส่วนโค้งการเปิดด้วยเส้นสั้น 20 ท่อน ตั้งแต่มุม 0 ถึง π/2; BuiltArc เป็นผู้คำนวณจุดปลายตามมุม
                for(int s=0;s<20;s++) DrawLine(ToPreview(d.BuiltArc(s*Mathf.PI/40)),ToPreview(d.BuiltArc((s+1)*Mathf.PI/40)));
                // [ต้นฉบับ L265] คืนสี GUI หลังวาดประตูบานนี้
                GUI.color=before;
            // [ต้นฉบับ L266] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L267] วาดสวิตช์เปิดโหมดแก้ประตูและรับสถานะใหม่ใน next
            bool next=GUI.Toggle(new Rect(40,620,220,24),editDoors,"EDIT DOORS (2 clicks)");
            // [ต้นฉบับ L268] ถ้าสถานะเปลี่ยนให้ล้างจุดประตูค้าง; เมื่อเปิดโหมดประตูให้ปิดโหมดหน้าต่างและล้างจุดหน้าต่างด้วย
            if(next!=editDoors) { editDoors=next;doorStart=null;if(next) { editWindows=false;windowStart=null; } }
            // [ต้นฉบับ L269] เปิดตัวควบคุมประตูเฉพาะเมื่อ selectedDoor อยู่ในช่วง index ที่ใช้ได้
            GUI.enabled=selectedDoor>=0 && selectedDoor<draft.doors.Count;
            // [ต้นฉบับ L270] ถ้ามีประตูที่เลือกถูกต้อง จึงแสดงส่วนปรับความกว้าง
            if(GUI.enabled)
            // [ต้นฉบับ L271] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L272] อ่านข้อมูลประตูที่เลือกจากรายการ
                var d=draft.doors[selectedDoor];
                // [ต้นฉบับ L273] แสดงความกว้างกรอบประตูจาก property PassageWidth สองตำแหน่งทศนิยม
                GUI.Label(new Rect(720,590,310,28),"Door frame width: "+d.PassageWidth.ToString("0.00")+" m");
                // [ต้นฉบับ L274] สร้างสไลเดอร์ความกว้าง ค่าเริ่มจาก PassageWidth; ค่าต่ำสุดเป็นค่าน้อยกว่าระหว่าง .7 กับความยาวช่อง และสูงสุดเป็นค่าน้อยกว่าระหว่าง 1.6 กับความยาวช่อง เพื่อไม่ให้กว้างกว่าช่องเปิด
                float size=GUI.HorizontalSlider(new Rect(720,622,310,20),d.PassageWidth,Mathf.Min(.7f,d.Length),Mathf.Min(1.6f,d.Length));
                // [ต้นฉบับ L275] ถ้าค่าที่เลื่อนต่างจากเดิมเกิน .001 เมตร ให้บันทึก passageWidth และอัปเดต key ลดการอัปเดตจากความต่างทศนิยมเล็กน้อย
                if(Mathf.Abs(size-d.PassageWidth)>.001f) { d.passageWidth=size;FloorPlanDetector.UpdateKey(draft); }
            // [ต้นฉบับ L276] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L277] ปุ่ม Swap hinge สลับ bool hingeAtEnd เพื่อย้ายบานพับไปอีกปลาย แล้วอัปเดต key
            if(GUI.Button(new Rect(270,620,135,26),"Swap hinge")) { var d=draft.doors[selectedDoor];d.hingeAtEnd=!d.hingeAtEnd;FloorPlanDetector.UpdateKey(draft); }
            // [ต้นฉบับ L278] ปุ่ม Reverse swing สลับ bool positiveSide เพื่อกลับด้านการเปิด แล้วอัปเดต key
            if(GUI.Button(new Rect(415,620,135,26),"Reverse swing")) { var d=draft.doors[selectedDoor];d.positiveSide=!d.positiveSide;FloorPlanDetector.UpdateKey(draft); }
            // [ต้นฉบับ L279] ปุ่ม Remove door ลบประตูที่เลือก, ตั้ง selectedDoor=-1 และอัปเดต key
            if(GUI.Button(new Rect(560,620,125,26),"Remove door")) { draft.doors.RemoveAt(selectedDoor);selectedDoor=-1;FloorPlanDetector.UpdateKey(draft); }
            // [ต้นฉบับ L280] ปุ่ม Accept ตรวจ index อีกครั้งแล้วตั้ง confirmed=true, อัปเดต key และแจ้งว่าจะรวมประตูนี้เมื่อ Generate
            if(GUI.Button(new Rect(720,646,310,28),"Accept selected door")) { if(selectedDoor>=0 && selectedDoor<draft.doors.Count) { draft.doors[selectedDoor].confirmed=true;FloorPlanDetector.UpdateKey(draft);status="Door accepted (green). It will be included when you Generate."; } }
            // [ต้นฉบับ L281] คืน GUI.enabled=true หลังตัวควบคุมที่ต้องมีประตูเลือก
            GUI.enabled=true;
            // [ต้นฉบับ L282] แสดงวิธีเลือกข้อเสนอสีส้มหรือคลิกสองปลายช่องว่าง และแจ้งว่าคลิกขวายกเลิก/Detect ใหม่รีเซ็ตการแก้
            GUI.Label(new Rect(40,651,650,35),"Select orange or click 2 gap endpoints. Right-click cancels. Detect resets edits.");
            // [ต้นฉบับ L283] ถ้ามีจุดประตูครั้งแรก ให้วาดกรอบ 8×8 เป็นเครื่องหมาย
            if(doorStart.HasValue) { var p=doorStart.Value;GUI.Box(new Rect(p.x-4,p.y-4,8,8),""); }
            // [ต้นฉบับ L284] อ่าน event UI ปัจจุบัน
            var e=Event.current;
            // [ต้นฉบับ L285] ออกเมื่อไม่ได้แก้ประตู, ไม่ใช่ MouseDown หรือคลิกนอก preview
            if(!editDoors || e.type!=EventType.MouseDown || !new Rect(40,150,650,440).Contains(e.mousePosition)) return;
            // [ต้นฉบับ L286] ถ้าคลิกขวาให้ล้างจุดค้าง ใช้ event และจบเมธอด; กรณีนี้ไม่ใช่การลบประตู
            if(e.button==1) { doorStart=null;e.Use();return; }
            // [ต้นฉบับ L287] ละเว้นปุ่มเมาส์อื่นที่ไม่ใช่คลิกซ้าย
            if(e.button!=0) return;
            // [ต้นฉบับ L288] หากยังไม่มีจุดเริ่ม ให้พยายามเลือกประตูเดิมก่อนเริ่มสร้างบานใหม่
            if(!doorStart.HasValue)
            // [ต้นฉบับ L289] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L290] ตรวจกรอบช่องเปิดของแต่ละประตู โดยขยายพื้นที่รับคลิกด้านละ 6; ถ้าคลิกโดนให้ตั้ง selectedDoor ใช้ event และออกทันที
                for(int i=0;i<draft.doors.Count;i++) { var hit=PreviewRect(draft.doors[i].opening);hit.xMin-=6;hit.xMax+=6;hit.yMin-=6;hit.yMax+=6;if(hit.Contains(e.mousePosition)) { selectedDoor=i;e.Use();return; } }
                // [ต้นฉบับ L291] ถ้าไม่คลิกโดนประตูใด ให้จำตำแหน่งเป็นปลายแรกของประตูใหม่
                doorStart=e.mousePosition;
            // [ต้นฉบับ L292] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L293] กรณีมีจุดแรกแล้ว ให้รับคลิกนี้เป็นปลายที่สอง
            else
            // [ต้นฉบับ L294] เปิดบล็อกคำสั่งของการประกาศหรือเงื่อนไขด้านบน; คำสั่งภายในบล็อกอยู่ระหว่าง { กับ } ที่จับคู่กัน
            {
                // [ต้นฉบับ L295] แปลงสองจุดเป็นพิกัดเมตรในแปลนและล้างจุดค้าง
                var a=ToPlan(doorStart.Value);var b=ToPlan(e.mousePosition);doorStart=null;
                // [ต้นฉบับ L296] กำหนดแนวนอนเมื่อระยะ X มากกว่าหรือเท่ากับ Y มิฉะนั้นเป็นแนวตั้ง
                bool horizontal=Mathf.Abs(b.x-a.x)>=Mathf.Abs(b.y-a.y);
                // [ต้นฉบับ L297] คำนวณความยาวช่องเปิดตามแกนหลัก
                float length=horizontal?Mathf.Abs(b.x-a.x):Mathf.Abs(b.y-a.y);
                // [ต้นฉบับ L298] สร้าง Rect ช่องเปิดหนา .08 เมตรตามแกนรอง, เลือกจุดเริ่มด้วย Min และจำกัดศูนย์แนวรองด้วย Clamp เพื่อให้กรอบอยู่ในแปลน
                var opening=horizontal?new Rect(Mathf.Min(a.x,b.x),Mathf.Clamp(a.y,-draft.depth/2+.04f,draft.depth/2-.04f)-.04f,length,.08f):new Rect(Mathf.Clamp(a.x,-draft.width/2+.04f,draft.width/2-.04f)-.04f,Mathf.Min(a.y,b.y),.08f,length);
                // [ต้นฉบับ L299] ตรวจว่าช่องเปิดทับกรอบผนังใดหรือไม่ แล้วตั้ง blocked=true เมื่อพบ
                bool blocked=false;foreach(var r in draft.walls) if(r.Overlaps(opening)) blocked=true;
                // [ต้นฉบับ L300] ตรวจเพิ่มว่าทับหน้าต่างหรือไม่
                foreach(var r in draft.windows) if(r.Overlaps(opening)) blocked=true;
                // [ต้นฉบับ L301] ตรวจเพิ่มว่าทับประตูเดิมหรือไม่ รวมทั้งประตูที่ยังไม่ยืนยัน
                foreach(var d in draft.doors) if(d.opening.Overlaps(opening)) blocked=true;
                // [ต้นฉบับ L302] ปฏิเสธเมื่อความยาวไม่อยู่ .4–4 เมตร, มีประตูแล้วอย่างน้อย 60 หรือช่องถูกขวาง; แสดงคำแนะนำบน status
                if(length<.4f || length>4 || draft.doors.Count>=60 || blocked) status="Choose an empty gap 0.4-4 m wide, clear of red walls and cyan windows.";
                // [ต้นฉบับ L303] เมื่อผ่าน เพิ่ม PlanDoorData ใหม่พร้อมกรอบ opening; กำหนดปลายบานพับจากทิศที่คลิก, เลือกบานที่เพิ่ม, อัปเดต key และแจ้งให้ตรวจแล้ว Accept / บรรทัดนี้ยังไม่ตั้ง confirmed=true
                else { draft.doors.Add(new PlanDoorData{opening=opening,hingeAtEnd=horizontal?b.x<a.x:b.y<a.y});selectedDoor=draft.doors.Count-1;FloorPlanDetector.UpdateKey(draft);status="Door added. Check hinge / swing, then Accept selected door."; }
            // [ต้นฉบับ L304] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
            }
            // [ต้นฉบับ L305] ใช้ event คลิกนี้แล้วเพื่อป้องกันการรับซ้ำในขั้นตอนถัดไป
            e.Use();
        // [ต้นฉบับ L306] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
        }
        // [ต้นฉบับ L307] แปลงจุดหน่วยเมตรที่มีศูนย์กลางแปลนเป็นจุด UI: X เพิ่มตามขวา ส่วน Y กลับทิศให้ด้านบนของแปลนแสดงด้านบนของ preview
        Vector2 ToPreview(Vector2 p) => new Vector2(40+(p.x/draft.width+.5f)*650,150+(.5f-p.y/draft.depth)*440);
        // [ต้นฉบับ L308] ประกาศเมธอด static วาดเส้นจากจุด a ถึง b บน GUI
        static void DrawLine(Vector2 a,Vector2 b)
        // [ต้นฉบับ L309] จำ matrix, หามุมเส้นด้วย Atan2 และแปลงเป็นองศา, หมุน GUI รอบ a, วาดแถบยาวเท่าระยะ a ถึง b หนา 2 แล้วคืน matrix เพื่อไม่ให้ส่วนอื่นหมุนตาม
        { var matrix=GUI.matrix;DesktopGUI.RotateAroundPivot(Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg,a);GUI.DrawTexture(new Rect(a.x,a.y,(b-a).magnitude,2),Texture2D.whiteTexture);GUI.matrix=matrix; }
        // [ต้นฉบับ L310] แปลงจุด UI กลับเป็นเมตร: หักขอบ (40,150), หาร 650/440, เลื่อนศูนย์กลางด้วย .5 และกลับแกน Y; เป็นการแปลงย้อนจาก ToPreview
        Vector2 ToPlan(Vector2 p) => new Vector2(((p.x-40)/650-.5f)*draft.width,(.5f-(p.y-150)/440)*draft.depth);
        // [ต้นฉบับ L311] Unity เรียก OnDestroy เมื่อคอมโพเนนต์ถูกทำลาย; ทำลายวัสดุที่สร้างไว้และ texture ทุกตัวใน ownedImages เพื่อคืนทรัพยากร Unity
        void OnDestroy() { if(wallMaterial) Destroy(wallMaterial); if(floorMaterial) Destroy(floorMaterial);if(frameMaterial) Destroy(frameMaterial);if(glassMaterial) Destroy(glassMaterial); foreach(var texture in ownedImages) if(texture) Destroy(texture); }
    // [ต้นฉบับ L312] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
    }
// [ต้นฉบับ L313] ปิดบล็อกคำสั่งที่ระดับย่อหน้านี้; ถ้าเป็นท้ายเมธอดก็จบเมธอด ถ้าเป็นท้ายลูปจะกลับไปตรวจเงื่อนไขลูป
}
// [ต้นฉบับ L314] บรรทัดว่าง ใช้แบ่งส่วนให้อ่านง่าย ไม่มีผลต่อการทำงาน

