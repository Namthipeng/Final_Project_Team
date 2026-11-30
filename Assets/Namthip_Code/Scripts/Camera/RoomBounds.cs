using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[AddComponentMenu("Cinemachine/Room Bounds")]
public class RoomBounds : MonoBehaviour
{
    public static readonly List<RoomBounds> All = new List<RoomBounds>();

    [SerializeField] private string playerTag = "Player";
    [SerializeField] private Collider boundsSource;

    public Collider Source
    {
        get { return boundsSource != null ? boundsSource : GetComponent<Collider>(); }
    }

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnEnable()
    {
        if (!All.Contains(this)) All.Add(this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.transform.root.CompareTag(playerTag)) return;
        RoomCameraConfiner.SetRoom(this, RoomCameraConfiner.WorldBounds(Source));
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.transform.root.CompareTag(playerTag)) return;
        RoomCameraConfiner.ClearRoom(this);
    }

    private void OnDisable()
    {
        All.Remove(this);
        RoomCameraConfiner.ClearRoom(this);
    }

    private void OnDrawGizmosSelected()
    {
        Collider c = Source;
        if (c == null) return;
        Gizmos.color = new Color(1f, 0.25f, 0.25f, 0.9f);
        Gizmos.DrawWireCube(c.bounds.center, c.bounds.size);
    }
}
