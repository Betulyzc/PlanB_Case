using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DisallowMultipleComponent]
public sealed class PlacementSystem : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] Camera cam;
    [SerializeField] LayerMask towerSpotMask;
    [SerializeField] Transform towerRoot;
    [SerializeField, Min(0f)] float rayDistance = 500f;

    [Header("Build Data (seçili kule)")]
    [SerializeField] TowerDataSO selectedTower;

    [Header("Refs")]
    [SerializeField] CurrencySystem currency;
    [SerializeField] BuildSelectionUI buildPanel;

    TowerSpot hovered;
    TowerSpot pendingSpot;

    void Awake()
    {
        cam = cam ? cam : Camera.main;
        towerRoot = towerRoot ? towerRoot : GameObject.Find("TowerRoot")?.transform;
        currency = currency ? currency : FindFirstObjectByType<CurrencySystem>();
        buildPanel = buildPanel ? buildPanel : FindFirstObjectByType<BuildSelectionUI>(FindObjectsInactive.Include);
    }

    void Update()
    {
        UpdateHover();

#if ENABLE_INPUT_SYSTEM
        if (TryGetClick(out var pos)) HandleClick(pos);
#else
        if (Input.GetMouseButtonDown(0)) HandleClick(Input.mousePosition);
#endif
    }

    void UpdateHover()
    {
        var ray = cam.ScreenPointToRay(GetPointerPos());
        if (Physics.Raycast(ray, out var hit, rayDistance, towerSpotMask, QueryTriggerInteraction.Collide))
        {
            if (hit.collider.TryGetComponentInParent(out TowerSpot spot) && !spot.IsOccupied)
            {
                hovered = spot;
                return;
            }
        }
        hovered = null;
    }

#if ENABLE_INPUT_SYSTEM
    bool TryGetClick(out Vector2 pos)
    {
        pos = default;
        var ts = Touchscreen.current;
        if (ts != null)
        {
            var t = ts.primaryTouch;
            if (t.press.wasPressedThisFrame) { pos = t.position.ReadValue(); return true; }
        }
        var ms = Mouse.current;
        if (ms != null && ms.leftButton.wasPressedThisFrame)
        { pos = ms.position.ReadValue(); return true; }
        return false;
    }

    Vector2 GetPointerPos()
    {
        var ts = Touchscreen.current;
        if (ts != null) return ts.primaryTouch.position.ReadValue();
        var ms = Mouse.current;
        return ms != null ? ms.position.ReadValue() : Vector2.zero;
    }
#else
    Vector2 GetPointerPos() => (Vector2)Input.mousePosition;
#endif

    void HandleClick(Vector2 screenPos)
    {
        var ray = cam.ScreenPointToRay(screenPos);
        if (!Physics.Raycast(ray, out var hit, rayDistance, towerSpotMask, QueryTriggerInteraction.Collide))
            return;

        if (!hit.collider.TryGetComponentInParent(out TowerSpot spot) || spot.IsOccupied)
            return;

        pendingSpot = spot;
        buildPanel?.Show();
    }

    public void SetSelectedTower(TowerDataSO data) => selectedTower = data;

    public bool TryPlaceSelected()
    {
        if (!pendingSpot) { Debug.Log("Build FAILED: pendingSpot is null"); return false; }
        if (!selectedTower) { Debug.Log("Build FAILED: selectedTower is null"); return false; }

        if (currency && !currency.TrySpend(selectedTower.cost))
        {
            Debug.Log("Build FAILED: not enough gold");
            HUDBinder.Instance?.ShowToast("Yetersiz para!");
            return false;
        }

        var rot = selectedTower.prefab.transform.rotation;
        var parent = towerRoot ? towerRoot : pendingSpot.transform;
        var towerGO = Instantiate(selectedTower.prefab, pendingSpot.PlacePosition, rot, parent);

        var th = towerGO.GetComponent<TowerHealth>() ?? towerGO.GetComponentInChildren<TowerHealth>(true);
        if (th)
        {
            th.Init(pendingSpot);
            th.SetMaxHP(selectedTower.maxHP);
        }
        else
        {
            Debug.LogWarning($"[{nameof(PlacementSystem)}] Tower prefab '{selectedTower.prefab.name}' üzerinde TowerHealth yok.");
        }

        pendingSpot.MarkPlaced();
        pendingSpot = null;
        buildPanel?.Hide();
        return true;
    }

    public void CancelPlacement()
    {
        pendingSpot = null;
        buildPanel?.Hide();
    }
}

static class ColliderExtensions
{
    public static bool TryGetComponentInParent<T>(this Collider col, out T component) where T : Component
    {
        component = col.GetComponent<T>();
        if (component) return true;
        component = col.GetComponentInParent<T>();
        return component;
    }
}
