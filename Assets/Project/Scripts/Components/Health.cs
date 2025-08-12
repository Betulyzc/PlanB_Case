using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class Health : MonoBehaviour, IHealth, IDamageable
{
    [Header("Defaults")]
    [SerializeField, Min(1f)] float defaultMax = 10f;
    [SerializeField, Min(0)] int defaultReward = 5;

    [Header("Drop")]
    [SerializeField] GameObject coinPrefab;
    [SerializeField] bool giveDirectGoldAlso = false;

    public float Current { get; private set; }
    public float Max { get; private set; }
    public bool IsDead => Current <= 0f;

    public event Action<Health> Died;
    public event Action<float, float> Changed;

    int reward;
    CurrencySystem currency;
    PoolService pool;

    void Awake()
    {
        pool ??= FindFirstObjectByType<PoolService>(FindObjectsInactive.Include);
        currency ??= FindFirstObjectByType<CurrencySystem>(FindObjectsInactive.Include);
    }

    void OnEnable()
    {
        if (Max <= 0f)
        {
            Max = defaultMax;
            reward = defaultReward;
        }
        ResetHP();
    }

    public void Configure(float max, int rewardGold, CurrencySystem c = null)
    {
        Max = Mathf.Max(1f, max);
        reward = Mathf.Max(0, rewardGold);
        currency = c ?? currency;
        ResetHP();
    }

    public void Apply(float dmg) => ApplyDamage(dmg);

    public void ApplyDamage(float amt)
    {
        if (IsDead || amt <= 0f) return;

        Current = Mathf.Max(0f, Current - amt);
        Changed?.Invoke(Current, Max);

        if (Current <= 0f)
            DoDeath(true);
    }

    public void KillNoReward()
    {
        if (IsDead) return;
        Current = 0f;
        Changed?.Invoke(Current, Max);
        DoDeath(false);
    }

    void ResetHP()
    {
        Current = Max;
        Changed?.Invoke(Current, Max);
    }

    void DoDeath(bool giveReward)
    {
        if (giveReward && reward > 0 && currency != null)
        {
            if (giveDirectGoldAlso) currency.Add(reward);

            if (coinPrefab && pool)
            {
                var spawnPos = transform.position + Vector3.up * 0.25f;
                var coin = pool.Spawn(coinPrefab, spawnPos, Quaternion.identity);

                if (!coin.TryGetComponent(out CoinPickup pickup))
                    pickup = coin.GetComponentInChildren<CoinPickup>(true);

                if (pickup != null)
                    pickup.Init(reward, spawnPos, currency);
                else
                    Debug.LogError($"[Health] Coin prefab’ýnda CoinPickup yok: {coinPrefab.name}");
            }
        }

        Died?.Invoke(this);

        if (pool != null)
            pool.Return(gameObject);
        else
            Destroy(gameObject);
    }
}
