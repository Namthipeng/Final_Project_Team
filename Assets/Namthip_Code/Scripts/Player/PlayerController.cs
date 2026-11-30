using UnityEngine;

/// <summary>
/// ควบคุมตัวละคร: ยืนปกติ (Idle), เดิน, วิ่ง, เล็งปืน (Aim Idle), ยิงปืน (Shoot)
///
/// ปุ่มควบคุม
///   WASD / ลูกศร    = เดิน
///   Left Shift      = วิ่ง
///   เมาส์ขวา (ค้าง)  = เล็งปืน
///   เมาส์ซ้าย        = ยิง (ต้องเล็งอยู่)
///
/// หมายเหตุ: ชื่อไฟล์ต้องเป็น PlayerController.cs ให้ตรงกับชื่อคลาส
/// ตัวละครต้องมี Character Controller ที่ตั้งค่าเอง
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Speed")]
    public float moveSpeed = 65f;
    public float rotationSpeed = 12f;
    public float gravity = -20f;

    [Header("Shooting")]
    public Transform firePoint;          // จุดปลายกระบอกปืน (Empty GameObject)
    public GameObject bulletPrefab;      // กระสุน (ต้องมี Rigidbody) ไม่ใส่ก็ได้
    public float fireRate = 0.3f;        // ยิงได้ทุกกี่วินาที
    public float bulletSpeed = 30f;

    [Header("Ammo")]
    public int magazineSize = 12;       // กระสุนต่อแม็ก
    public int reserveAmmo = 48;        // กระสุนสำรอง
    public float reloadTime = 1.8f;     // ให้ใกล้เคียงความยาวคลิปรีโหลด
    public int currentAmmo;

    [Header("Crosshair")]
    public Texture2D crosshairTexture;
    public float crosshairSize = 34f;
    public float crosshairGap = 5f;
    public float crosshairThickness = 2f;
    public Color crosshairColor = Color.white;

    [Header("References")]
    public Animator animator;
    public Transform cameraTransform;    // ถ้าไม่ใส่ จะใช้ Camera.main

    private CharacterController controller;
    private float verticalVelocity;
    private float nextFireTime;
    private bool isAiming;
    public bool IsAiming => isAiming;
    private bool isReloading;
    public bool IsReloading => isReloading;
    private bool isDead;
    public bool IsDead => isDead;
    private int startReserveAmmo;

    private int upperBodyLayer = -1;
    private int lastAmmo = -1;
    private int lastReserve = -1;
    private bool lastReloading;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsAimingHash = Animator.StringToHash("IsAiming");
    private static readonly int ShootHash = Animator.StringToHash("Shoot");
    private static readonly int ReloadHash = Animator.StringToHash("Reload");


    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        // โค้ดคุมการเคลื่อนที่เอง ไม่ใช้ Root Motion จากท่าทาง
        if (animator != null)
        {
            animator.applyRootMotion = false;
            upperBodyLayer = animator.GetLayerIndex("Upper Body");
        }
        currentAmmo = magazineSize;
        startReserveAmmo = reserveAmmo;
    }

    void OnEnable()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.None;
    }

    void OnDisable()
    {
        Cursor.visible = true;
    }

    void Update()
    {
        if (isDead) return;
        // หากล้องใหม่ทุกเฟรมจนกว่าจะเจอ (กัน error ตอนกล้องยังไม่พร้อม)
        if (cameraTransform == null)
        {
            if (Camera.main == null) return;
            cameraTransform = Camera.main.transform;
        }

        HandleAim();
        HandleMovement();
        HandleReload();
        HandleShoot();
        ReportAmmo();
    }

    void ReportAmmo()
    {
        if (currentAmmo == lastAmmo && reserveAmmo == lastReserve && isReloading == lastReloading) return;

        lastAmmo = currentAmmo;
        lastReserve = reserveAmmo;
        lastReloading = isReloading;
        GameEvents.PlayerAmmoChanged(currentAmmo, reserveAmmo, isReloading);
    }

    // 1) เล็งปืน
    void HandleAim()
    {
        isAiming = true;
        animator.SetBool(IsAimingHash, true);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.None;
    }

    // 2) ยืนปกติ / เดิน / วิ่ง
    void HandleMovement()
    {


        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(h, 0f, v).normalized;

        // ทิศทางอิงตามกล้อง
        Vector3 camForward = CameraForwardOnGround();
        Vector3 camRight = CameraRightOnGround();

        Vector3 moveDir = camForward * input.z + camRight * input.x;
        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

        bool hasInput = input.sqrMagnitude > 0.01f;
        float currentSpeed = hasInput ? moveSpeed : 0f;

        // หมุนตัวละคร
        Vector3 faceDir = isAiming ? AimDirectionOnGround() : moveDir;
        if (isAiming || hasInput)
        {
            if (faceDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(faceDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }
        }

        // แรงโน้มถ่วง
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = moveDir * currentSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        // ส่งความเร็วให้ Animator (damp ให้ท่าเปลี่ยนนุ่มๆ)
        animator.SetFloat(SpeedHash, currentSpeed, 0.1f, Time.deltaTime);

        // แปลงทิศเดินให้เป็นทิศ "ซ้าย/ขวา/หน้า/หลัง" เทียบกับตัวละคร
        // (moveDir เป็น normalized อยู่แล้ว ถ้าไม่กดปุ่มจะเป็น 0)
        Vector3 localDir = transform.InverseTransformDirection(moveDir);

    }

    Vector3 CameraForwardOnGround()
    {
        Vector3 dir = cameraTransform.forward;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f)
        {
            dir = cameraTransform.up;
            dir.y = 0f;
        }

        return dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector3.forward;
    }

    Vector3 CameraRightOnGround()
    {
        Vector3 dir = cameraTransform.right;
        dir.y = 0f;
        return dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector3.right;
    }

    Vector3 AimDirectionOnGround()
    {
        Camera cam = cameraTransform.GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
        if (cam == null) return Vector3.zero;

        Plane ground = new Plane(Vector3.up, transform.position);
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        float hit;
        if (!ground.Raycast(ray, out hit)) return Vector3.zero;

        Vector3 dir = ray.GetPoint(hit) - transform.position;
        dir.y = 0f;
        return dir;
    }

    // 3) ยิงปืน
    void HandleShoot()
    {
        if (!isAiming || isReloading) return;

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            // กระสุนหมด -> รีโหลดอัตโนมัติ
            if (currentAmmo <= 0)
            {
                StartReload();
                return;
            }

            nextFireTime = Time.time + fireRate;
            currentAmmo--;
            animator.SetTrigger(ShootHash);
            SpawnBullet();
        }
    }

    // 4) รีโหลด
    void HandleReload()
    {
        if (Input.GetKeyDown(KeyCode.R))
            StartReload();
    }

    void StartReload()
    {
        if (isReloading) return;
        if (currentAmmo >= magazineSize) return;   // แม็กเต็มแล้ว
        if (reserveAmmo <= 0)
        {
            if (currentAmmo <= 0) SfxLibrary.OutOfAmmo();
            return;   // ไม่มีกระสุนสำรอง
        }

        StartCoroutine(ReloadRoutine());
    }

    System.Collections.IEnumerator ReloadRoutine()
    {
        isReloading = true;
        animator.SetTrigger(ReloadHash);
        SfxLibrary.PlayerReload();

        yield return new WaitForSeconds(reloadTime);

        int load = Mathf.Min(magazineSize - currentAmmo, reserveAmmo);
        currentAmmo += load;
        reserveAmmo -= load;

        isReloading = false;
    }


    void SpawnBullet()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = firePoint.forward * bulletSpeed; // Unity 6; ถ้า Unity 2022 ใช้ rb.velocity
        Destroy(bullet, 5f);
    }

    public void OnDeath()
    {
        isDead = true;
        isAiming = false;
        isReloading = false;
        StopAllCoroutines(); // ยกเลิกการรีโหลดที่ค้างอยู่

        animator.SetBool(IsAimingHash, false);
        animator.SetFloat(SpeedHash, 0f);

        if (upperBodyLayer >= 0) animator.SetLayerWeight(upperBodyLayer, 0f);
    }

    // เรียกจาก PlayerRespawn ตอนเกิดใหม่
    public void OnRespawn()
    {
        Debug.Log("OnRespawn called");
        isDead = false;
        verticalVelocity = 0f;
        nextFireTime = 0f;
        currentAmmo = magazineSize;
        reserveAmmo = startReserveAmmo;

        if (upperBodyLayer >= 0) animator.SetLayerWeight(upperBodyLayer, 1f);

        HealZone.ResetAll();
    }

    void OnGUI()
    {
        DrawCrosshair();
    }

    void DrawCrosshair()
    {
        Vector3 m = Input.mousePosition;
        float x = m.x;
        float y = Screen.height - m.y;

        GUI.color = crosshairColor;

        if (crosshairTexture != null)
        {
            float half = crosshairSize * 0.5f;
            GUI.DrawTexture(new Rect(x - half, y - half, crosshairSize, crosshairSize), crosshairTexture);
        }
        else
        {
            float len = crosshairSize * 0.5f;
            float gap = crosshairGap;
            float t = crosshairThickness;
            Texture2D w = Texture2D.whiteTexture;

            GUI.DrawTexture(new Rect(x - len, y - t * 0.5f, len - gap, t), w);
            GUI.DrawTexture(new Rect(x + gap, y - t * 0.5f, len - gap, t), w);
            GUI.DrawTexture(new Rect(x - t * 0.5f, y - len, t, len - gap), w);
            GUI.DrawTexture(new Rect(x - t * 0.5f, y + gap, t, len - gap), w);
        }

        GUI.color = Color.white;
    }
}