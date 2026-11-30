using UnityEngine;
using Unity.Cinemachine;

[AddComponentMenu("Cinemachine/Room Camera Confiner")]
public class RoomCameraConfiner : CinemachineExtension
{
    public static RoomCameraConfiner Active { get; private set; }

    [SerializeField] private Collider levelBounds;
    [SerializeField] private bool useRoomBounds = true;
    [SerializeField] private float padding = 0f;
    [SerializeField] private float blendTime = 0.45f;
    [SerializeField] private bool clampX = true;
    [SerializeField] private bool clampZ = true;

    private Bounds level;
    private bool hasLevel;
    private Bounds room;
    private bool hasRoom;
    private RoomBounds roomOwner;
    private Vector3 smoothedCorrection;

    public bool HasLevel { get { return hasLevel; } }
    public bool HasRoom { get { return hasRoom; } }
    public Bounds Level { get { return level; } }
    public Bounds Room { get { return room; } }
    public bool UseRoomBounds { get { return useRoomBounds; } }

    protected override void OnEnable()
    {
        base.OnEnable();
        Active = this;
        hasRoom = false;
        roomOwner = null;
        smoothedCorrection = Vector3.zero;
        RefreshLevel();
    }

    public void RefreshLevel()
    {
        if (levelBounds == null) { hasLevel = false; return; }
        level = WorldBounds(levelBounds);
        hasLevel = true;
    }

    public static void SetRoom(RoomBounds owner, Bounds bounds)
    {
        if (Active == null || !Active.useRoomBounds) return;
        Active.roomOwner = owner;
        Active.room = bounds;
        Active.hasRoom = true;
    }

    public static void ClearRoom(RoomBounds owner)
    {
        if (Active == null) return;
        if (owner != null && Active.roomOwner != owner) return;
        Active.roomOwner = null;
        Active.hasRoom = false;
    }

    private void ValidateRoom(Transform target)
    {
        if (!useRoomBounds || target == null) return;

        Vector3 p = target.position;
        if (hasRoom && Contains(room, p)) return;

        for (int i = 0; i < RoomBounds.All.Count; i++)
        {
            RoomBounds rb = RoomBounds.All[i];
            if (rb == null || rb.Source == null) continue;

            Bounds b = WorldBounds(rb.Source);
            if (!Contains(b, p)) continue;

            roomOwner = rb;
            room = b;
            hasRoom = true;
            return;
        }

        roomOwner = null;
        hasRoom = false;
    }

    private static bool Contains(Bounds b, Vector3 p)
    {
        const float tolerance = 2f;
        return p.x >= b.min.x - tolerance && p.x <= b.max.x + tolerance
            && p.z >= b.min.z - tolerance && p.z <= b.max.z + tolerance;
    }

    public static Bounds WorldBounds(Collider c)
    {
        if (c.enabled && c.gameObject.activeInHierarchy) return c.bounds;

        BoxCollider box = c as BoxCollider;
        if (box == null) return c.bounds;

        Transform t = box.transform;
        Vector3 size = Vector3.Scale(box.size, t.lossyScale);
        return new Bounds(t.TransformPoint(box.center),
                          new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z)));
    }

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Finalize) return;

        ValidateRoom(vcam != null ? vcam.Follow : null);

        if (!hasLevel && !hasRoom) return;

        Vector3 pos = state.RawPosition;
        Bounds outer = hasLevel ? level : room;

        float halfZ;
        if (state.Lens.Orthographic)
        {
            halfZ = state.Lens.OrthographicSize;
        }
        else
        {
            float height = Mathf.Max(pos.y - outer.min.y, 0.01f);
            halfZ = height * Mathf.Tan(state.Lens.FieldOfView * 0.5f * Mathf.Deg2Rad);
        }
        float halfX = halfZ * state.Lens.Aspect;

        Vector3 clamped = pos;
        if (clampX) clamped.x = ClampAxis(pos.x, halfX, outer.min.x, outer.max.x, outer.center.x,
                                          hasRoom, room.min.x, room.max.x);
        if (clampZ) clamped.z = ClampAxis(pos.z, halfZ, outer.min.z, outer.max.z, outer.center.z,
                                          hasRoom, room.min.z, room.max.z);

        Vector3 correction = clamped - pos;

        if (blendTime > 0.001f && deltaTime > 0f)
        {
            float k = 1f - Mathf.Exp(-deltaTime / blendTime);
            smoothedCorrection = Vector3.Lerp(smoothedCorrection, correction, k);
        }
        else
        {
            smoothedCorrection = correction;
        }

        state.RawPosition = pos + smoothedCorrection;
    }

    private float ClampAxis(float value, float half, float outerMin, float outerMax, float outerCentre,
                            bool roomActive, float roomMin, float roomMax)
    {
        float lo = outerMin + half + padding;
        float hi = outerMax - half - padding;

        if (roomActive)
        {
            float rLo = roomMin + half + padding;
            float rHi = roomMax - half - padding;
            if (rLo <= rHi)
            {
                lo = Mathf.Max(lo, rLo);
                hi = Mathf.Min(hi, rHi);
            }
        }

        if (lo > hi) return outerMin + half + padding > outerMax - half - padding
                            ? outerCentre
                            : Mathf.Clamp(value, outerMin + half + padding, outerMax - half - padding);
        return Mathf.Clamp(value, lo, hi);
    }

    private void OnDrawGizmosSelected()
    {
        if (!hasLevel && levelBounds != null) { level = WorldBounds(levelBounds); hasLevel = true; }
        if (hasLevel)
        {
            Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.9f);
            Gizmos.DrawWireCube(level.center, level.size);
        }
        if (hasRoom)
        {
            Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.9f);
            Gizmos.DrawWireCube(room.center, room.size);
        }
    }
}
