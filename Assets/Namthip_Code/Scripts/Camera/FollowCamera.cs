using UnityEngine;

/// <summary>
/// กล้องตามผู้เล่น (TPS / Top-down)
/// คลิกขวาค้าง + เมาส์ซ้าย-ขวา = หมุนกล้อง (ใช้เล็ง ตัวละครหันตามกล้องจาก PlayerController)
/// ติ๊ก Lock Pitch ใน Inspector = ล็อกมุมก้ม/เงยไว้ตาม Locked Pitch (เมาส์ขึ้น-ลงไม่มีผล)
/// ล้อเมาส์ = ซูม (ล็อกได้ด้วย Lock Zoom) | ไม่ทะลุกำแพง
/// แปะบน Main Camera (ห้ามเป็นลูกของ Player)
/// </summary>
public class FollowCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 targetOffset = new Vector3(0, 1.6f, 0);

    [Header("Lock Pitch (Top-down)")]
    public bool lockPitch = true;                              // ติ๊ก = ล็อกมุมก้ม/เงย
    [Range(-20f, 85f)] public float lockedPitch = 70f;         // 85 = เกือบตรงลง (ห้าม 90)

    [Header("Yaw (หมุนซ้าย-ขวา)")]
    public float mouseSensitivity = 3f;
    public bool autoFollowYaw = false;                         // ติ๊ก = ไม่ได้คลิกขวาแล้วกล้องค่อยๆ ตามหลังตัวละคร
    public float followYawSpeed = 5f;

    [Header("Distance")]
    public float distance = 12f;
    public float minDistance = 2f;
    public float maxDistance = 25f;
    public float zoomSpeed = 1f;
    public bool lockZoom = false;                              // ติ๊ก = ห้ามซูมด้วยล้อเมาส์

    [Header("Free Pitch (ใช้ตอนไม่ล็อก Pitch)")]
    public float minPitch = -20f;
    public float maxPitch = 85f;

    [Header("Smooth / Collision")]
    public float followSmooth = 15f;
    public float pitchSmooth = 8f;
    public float collisionRadius = 0.25f;

    private float yaw;
    private float pitch = 15f;
    private bool rotating;

    void Start()
    {
        if (target != null) yaw = target.eulerAngles.y;
        if (lockPitch) pitch = lockedPitch;
    }

    void OnDisable()
    {
        ReleaseCursor();
    }

    void LateUpdate()
    {
        if (target == null) return;

        HandleZoom();
        HandleMouseRotation();

        // มุมก้ม/เงย: ล็อกตาม Inspector หรือปล่อยอิสระ
        if (lockPitch)
            pitch = Mathf.Lerp(pitch, Mathf.Clamp(lockedPitch, minPitch, maxPitch),
                               pitchSmooth * Time.deltaTime);

        // ไม่ได้หมุนอยู่ + เปิด autoFollowYaw = ตามหลังตัวละคร
        if (!rotating && autoFollowYaw)
            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, followYawSpeed * Time.deltaTime);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + targetOffset;
        Vector3 back = rot * Vector3.back;

        // กันกล้องทะลุกำแพง
        float dist = distance;
        foreach (RaycastHit h in Physics.SphereCastAll(focus, collisionRadius, back, distance,
                                                       ~0, QueryTriggerInteraction.Ignore))
        {
            if (h.collider.transform.IsChildOf(target)) continue;
            if (h.distance > 0f && h.distance < dist) dist = Mathf.Max(0.3f, h.distance);
        }

        Vector3 desired = focus + back * dist;
        transform.position = Vector3.Lerp(transform.position, desired, followSmooth * Time.deltaTime);
        transform.rotation = rot;
    }

    // คลิกขวาค้าง = หมุนกล้อง (ล็อกเมาส์ระหว่างค้าง)
    void HandleMouseRotation()
    {
        if (Input.GetMouseButtonDown(1))
        {
            rotating = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (Input.GetMouseButtonUp(1) && rotating)
        {
            ReleaseCursor();
        }
        if (rotating && Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;

            // เมาส์ขึ้น-ลง ใช้ได้เฉพาะตอนไม่ล็อก Pitch
            if (!lockPitch)
                pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, minPitch, maxPitch);
        }
    }

    // ซูมด้วยล้อเมาส์
    void HandleZoom()
    {
        if (lockZoom) return;

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
            distance = Mathf.Clamp(distance - scroll * zoomSpeed, minDistance, maxDistance);
    }

    void ReleaseCursor()
    {
        rotating = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}