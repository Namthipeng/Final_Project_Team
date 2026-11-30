using System.Collections.Generic;
using UnityEngine;

public class BulletTracerPool : MonoBehaviour
{
    public static BulletTracerPool Instance { get; private set; }

    [SerializeField] private BulletTracer prefab;
    [SerializeField] private int prewarm = 24;
    [SerializeField] private int maxSize = 128;

    private readonly Queue<BulletTracer> idle = new Queue<BulletTracer>();
    private int created;

    public int IdleCount { get { return idle.Count; } }
    public int CreatedCount { get { return created; } }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (prefab == null) return;
        for (int i = 0; i < prewarm; i++) idle.Enqueue(Build());
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private BulletTracer Build()
    {
        BulletTracer t = Instantiate(prefab, transform);
        t.gameObject.SetActive(false);
        t.Bind(this);
        created++;
        return t;
    }

    public static void Fire(Vector3 from, Vector3 to)
    {
        if (Instance == null) return;
        Instance.Spawn(from, to);
    }

    public void Spawn(Vector3 from, Vector3 to)
    {
        if (prefab == null) return;

        BulletTracer t = null;
        if (idle.Count > 0) t = idle.Dequeue();
        else if (created < maxSize) t = Build();
        if (t == null) return;

        t.Play(from, to);
    }

    public void Release(BulletTracer t)
    {
        if (t == null) return;
        t.gameObject.SetActive(false);
        t.transform.SetParent(transform, false);
        idle.Enqueue(t);
    }
}
