using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// คำนวณราคารวมของเฟอร์นิเจอร์ทั้งหมดในห้อง (ส่วนที่ 3 ข้อ 1: "คำนวณราคารวมของเฟอร์นิเจอร์ที่อยู่ภายในห้อง")
/// วางสคริปต์นี้ไว้ที่ GameObject เดียวในฉาก (Singleton)
/// </summary>
public class PriceManager : MonoBehaviour
{
    public static PriceManager Instance { get; private set; }

    [Header("UI แสดงราคารวม (Text แบบ World Space UI)")]
    public Text totalPriceText;

    private readonly List<PlacedFurnitureInfo> placedItems = new List<PlacedFurnitureInfo>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void RegisterFurniture(PlacedFurnitureInfo info)
    {
        if (!placedItems.Contains(info))
        {
            placedItems.Add(info);
            UpdateUI();
        }
    }

    public void UnregisterFurniture(PlacedFurnitureInfo info)
    {
        if (placedItems.Remove(info))
        {
            UpdateUI();
        }
    }

    public float GetTotalPrice()
    {
        float total = 0f;
        foreach (var item in placedItems)
        {
            if (item != null && item.sourceData != null)
                total += item.sourceData.price;
        }
        return total;
    }

    void UpdateUI()
    {
        if (totalPriceText != null)
            totalPriceText.text = $"Total: {GetTotalPrice():N0} Baht";
    }

    /// <summary>
    /// รีเซ็ตการตกแต่งทั้งหมด (ส่วนที่ 3 ข้อ 1: "รีเซ็ตการตกแต่งได้")
    /// เรียกใช้จากปุ่ม UI "รีเซ็ต"
    /// </summary>
    public void ResetAllFurniture()
    {
        foreach (var item in placedItems.ToArray())
        {
            if (item != null) Destroy(item.gameObject);
        }
        placedItems.Clear();
        UpdateUI();
    }

    public IReadOnlyList<PlacedFurnitureInfo> GetPlacedItems() => placedItems;
}
