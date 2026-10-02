using UnityEngine;

/// <summary>
/// ติดอยู่กับเฟอร์นิเจอร์ทุกชิ้นที่ถูก Spawn เข้ามาในฉาก
/// ใช้เก็บอ้างอิงกลับไปที่ FurnitureData (สำหรับคำนวณราคา และสำหรับ Save/Load)
/// </summary>
public class PlacedFurnitureInfo : MonoBehaviour
{
    public FurnitureData sourceData;
    public string instanceId; // ใช้สำหรับอ้างอิงตอน Save/Load

    void Awake()
    {
        if (string.IsNullOrEmpty(instanceId))
            instanceId = System.Guid.NewGuid().ToString();
    }
}
