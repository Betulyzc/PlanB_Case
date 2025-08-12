using UnityEngine;
using System.Collections;

[DisallowMultipleComponent]
public sealed class TowerSpot : MonoBehaviour
{
    [Header("Optional")]
    [SerializeField] private Transform placePoint;   
    [SerializeField] private Renderer icon;          
    [SerializeField] private Color available = Color.white;
    [SerializeField] private Color occupied = new(1, 1, 1, 0.25f);

    public bool IsOccupied { get; private set; }
    public Vector3 PlacePosition => placePoint ? placePoint.position : transform.position;

    void OnValidate()
    {
        if (!icon)
            icon = GetComponentInChildren<Renderer>(true);

        ApplyIconState();
    }

    public void MarkPlaced()
    {
        IsOccupied = true;
        ApplyIconState();
    }

    public void OnTowerDestroyed()
    {
        IsOccupied = false;
        ApplyIconState();
    }

    void ApplyIconState()
    {
        if (!icon) return;

        icon.enabled = !IsOccupied;

        if (icon.sharedMaterial && icon.sharedMaterial.HasProperty("_Color"))
            icon.sharedMaterial.color = IsOccupied ? occupied : available;
    }

    public void FlashUnavailable()
    {
        if (!icon) return;

        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        icon.enabled = true;

        Color flashColor = new(1, 0, 0, 0.85f);
        if (icon.material.HasProperty("_Color"))
            icon.material.color = flashColor;

        yield return new WaitForSeconds(0.15f);

        ApplyIconState();
    }
}
