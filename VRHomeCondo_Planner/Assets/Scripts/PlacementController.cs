using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;              // SelectEnterEventArgs, SelectExitEventArgs อยู่ที่นี่
using UnityEngine.XR.Interaction.Toolkit.Interactables; // XRGrabInteractable ย้ายมาอยู่ที่นี่ (XRI 3.x)
using UnityEngine.InputSystem;
// หมายเหตุ: ตั้งแต่ XR Interaction Toolkit เวอร์ชัน 3.0 เป็นต้นไป
// XRGrabInteractable, SelectEnterEventArgs, SelectExitEventArgs ถูกย้ายมาอยู่ใน
// namespace UnityEngine.XR.Interaction.Toolkit.Interactables
// ถ้าใช้ XRI เวอร์ชัน 2.x ให้เปลี่ยนบรรทัดด้านบนกลับเป็น UnityEngine.XR.Interaction.Toolkit

/// <summary>
/// ติดคู่กับ XRGrabInteractable บนทุก Prefab เฟอร์นิเจอร์
/// รับผิดชอบ: หยิบ วาง เลื่อน หมุน ลบ (ส่วนที่ 3 ข้อ 1)
/// และป้องกันการวางวัตถุทะลุพื้น/ผนังด้วย Collider + ระบบยึดตำแหน่งบนพื้น
///
/// ต้องมี Component ต่อไปนี้อยู่บน GameObject เดียวกัน:
/// - Collider (ตั้งเป็น Convex ถ้าใช้ Mesh Collider)
/// - Rigidbody (Is Kinematic = true ตอนเริ่มต้น)
/// - XRGrabInteractable (จาก XR Interaction Toolkit)
/// </summary>
[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Collider))]
public class PlacementController : MonoBehaviour
{
    [Header("การยึดตำแหน่งบนพื้น (Snap to floor)")]
    public LayerMask floorMask;
    public float snapRayDistance = 3f;

    [Header("การหมุนด้วย Thumbstick ขณะถืออยู่")]
    public float rotationSpeedDegPerSec = 90f;

    [Header("ตรวจสอบการทับซ้อน (กันวัตถุทะลุผนัง/เฟอร์นิเจอร์อื่น)")]
    public LayerMask obstructionMask;

    private XRGrabInteractable grabInteractable;
    private Collider ownCollider;
    private Rigidbody rb;
    private bool isHeld;
    private Vector3 lastValidPosition;
    private Quaternion lastValidRotation;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        ownCollider = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();

        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.selectExited.AddListener(OnReleased);
    }

    void OnDestroy()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrabbed);
        grabInteractable.selectExited.RemoveListener(OnReleased);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        isHeld = true;
        lastValidPosition = transform.position;
        lastValidRotation = transform.rotation;
    }

    void OnReleased(SelectExitEventArgs args)
    {
        isHeld = false;
        SnapToFloor();

        if (IsOverlapping())
        {
            // ถ้าวางแล้วทับผนัง/เฟอร์นิเจอร์อื่น ให้ย้อนกลับไปตำแหน่งล่าสุดที่ถูกต้อง
            transform.position = lastValidPosition;
            transform.rotation = lastValidRotation;
        }
        else
        {
            lastValidPosition = transform.position;
            lastValidRotation = transform.rotation;
        }
    }

    void Update()
    {
        if (!isHeld) return;

        // หมุนวัตถุด้วย Thumbstick ซ้าย/ขวา ขณะถืออยู่ (ต้อง bind Input Action ชื่อ "RotateObject" เป็น Vector2)
        float rotateInput = GetRotateInput();
        if (Mathf.Abs(rotateInput) > 0.1f)
        {
            transform.Rotate(Vector3.up, rotateInput * rotationSpeedDegPerSec * Time.deltaTime, Space.World);
        }
    }

    float GetRotateInput()
    {
        // ตัวอย่างการอ่านค่าจาก Input System - ปรับ Action ให้ตรงกับ Action Asset ของโปรเจกต์จริง
        if (Gamepad.current != null)
        {
            return Gamepad.current.rightStick.x.ReadValue();
        }
        return 0f;
    }

    void SnapToFloor()
    {
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, snapRayDistance, floorMask))
        {
            Vector3 pos = transform.position;
            pos.y = hit.point.y + ownCollider.bounds.extents.y;
            transform.position = pos;
        }
    }

    bool IsOverlapping()
    {
        Vector3 halfExtents = ownCollider.bounds.extents * 0.95f; // หดขนาดเล็กน้อยกันชนขอบตัวเอง
        Collider[] hits = Physics.OverlapBox(ownCollider.bounds.center, halfExtents, transform.rotation, obstructionMask);
        foreach (var hit in hits)
        {
            if (hit != ownCollider) return true;
        }
        return false;
    }

    /// <summary>
    /// ลบเฟอร์นิเจอร์ชิ้นนี้ (เรียกจากปุ่ม UI หรือปุ่มบนคอนโทรลเลอร์)
    /// </summary>
    public void DeleteThis()
    {
        var info = GetComponent<PlacedFurnitureInfo>();
        if (info != null) PriceManager.Instance?.UnregisterFurniture(info);
        Destroy(gameObject);
    }
}
