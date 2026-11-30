using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [Header("การยิง")]
    [SerializeField] private Camera cam;               // ว่างได้ จะใช้ Main Camera เอง
    [SerializeField] private int damage = 40;          // ดาเมจต่อนัด
    [SerializeField] private float range = 100f;       // ระยะยิง นับจากปากกระบอก ไม่ใช่จากกล้อง
    [SerializeField] private float fireRate = 0.2f;    // เว้นกี่วินาทีต่อนัด
    [SerializeField] private LayerMask hitMask = ~0;   // ต้องรวมเลเยอร์กำแพง ไม่งั้นกระสุนทะลุ

    [Header("กระสุน")]
    [SerializeField] private Transform muzzle;

    [Header("แสงวาบตอนยิง (ไม่ใส่ก็ได้)")]
    [SerializeField] private Light muzzleLight;
    [SerializeField] private float flashTime = 0.05f;

    private float nextFireTime;
    private bool aimingAtTarget;
    private Transform playerRoot;
    private PlayerController owner;
    public bool AimingAtTarget => aimingAtTarget;

    private Vector3 MuzzlePos => muzzle != null ? muzzle.position : transform.position;

    private void Start()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null)
            Debug.LogError("Gun: ไม่เจอกล้อง ให้ตั้ง Tag ของกล้องเป็น MainCamera", this);

        if (muzzleLight != null) muzzleLight.enabled = false;
        if (muzzle == null) muzzle = transform;

        owner = GetComponentInParent<PlayerController>();
        playerRoot = owner != null ? owner.transform : null;
    }

    private void Update()
    {
        if (cam == null || Mouse.current == null) return;
        if (owner != null && (owner.IsReloading || owner.IsDead)) return;

        RaycastHit hover;
        aimingAtTarget = TryShotHit(out hover) && hover.collider.GetComponentInParent<Health>() != null;

        if (Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    private Vector3 AimPoint()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore))
            return hit.point;

        Plane ground = new Plane(Vector3.up, MuzzlePos);
        float d;
        if (ground.Raycast(ray, out d)) return ray.GetPoint(d);

        return MuzzlePos + transform.forward * range;
    }

    private Vector3 ShotDirection()
    {
        Vector3 dir = AimPoint() - MuzzlePos;
        dir.y = 0f;
        return dir.sqrMagnitude > 0.0001f ? dir.normalized : transform.forward;
    }

    private bool TryShotHit(out RaycastHit best)
    {
        best = default(RaycastHit);

        RaycastHit[] hits = Physics.RaycastAll(MuzzlePos, ShotDirection(), range, hitMask,
                                               QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        bool found = false;

        for (int i = 0; i < hits.Length; i++)
        {
            if (playerRoot != null && hits[i].collider.transform.IsChildOf(playerRoot)) continue;
            if (hits[i].distance >= nearest) continue;

            nearest = hits[i].distance;
            best = hits[i];
            found = true;
        }
        return found;
    }

    private void Shoot()
    {
        if (muzzleLight != null) StartCoroutine(Flash());
        SfxLibrary.PlayerShoot();

        Vector3 start = MuzzlePos;

        RaycastHit hit;
        if (!TryShotHit(out hit))
        {
            BulletTracerPool.Fire(start, start + ShotDirection() * range);
            return;
        }

        BulletTracerPool.Fire(start, hit.point);

        Health target = hit.collider.GetComponentInParent<Health>();
        if (target == null) return;

        target.TakeDamage(damage);
    }

    private IEnumerator Flash()
    {
        muzzleLight.enabled = true;
        yield return new WaitForSeconds(flashTime);
        muzzleLight.enabled = false;
    }
}
