using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineImpulseSource))]
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [SerializeField] private float velocityScale = 8f;

    private CinemachineImpulseSource source;

    private void Awake()
    {
        Instance = this;
        source = GetComponent<CinemachineImpulseSource>();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Shake(float shakePower = 0.08f, float shakeDuration = 0.1f)
    {
        if (source == null) return;

        source.ImpulseDefinition.ImpulseDuration = Mathf.Max(shakeDuration, 0.02f);

        Vector2 dir = Random.insideUnitCircle;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;
        dir.Normalize();

        source.GenerateImpulseWithVelocity(new Vector3(dir.x, dir.y, 0f) * shakePower * velocityScale);
    }
}
