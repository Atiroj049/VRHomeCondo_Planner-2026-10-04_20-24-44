using UnityEngine;

/// <summary>
/// ScriptableObject ที่เก็บข้อมูลเฟอร์นิเจอร์ 1 ชิ้น
/// ตรงกับส่วนที่ 4 ข้อ 3 ของเอกสารโครงร่าง (ข้อมูล: ชื่อ หมวดหมู่ ขนาด ราคา และ Prefab)
///
/// วิธีสร้างไฟล์ข้อมูล: คลิกขวาใน Project window -> Create -> VRHome -> Furniture Data
/// </summary>
[CreateAssetMenu(fileName = "NewFurniture", menuName = "VRHome/Furniture Data")]
public class FurnitureData : ScriptableObject
{
    [Header("ข้อมูลทั่วไป")]
    public string furnitureId;          // รหัสอ้างอิงไม่ซ้ำ เช่น "SOFA_001"
    public string furnitureName;        // ชื่อที่แสดงในเมนู เช่น "โซฟา 3 ที่นั่ง"
    public string category;             // หมวดหมู่ เช่น "ห้องนั่งเล่น", "ห้องนอน", "ห้องครัว"

    [Header("ขนาด (เมตร) - ใช้แสดงผลในเมนูเท่านั้น ขนาดจริงอ้างอิงจาก Prefab")]
    public Vector3 dimensions = new Vector3(1f, 1f, 1f); // กว้าง x สูง x ลึก

    [Header("ราคา (บาท) - เป็นข้อมูลตัวอย่างสำหรับคำนวณงบประมาณ")]
    public float price;

    [Header("Asset")]
    public GameObject prefab;           // Prefab ที่จะถูก Instantiate เข้าไปในฉาก
    public Sprite thumbnail;            // รูปตัวอย่างที่แสดงในเมนูเฟอร์นิเจอร์
}
