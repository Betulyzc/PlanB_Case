using System;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public sealed class TowerHealth : MonoBehaviour
{
    [Header("HP Ayarlarý")]
    [SerializeField, Min(1)] private int maxHP = 10;
    [SerializeField] private TowerDataSO towerData;
    [SerializeField] private bool isBase = false;

    public bool IsBase => isBase;

    [Header("Olaylar")]
    [SerializeField] private UnityEvent onDeath;
    [SerializeField] private PoolService pool;

    public int Current => hp;
    public int Max => maxHP;
    public event Action<int, int> OnHealthChanged;

    int hp;
    TowerSpot ownerSpot;

    public void Init(TowerSpot spot) => ownerSpot = spot;

    public void SetMaxHP(int value)
    {
        maxHP = Mathf.Max(1, value);
        ResetHP();
    }

    void OnValidate()
    {
        if (!pool)
            pool = FindFirstObjectByType<PoolService>(FindObjectsInactive.Include);
    }

    void Awake()
    {
        if (towerData)
            maxHP = Mathf.Max(1, towerData.maxHP);

        ResetHP();
    }

    public void ApplyDamage(int amount)
    {
        if (hp <= 0 || amount <= 0) return;

        hp = Mathf.Max(0, hp - amount);
        OnHealthChanged?.Invoke(hp, maxHP);

        if (hp <= 0)
            Die();
    }

    void ResetHP()
    {
        hp = maxHP;
        OnHealthChanged?.Invoke(hp, maxHP);
    }

    void Die()
    {
        onDeath?.Invoke();
        ownerSpot?.OnTowerDestroyed();

        if (isBase)
            GameOverUI.Instance?.Lose("Ana kule yok edildi!");

        if (pool)
            pool.Return(gameObject);
        else
            Destroy(gameObject);
    }
}
