using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Projectile))]
public sealed class ProjectileHitHandler : MonoBehaviour
{
    [SerializeField] LayerMask enemyMask;
    [SerializeField] int damage = 1;

    Projectile projectile;

    void Awake() => projectile = GetComponent<Projectile>();

    // SO'dan ve Tower'dan deðerleri al
    public void ConfigureFrom(ProjectileDataSO data, LayerMask mask)
    {
        damage = Mathf.RoundToInt(data.damage);
        enemyMask = mask;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!projectile.IsArmed) return;
        if (((1 << other.gameObject.layer) & enemyMask) == 0) return;

        if (other.TryGetComponent<IDamageable>(out var dmg))
            dmg.ApplyDamage(projectile.Damage); 

        projectile.Despawn();
    }

}
