using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public sealed class MobileLookEverywhere : MonoBehaviour
{
    [Header("HUD (Screen Space OVERLAY önerilir)")]
    [SerializeField] private Canvas[] hudCanvases;
    [SerializeField] private CanvasScaler[] hudScalers;

    [SerializeField] private Vector2 referenceResolution = new Vector2(1080, 1920);
    [Range(0f, 1f)][SerializeField] private float matchHeight = 1f; 

    [Header("Safe Area (yalnýz HUD kökü)")]
    [SerializeField] private RectTransform safeAreaRoot;

    [Header("Debug")]
    [SerializeField] private bool logCanvasSummary = false;

    private int lastW, lastH;

    void Awake()
    {
        ApplyHUDProfile();
        ApplySafeArea();
        CacheSize();

        if (logCanvasSummary) LogCanvasSummary();
    }

    void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH)
        {
            ApplyHUDProfile();
            ApplySafeArea();
            CacheSize();
        }
    }

    void CacheSize()
    {
        lastW = Screen.width;
        lastH = Screen.height;
    }

    static bool IsScreenSpace(Canvas c)
        => c && (c.renderMode == RenderMode.ScreenSpaceOverlay || c.renderMode == RenderMode.ScreenSpaceCamera);

    void ApplyHUDProfile()
    {
        foreach (var c in hudCanvases)
        {
            if (!c) continue;

            if (c.renderMode != RenderMode.WorldSpace)
            {
                c.renderMode = RenderMode.ScreenSpaceOverlay;
                c.worldCamera = null;
            }
        }

        foreach (var cs in hudScalers)
        {
            if (!cs) continue;

            var c = cs.GetComponent<Canvas>();
            if (!IsScreenSpace(c)) continue;

            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = referenceResolution;
            cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            cs.matchWidthOrHeight = matchHeight;
        }
    }

    void ApplySafeArea()
    {
        if (!safeAreaRoot) return;

        var rootCanvas = safeAreaRoot.GetComponentInParent<Canvas>();
        if (!IsScreenSpace(rootCanvas)) return;

#if UNITY_ANDROID || UNITY_IOS
        Rect safe = Screen.safeArea;
        var root = safeAreaRoot.parent as RectTransform;
        if (!root) return;

        Vector2 min = safe.position;
        Vector2 max = safe.position + safe.size;
        min.x /= root.rect.width;  min.y /= root.rect.height;
        max.x /= root.rect.width;  max.y /= root.rect.height;

        safeAreaRoot.anchorMin = min;
        safeAreaRoot.anchorMax = max;
        safeAreaRoot.offsetMin = Vector2.zero;
        safeAreaRoot.offsetMax = Vector2.zero;
#else
        safeAreaRoot.anchorMin = Vector2.zero;
        safeAreaRoot.anchorMax = Vector2.one;
        safeAreaRoot.offsetMin = Vector2.zero;
        safeAreaRoot.offsetMax = Vector2.zero;
#endif
    }

    void LogCanvasSummary()
    {
        var all = FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var c in all)
        {
            var scaler = c.GetComponent<CanvasScaler>();
            Debug.Log($"[Canvas] {c.name} | mode={c.renderMode} | scaler={(scaler ? "yes" : "no")}");
        }
    }
}
