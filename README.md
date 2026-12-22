# VR Home and Condo Interior Design Planner 🏠

**ระบบความจริงเสมือนสำหรับวางแผนและออกแบบตกแต่งภายในห้อง**

โปรเจกต์นี้เป็นแอปพลิเคชัน Virtual Reality (VR) ที่พัฒนาขึ้นเพื่อช่วยให้ผู้ที่สนใจซื้อบ้าน คอนโด หรือต้องการตกแต่งภายใน สามารถจำลองพื้นที่และทดลองจัดวางเฟอร์นิเจอร์ในสเกล 1:1 ได้เสมือนจริง ช่วยลดความเสี่ยงในการซื้อเฟอร์นิเจอร์ผิดขนาด และคำนวณค่าใช้จ่ายเบื้องต้นได้ทันที

**In English:** A VR app (Unity 6, OpenXR) for Meta Quest 2 and PC. Users walk through a room at 1:1 scale and place, rotate, lift and delete furniture. Collision checks and a 25 cm snap grid stop items going through walls, the running price of placed furniture is shown, layouts save and load as JSON, and an imported floor plan image becomes a 3D room.

## 🎬 Demo

https://github.com/Atiroj049/VRHomeCondo_Planner-2026-10-04_20-24-44/raw/main/docs/media/demo.mp4

[ดูวิดีโอเดโม (68 วินาที, โหมด PC)](docs/media/demo.mp4)

## 🖼️ ภาพหน้าจอ (Screenshots)

![เลือกห้องจาก Plan Library](docs/media/plan-library.png)

| คลังเฟอร์นิเจอร์พร้อมราคา | ห้องหลังจัดวางเฟอร์นิเจอร์ |
|---|---|
| ![Furniture library](docs/media/furniture-library.png) | ![Placed furniture](docs/media/room.png) |

![นำเข้าแปลนห้องและตรวจจับผนัง ประตู หน้าต่าง](docs/media/import-floor-plan.png)

## 🌟 ฟีเจอร์หลัก (Key Features)

*   **Virtual Reality & Desktop Mode:** รองรับการใช้งานทั้งบนแว่น VR (Meta Quest 2) เพื่อประสบการณ์ที่สมจริง และบน PC (Desktop) สำหรับการทดสอบและใช้งานทั่วไป
*   **Interactive Furniture System:** เลือก, หยิบ, วาง, หมุน, ยกลอย, และลบเฟอร์นิเจอร์ได้อย่างอิสระ
*   **Smart Placement (IsValid):** ระบบตรวจจับการชน (Collision Detection) ป้องกันการวางเฟอร์นิเจอร์ทะลุผนัง หรือทับซ้อนกัน พร้อมระบบ Snap Grid (25 ซม.)
*   **Dynamic Pricing:** แสดงชื่อ ขนาด ราคาของเฟอร์นิเจอร์ และคำนวณราคารวม (Total Price) ของเฟอร์นิเจอร์ที่จัดวางในห้องแบบเรียลไทม์
*   **Save & Load System:** บันทึกผังการจัดห้อง (Layout) ลงในเครื่องเป็นไฟล์ JSON และโหลดกลับมาแก้ไขได้ตลอดเวลา
*   **Built-in Maps:** มีห้องจำลองให้เลือก 4 รูปแบบ (Modern Residence, Japandi Suite, Urban Loft, Blank Canvas)
*   **Floor Plan Import:** รองรับการอัปโหลดภาพแปลนห้อง (PNG/JPG) พร้อมระบบตรวจจับเส้นผนังและจำลองเป็นพื้นที่ 3 มิติอัตโนมัติ

## 🛠️ เทคโนโลยีที่ใช้ (Technologies)

*   **Game Engine:** Unity 6000.3.18f1
*   **Language:** C#
*   **VR Framework:** OpenXR Plugin
*   **Input System:** Unity Input System (สำหรับ PC)
*   **Data Storage:** ScriptableObject (แคตตาล็อกเฟอร์นิเจอร์) และ JSON (บันทึกผังห้อง)

## 🖥️ อุปกรณ์ที่รองรับ (Hardware Requirements)

*   **VR Headset:** Meta Quest 2 (หรือรุ่นที่รองรับ OpenXR)
*   **PC:** คอมพิวเตอร์ระบบปฏิบัติการ Windows สำหรับโหมด Desktop และการ Build โปรเจกต์

## 🚀 วิธีการติดตั้งและรันโปรเจกต์ (Installation & Setup)

1.  **ติดตั้ง Unity:** ติดตั้ง Unity Hub และ **Unity Version 6000.3.18f1** พร้อมโมดูล **Android Build Support** (OpenJDK, Android SDK & NDK)
2.  **เปิดโปรเจกต์:** Clone หรือดาวน์โหลดโปรเจกต์นี้ และเปิดผ่าน Unity Hub รอให้ Unity ติดตั้ง Package ที่จำเป็นตาม `manifest.json` (เช่น OpenXR 1.18.0)
3.  **ตั้งค่า VR อัตโนมัติ:** ไปที่เมนูด้านบน เลือก `Home Sandbox > Configure Quest OpenXR` เพื่อตั้งค่าระบบให้พร้อมสำหรับแว่น Quest
4.  **เปิด Scene หลัก:** ไปที่โฟลเดอร์ `Assets/HomeSandbox/Scenes/` แล้วเปิดไฟล์ `MapCollection.unity` (หรือเข้าผ่านเมนู `Home Sandbox > Open Map Collection`)
5.  **การทดสอบ:** 
    *   **สำหรับ PC:** กดปุ่ม `Play` ใน Unity Editor ได้เลย
    *   **สำหรับ Meta Quest:** เปิด Developer Mode ที่แว่น เสียบสาย USB เข้ากับ PC ไปที่ `File > Build Settings` เลือก Platform เป็น `Android` แล้วกด `Build and Run`

