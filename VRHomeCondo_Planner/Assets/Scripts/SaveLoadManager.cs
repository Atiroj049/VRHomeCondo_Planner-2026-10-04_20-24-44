using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>
/// บันทึกและโหลดการจัดวางเฟอร์นิเจอร์ภายในเครื่อง (ส่วนที่ 3 ข้อ 1: "บันทึกและโหลดการจัดวางภายในเครื่องอย่างน้อย 1 รูปแบบ")
/// บันทึกเป็นไฟล์ JSON ที่ Application.persistentDataPath (อยู่ในเครื่อง/แว่น ไม่ต้องมี Backend)
/// </summary>
public class SaveLoadManager : MonoBehaviour
{
    [Header("รายการ FurnitureData ทั้งหมดในเกม (ใช้จับคู่ id ตอนโหลด)")]
    public List<FurnitureData> allFurnitureData;

    [Header("จุดอ้างอิงพื้นห้อง เผื่อวัตถุหลุดตำแหน่งตอนโหลด")]
    public Transform roomRoot;

    private string SavePath => Path.Combine(Application.persistentDataPath, "layout_save.json");

    [Serializable]
    public class FurniturePlacementRecord
    {
        public string furnitureId;
        public float posX, posY, posZ;
        public float rotX, rotY, rotZ, rotW;
    }

    [Serializable]
    public class LayoutSaveData
    {
        public List<FurniturePlacementRecord> items = new List<FurniturePlacementRecord>();
    }

    /// <summary>เรียกจากปุ่ม UI "บันทึก"</summary>
    public void SaveLayout()
    {
        var data = new LayoutSaveData();
        foreach (var info in FindObjectsByType<PlacedFurnitureInfo>())
        {
            if (info.sourceData == null) continue;
            var t = info.transform;
            data.items.Add(new FurniturePlacementRecord
            {
                furnitureId = info.sourceData.furnitureId,
                posX = t.position.x, posY = t.position.y, posZ = t.position.z,
                rotX = t.rotation.x, rotY = t.rotation.y, rotZ = t.rotation.z, rotW = t.rotation.w
            });
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log($"บันทึกการจัดวางแล้ว: {SavePath}");
    }

    /// <summary>เรียกจากปุ่ม UI "โหลด"</summary>
    public void LoadLayout()
    {
        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("ยังไม่มีไฟล์บันทึกการจัดวาง");
            return;
        }

        // ล้างของเดิมก่อนโหลด
        PriceManager.Instance?.ResetAllFurniture();

        string json = File.ReadAllText(SavePath);
        var data = JsonUtility.FromJson<LayoutSaveData>(json);

        foreach (var record in data.items)
        {
            FurnitureData match = allFurnitureData.FirstOrDefault(f => f.furnitureId == record.furnitureId);
            if (match == null || match.prefab == null)
            {
                Debug.LogWarning($"ไม่พบข้อมูลเฟอร์นิเจอร์ id={record.furnitureId} ข้ามรายการนี้");
                continue;
            }

            Vector3 pos = new Vector3(record.posX, record.posY, record.posZ);
            Quaternion rot = new Quaternion(record.rotX, record.rotY, record.rotZ, record.rotW);
            GameObject obj = Instantiate(match.prefab, pos, rot, roomRoot);

            var info = obj.AddComponent<PlacedFurnitureInfo>();
            info.sourceData = match;
            PriceManager.Instance?.RegisterFurniture(info);
        }

        Debug.Log("โหลดการจัดวางเรียบร้อย");
    }
}
