using UnityEngine;

/// <summary>
/// กล้องตามหลังผู้เล่นเสมอ (TPS)
/// คลิกขวาค้าง + ขยับเมาส์ = หมุนกล้อง ก้ม/เงย (ตัวละครหันตามกล้องจาก PlayerController ตอนเล็ง)
/// ปล่อยคลิกขวา = เมาส์กลับมาปกติ กล้องตามหลังตัวละครต่อ
/// ล้อเมาส์ = ซูมเข้า/ออก | ไม่ทะลุกำแพง
/// แปะบน Main Camera (ห้ามเป็นลูกของ Player)
/// </summary>
public class FollowCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;                                 // ลาก Player (Object ราก) มาใส่
    public Vector3 targetOffset = new Vector3(0, 1.6f, 0);   // จุดที่กล้องมอง (ระดับไหล่/หัว)

    [Header("Distance")]
    public float distance = 5f;
    public float minDistance = 2f;
    public float maxDistance = 12f;
    public float zoomSpeed = 1f;

    [Header("Rotation")]
    public float mouseSensitivity = 3f;
    public float minPitch = -20f;
    public float maxPitch = 60f;

    [Header("Smooth / Collision")]
    public float followSmooth = 15f;
    public float collisionRadius = 0.25f;

    private float yaw;
    private float pitch = 15f;
    private bool rotating;

    void Start()
    {
        if (target != null) yaw = target.eulerAngles.y;
    }

    void OnDisable()
    {
        ReleaseCursor();
    }

    void LateUpdate()
    {
        if (target == null) return;

        // คลิกขวาค้าง = หมุนกล้อง (ล็อกเมาส์ระหว่างค้าง)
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
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, minPitch, maxPitch);
        }

        // ซูมด้วยล้อเมาส์
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
            distance = Mathf.Clamp(distance - scroll * zoomSpeed, minDistance, maxDistance);

        // ไม่ได้หมุนอยู่ = ค่อยๆ ตามหลังตัวละครตามทิศที่หัน
        if (!rotating)
            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, 5f * Time.deltaTime);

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

    void ReleaseCursor()
    {
        rotating = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}