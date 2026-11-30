using UnityEngine;

[RequireComponent(typeof(TrailRenderer))]
public class BulletTracer : MonoBehaviour
{
    [SerializeField] private float speed = 600f;
    [SerializeField] private float maxLifetime = 2f;
    [SerializeField] private ParticleSystem impact;

    private TrailRenderer trail;
    private BulletTracerPool pool;
    private Vector3 target;
    private bool flying;
    private float timer;

    private void Awake()
    {
        trail = GetComponent<TrailRenderer>();
    }

    public void Bind(BulletTracerPool owner)
    {
        pool = owner;
    }

    public void Play(Vector3 from, Vector3 to)
    {
        transform.SetParent(null, true);
        transform.position = from;

        Vector3 dir = to - from;
        if (dir.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(dir);

        target = to;
        timer = 0f;
        flying = true;

        gameObject.SetActive(true);
        if (trail != null) trail.Clear();
    }

    private void Update()
    {
        if (!flying) return;

        timer += Time.deltaTime;
        float step = speed * Time.deltaTime;
        Vector3 toTarget = target - transform.position;

        if (toTarget.sqrMagnitude <= step * step || timer >= maxLifetime)
        {
            Arrive();
            return;
        }

        transform.position += toTarget.normalized * step;
    }

    private void Arrive()
    {
        flying = false;
        transform.position = target;

        if (impact != null) impact.Play();

        float wait = trail != null ? trail.time : 0.1f;
        Invoke(nameof(Despawn), Mathf.Max(wait, 0.02f));
    }

    private void Despawn()
    {
        CancelInvoke();
        if (pool != null) pool.Release(this);
        else gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        CancelInvoke();
        flying = false;
    }
}
