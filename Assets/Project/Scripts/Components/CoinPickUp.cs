using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class CoinPickup : MonoBehaviour
{
    [SerializeField] float lifetime = 2f;
    [SerializeField] float rise = 0.25f;
    [SerializeField] float scatterRadius = 0.2f;

    int amount;
    float despawnAt;
    Transform tr;
    PoolService pool;
    CurrencySystem currency;

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col) col.isTrigger = true;
    }

    void Awake()
    {
        tr = transform;
        pool ??= FindFirstObjectByType<PoolService>(FindObjectsInactive.Include);
        currency ??= FindFirstObjectByType<CurrencySystem>(FindObjectsInactive.Include);
    }

    public void Init(int amount, Vector3 dropFrom, CurrencySystem c = null)
    {
        this.amount = amount;
        if (c) currency = c;

        Vector2 rnd = Random.insideUnitCircle * scatterRadius;
        tr.position = new Vector3(dropFrom.x + rnd.x, dropFrom.y + rise, dropFrom.z + rnd.y);
        tr.localRotation = Random.rotationUniform;
        despawnAt = Time.time + lifetime;
    }

    void Update()
    {
        tr.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
        if (Time.time >= despawnAt && pool) pool.Return(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (currency != null) currency.Add(amount);
        if (pool != null) pool.Return(gameObject);
        else Destroy(gameObject);
    }

  
}
