using System.Collections;
using UnityEngine;

/// <summary>
/// ปิดบังห้องจนกว่าผู้เล่นจะเดินเข้ามา (Cube ค่อยๆ จางหาย)
/// ใช้กับ Object ว่างที่มี BoxCollider (Is Trigger) ครอบทั้งห้อง
/// </summary>
[RequireComponent(typeof(Collider))]
public class RoomFog : MonoBehaviour
{
    [Header("ตัวปิดบัง")]
    public GameObject fogCover;                 // Cube สีดำคลุมห้อง
    public float fadeTime = 1.0f;               // เวลาจางหาย (วินาที)
    public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("ศัตรู / ของในห้อง")]
    public GameObject[] hiddenObjects;
    public bool disableUntilRevealed = true;    // true = ปิด SetActive จนกว่าจะเข้าห้อง

    [Header("ตัวเลือก")]
    public bool hideAgainOnExit = false;
    public string playerTag = "Player";

    private bool revealed;
    private Renderer[] fogRenderers;
    private Material[] fogMaterials;
    private float[] baseAlpha;
    private Coroutine fadeRoutine;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // URP/HDRP
    static readonly int ColorId = Shader.PropertyToID("_Color");         // Built-in

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;

        if (fogCover != null)
        {
            foreach (var c in fogCover.GetComponentsInChildren<Collider>())
                c.enabled = false;

            fogRenderers = fogCover.GetComponentsInChildren<Renderer>();
            fogMaterials = new Material[fogRenderers.Length];
            baseAlpha = new float[fogRenderers.Length];

            for (int i = 0; i < fogRenderers.Length; i++)
            {
                fogMaterials[i] = fogRenderers[i].material;   // instance ของ material
                MakeTransparent(fogMaterials[i]);
                baseAlpha[i] = GetAlpha(fogMaterials[i]);
                if (baseAlpha[i] <= 0f) baseAlpha[i] = 1f;
                fogRenderers[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        SetHidden(true);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.transform.root.CompareTag(playerTag)) return;
        if (revealed) return;
        Reveal();
    }

    void OnTriggerExit(Collider other)
    {
        if (!hideAgainOnExit) return;
        if (!other.transform.root.CompareTag(playerTag)) return;
        revealed = false;
        Cover();
    }

    // ---------- เปิด / ปิดบัง ----------
    void Reveal()
    {
        revealed = true;

        foreach (var go in hiddenObjects)
            if (go != null) SetObject(go, true);

        if (fogCover == null) return;
        StartFade(true);
    }

    void Cover()
    {
        foreach (var go in hiddenObjects)
            if (go != null) SetObject(go, false);

        if (fogCover == null) return;
        fogCover.SetActive(true);
        StartFade(false);
    }

    void SetHidden(bool hidden)
    {
        if (fogCover != null)
        {
            fogCover.SetActive(hidden);
            SetFogAlpha(1f);
        }

        foreach (var go in hiddenObjects)
            if (go != null) SetObject(go, !hidden);
    }

    void StartFade(bool fadeOut)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(Fade(fadeOut));
    }

    IEnumerator Fade(bool fadeOut)
    {
        // เริ่มจากค่า alpha ปัจจุบัน (ถ้า fade ค้างอยู่จะต่อเนื่อง ไม่กระตุก)
        float startFactor = GetCurrentFactor();
        float endFactor = fadeOut ? 0f : 1f;

        if (fadeTime <= 0f)
        {
            SetFogAlpha(endFactor);
        }
        else
        {
            float duration = fadeTime * Mathf.Abs(endFactor - startFactor);
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = fadeCurve.Evaluate(Mathf.Clamp01(t / duration));
                SetFogAlpha(Mathf.Lerp(startFactor, endFactor, k));
                yield return null;
            }
            SetFogAlpha(endFactor);
        }

        if (fadeOut) fogCover.SetActive(false);
    }

    // ---------- alpha ----------
    float GetCurrentFactor()
    {
        if (fogMaterials == null || fogMaterials.Length == 0) return 1f;
        return Mathf.Clamp01(GetAlpha(fogMaterials[0]) / baseAlpha[0]);
    }

    void SetFogAlpha(float factor)
    {
        if (fogMaterials == null) return;
        for (int i = 0; i < fogMaterials.Length; i++)
            SetAlpha(fogMaterials[i], baseAlpha[i] * factor);
    }

    static float GetAlpha(Material m)
    {
        if (m.HasProperty(BaseColorId)) return m.GetColor(BaseColorId).a;
        if (m.HasProperty(ColorId)) return m.GetColor(ColorId).a;
        return 1f;
    }

    static void SetAlpha(Material m, float a)
    {
        if (m.HasProperty(BaseColorId))
        {
            Color c = m.GetColor(BaseColorId); c.a = a; m.SetColor(BaseColorId, c);
        }
        if (m.HasProperty(ColorId))
        {
            Color c = m.GetColor(ColorId); c.a = a; m.SetColor(ColorId, c);
        }
    }

    // ตั้ง Material ให้โปร่งใสผ่านโค้ด (ไม่ต้องไปแก้ใน Inspector)
    static void MakeTransparent(Material m)
    {
        // URP / HDRP (Lit, Unlit)
        if (m.HasProperty("_Surface"))
        {
            m.SetFloat("_Surface", 1f);                       // 1 = Transparent
            m.SetFloat("_Blend", 0f);                         // Alpha blend
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        }
        // Built-in Standard
        else if (m.HasProperty("_Mode"))
        {
            m.SetFloat("_Mode", 3f);                          // 3 = Transparent
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON");
            m.EnableKeyword("_ALPHABLEND_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        }
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }

    // ---------- ศัตรู ----------
    void SetObject(GameObject go, bool visible)
    {
        if (disableUntilRevealed)
        {
            go.SetActive(visible);
        }
        else
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>())
                r.enabled = visible;
        }
    }
    // รีเซ็ตห้องกลับเป็นสภาพเริ่มต้น (เรียกตอนผู้เล่นเกิดใหม่)
    public void ResetRoom()
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        revealed = false;
        SetHidden(true);
    }
}