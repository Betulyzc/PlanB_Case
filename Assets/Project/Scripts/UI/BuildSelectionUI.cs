using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class BuildSelectionUI : MonoBehaviour
{
    [Header("UI Roots")]
    [SerializeField] GameObject root;
    [SerializeField] TMP_Text basicCostText;
    [SerializeField] TMP_Text proCostText;

    [Header("Data")]
    [SerializeField] TowerDataSO basicTower;
    [SerializeField] TowerDataSO proTower;

    [Header("Refs")]
    [SerializeField] PlacementSystem placer;

    [Header("Behavior")]
    [SerializeField] bool autoBuildOnPick = true; // seçince direkt kur

    void Awake()
    {
        if (!root) root = gameObject;
        if (!placer) placer = FindFirstObjectByType<PlacementSystem>(FindObjectsInactive.Include);
        RefreshTexts();
        root.SetActive(false);
    }

    public void Show()
    {
        RefreshTexts();
        root.SetActive(true);
    }

    public void Hide() => root.SetActive(false);

    void RefreshTexts()
    {
        if (basicCostText) basicCostText.text = basicTower ? $"Cost: {basicTower.cost}" : "-";
        if (proCostText) proCostText.text = proTower ? $"Cost: {proTower.cost}" : "-";
    }

    public void PickBasic() => Pick(basicTower);
    public void PickPro() => Pick(proTower);

    void Pick(TowerDataSO tower)
    {
        if (!placer || !tower) return;

        placer.SetSelectedTower(tower);
        if (autoBuildOnPick && placer.TryPlaceSelected())
            Hide();
    }

    public void Build()
    {
        if (placer && placer.TryPlaceSelected())
            Hide();
    }

    public void Cancel()
    {
        Hide();
        placer?.CancelPlacement();
    }
}
