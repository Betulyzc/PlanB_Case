using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class EnemyDamage : MonoBehaviour
{
    [SerializeField, Min(1)] int damagePerTick = 1;
    [SerializeField, Min(0.01f)] float tickInterval = 0.25f;

    float timer;
    readonly Dictionary<Collider, TowerHealth> cache = new();

    void OnTriggerEnter(Collider other)
    {
        if (!cache.ContainsKey(other))
        {
            TowerHealth th = other.GetComponent<TowerHealth>() ?? other.GetComponentInParent<TowerHealth>();
            if (th != null) cache[other] = th;
        }
    }

    void OnTriggerStay(Collider other)
    {
        timer += Time.deltaTime;
        if (timer < tickInterval) return;
        timer = 0f;

        if (cache.TryGetValue(other, out var th))
            th.ApplyDamage(damagePerTick);
    }

    void OnTriggerExit(Collider other)
    {
        if (cache.ContainsKey(other))
            cache.Remove(other);

        timer = 0f;
    }
}