## 🎮 คู่มือการควบคุม (Controls)

| การกระทำ (Action) | PC (Keyboard & Mouse) | VR (Meta Quest Controllers) |
| :--- | :--- | :--- |
| **เดิน / เคลื่อนที่** | `W` `A` `S` `D` | เล็งพื้น + กด `Trigger` ซ้าย (Teleport) |
| **หันมุมกล้อง** | คลิก `เมาส์ขวา` ค้างไว้แล้วลาก | โยก `Stick` ขวา (Snap turn ซ้าย-ขวา) |
| **เปิด/ปิด เมนูเฟอร์นิเจอร์** | `Tab` | ปุ่ม `X` (คอนโทรลเลอร์ซ้าย) |
| **เลือก / วางเฟอร์นิเจอร์** | คลิก `เมาส์ซ้าย` | กด `Trigger` ขวา |
| **หมุนเฟอร์นิเจอร์ (45 องศา)** | `R` | โยก `Stick` ขวา (ซ้าย-ขวา) |
| **ยกลอย / ปรับระดับความสูง** | `Q` (ลง) / `E` (ขึ้น) | โยก `Stick` ขวา (ขึ้น-ลง) |
| **ลบเฟอร์นิเจอร์ (ขณะถือ)** | `Delete` | ปุ่ม `A` (คอนโทรลเลอร์ขวา) |
| **ยกเลิกการถือเฟอร์นิเจอร์** | `Esc` | ปุ่ม `B` (คอนโทรลเลอร์ขวา) |
| **บันทึก (Save)** | `F5` | ชี้ที่ปุ่มเมนูบนผนังแล้วกด `Trigger` |
| **โหลด (Load)** | `F9` | ชี้ที่ปุ่มเมนูบนผนังแล้วกด `Trigger` |

*หมายเหตุ: เมื่อเล็งเฟอร์นิเจอร์ หากเส้นเล็งเป็น **สีเขียว** แปลว่าวางได้ หากเป็น **สีแดง** แปลว่าติดสิ่งกีดขวางหรือทับซ้อนกับวัตถุอื่น*

## 📁 โครงสร้างโปรเจกต์เบื้องต้น (Project Structure)

โปรเจกต์หลักจะอยู่ในโฟลเดอร์ `Assets/HomeSandbox/`
*   `/Runtime`: สคริปต์หลักของระบบ (C#)
*   `/Editor`: สคริปต์สำหรับเมนูตั้งค่าและสร้างฉากใน Unity Editor
*   `/Scenes`: ฉากหลักของเกม (`MapCollection` เป็นฉากเริ่มต้น)
*   `/ApartmentCatalog`: โมเดลเฟอร์นิเจอร์ 3 มิติ และ ScriptableObject ข้อมูลสินค้า
*   `/Materials`: แมททีเรียลและพื้นผิวที่ใช้ในเกม

## 👥 คณะผู้จัดทำ (Developers)

นักศึกษาชั้นปีที่ 3 
*   นางสาว ดาวประกาย เสาร์สิงห์ (67543210027-8)
*   นางสาว กชพร วงศ์ใหญ่ (67543210067-4)
*   นาย อติโรจน์ กุหลั่น (67543210049-2)

**บทบาท (My role)**

**อติโรจน์ กุหลั่น: พัฒนาแอปทั้งหมดใน Unity** (ใช้ผู้ช่วยเขียนโค้ด AI ช่วยเขียนโค้ด)
* นำฟีเจอร์ที่ทีมออกแบบร่วมกันมาพัฒนา โดยให้ AI สร้างทีละส่วน
* ระบบจัดวางเฟอร์นิเจอร์: หยิบ วาง หมุน 45° ยก/ลดระดับ และลบ ทั้งบนแว่นและบน PC
* ระบบตรวจการชนและ snap grid 25 ซม. เส้นเล็งเขียว/แดงบอกว่าวางได้หรือไม่
* ระบบคำนวณราคารวม และบันทึก/โหลดผังห้องเป็น JSON
* ห้องตัวอย่าง 4 แบบ และระบบนำเข้าแปลนห้องจากภาพ ตรวจจับผนัง ประตู หน้าต่าง แล้วสร้างเป็นห้อง 3 มิติ
* ทดสอบและแก้ไขการทำงานของแอป

**ดาวประกาย เสาร์สิงห์: ออกแบบ เอกสาร และนำเสนอ**
* ร่วมออกแบบฟีเจอร์หลักของแอปกับทีม
* จัดทำเอกสารโครงงาน (ผลัดกับกชพร)
* เตรียมและนำเสนอผลงาน (ผลัดกับกชพร)

**กชพร วงศ์ใหญ่: ออกแบบ เอกสาร และนำเสนอ**
* ร่วมออกแบบฟีเจอร์หลักของแอปกับทีม
* จัดทำเอกสารโครงงาน (ผลัดกับดาวประกาย)
* เตรียมและนำเสนอผลงาน (ผลัดกับดาวประกาย)
