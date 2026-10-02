using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// เมนูเฟอร์นิเจอร์ที่ผู้ใช้เปิดดูใน VR (ส่วนที่ 3 ข้อ 1: "เปิดเมนูเฟอร์นิเจอร์และดูชื่อ หมวดหมู่ ขนาด และราคา")
/// สคริปต์นี้แสดงรายการปุ่มจาก FurnitureData ทั้งหมด เมื่อกดปุ่มจะ Spawn เฟอร์นิเจอร์ชิ้นนั้นเข้าไปในห้อง
///
/// วิธีติดตั้งใน Scene:
/// 1. สร้าง World Space Canvas ติดกับมือซ้าย (Hand Menu) หรือแขวนลอยในฉาก
/// 2. สร้าง Prefab ปุ่ม 1 อัน (มี Text ชื่อ + ราคา) ตั้งชื่อว่า "FurnitureButtonPrefab"
/// 3. ลาก Component นี้ใส่ Canvas แล้วลาก furnitureList และ buttonPrefab เข้าไปใน Inspector
/// </summary>
public class FurnitureCatalogUI : MonoBehaviour
{
    [Header("ข้อมูลเฟอร์นิเจอร์ทั้งหมดที่มีในโครงงาน (8-12 ชิ้นตามขอบเขต)")]
    public List<FurnitureData> furnitureList;

    [Header("อ้างอิง UI")]
    public Transform buttonContainer;   // เช่น Content ของ Scroll View
    public GameObject buttonPrefab;     // ปุ่มต้นแบบ ต้องมี Text ชื่อ (child ชื่อ "NameText") และ Text ราคา (child ชื่อ "PriceText")

    [Header("จุดอ้างอิงตำแหน่งที่จะ Spawn ของใหม่ (ปกติคือหน้าผู้เล่น)")]
    public Transform spawnPoint;

    void Start()
    {
        BuildMenu();
    }

    void BuildMenu()
    {
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var item in furnitureList)
        {
            GameObject btnObj = Instantiate(buttonPrefab, buttonContainer);

            var nameText = btnObj.transform.Find("NameText")?.GetComponent<TMP_Text>();
            var priceText = btnObj.transform.Find("PriceText")?.GetComponent<TMP_Text>();
            if (nameText != null) nameText.text = $"{item.furnitureName} ({item.category})";
            if (priceText != null) priceText.text = $"{item.price:N0} Baht";

            var image = btnObj.transform.Find("Thumbnail")?.GetComponent<Image>();
            if (image != null && item.thumbnail != null) image.sprite = item.thumbnail;

            Button btn = btnObj.GetComponent<Button>();
            FurnitureData captured = item; // ป้องกันปัญหา closure ใน loop
            btn.onClick.AddListener(() => SpawnFurniture(captured));
        }
    }

    void SpawnFurniture(FurnitureData data)
    {
        if (data.prefab == null)
        {
            Debug.LogWarning($"FurnitureData '{data.furnitureName}' ยังไม่ได้ตั้งค่า Prefab");
            return;
        }

        Vector3 pos = spawnPoint != null ? spawnPoint.position : Vector3.zero;
        GameObject obj = Instantiate(data.prefab, pos, Quaternion.identity);

        // ผูกข้อมูลราคาเข้ากับวัตถุที่ Spawn เพื่อให้ PriceManager คำนวณราคารวมได้
        PlacedFurnitureInfo info = obj.GetComponent<PlacedFurnitureInfo>();
        if (info == null) info = obj.AddComponent<PlacedFurnitureInfo>();
        info.sourceData = data;

        PriceManager.Instance?.RegisterFurniture(info);
    }
}
