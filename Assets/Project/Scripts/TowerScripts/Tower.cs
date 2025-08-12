using UnityEngine;

[DisallowMultipleComponent]
public sealed class Tower : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private TowerDataSO data;

    [Header("Refs")]
    [SerializeField] private Transform[] muzzles;   
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private PoolService pool;

    float cooldown;
    static readonly Collider[] hits = new Collider[16];

    void OnValidate()
    {
        if (!pool) pool = FindFirstObjectByType<PoolService>(FindObjectsInactive.Include);

        if (muzzles == null || muzzles.Length == 0)
        {
            var list = new System.Collections.Generic.List<Transform>();
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith("Muzzle")) list.Add(t);
            if (list.Count > 0) muzzles = list.ToArray();
        }
    }

    void Awake()
    {
        if (!pool) pool = FindFirstObjectByType<PoolService>();
        if (muzzles == null || muzzles.Length == 0) muzzles = new[] { transform };
    }

    void Update()
    {
        var proj = data ? data.projectile : null;
        if (!proj || !proj.prefab) return;

        if (cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
            return;
        }

        Vector3 selfPos = transform.position;
        int n = Physics.OverlapSphereNonAlloc(selfPos, data.range, hits, enemyMask);
        if (n <= 0) return;

        Transform target = null; float best = float.MaxValue;
        for (int i = 0; i < n; i++)
        {
            var c = hits[i];
            if (!c) continue;
            var t = c.transform;
            float d2 = (t.position - selfPos).sqrMagnitude;
            if (d2 < best) { best = d2; target = t; }
        }
        if (!target) return;

        Transform mz = muzzles[0]; float md = float.MaxValue;
        Vector3 tp = target.position;
        for (int i = 0; i < muzzles.Length; i++)
        {
            var m = muzzles[i];
            if (!m) continue;
            float d = (tp - m.position).sqrMagnitude;
            if (d < md) { md = d; mz = m; }
        }

        Vector3 dir = (tp - mz.position).normalized;
        Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);

  
        GameObject go = pool
            ? pool.Spawn(proj.prefab, mz.position, rot)
            : Instantiate(proj.prefab, mz.position, rot);

        if (go.TryGetComponent<Projectile>(out var prj))
        {
            prj.Configure(proj, pool);
            prj.Launch(dir); 
        }

        cooldown = 1f / Mathf.Max(0.0001f, data.fireRate);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, data ? data.range : 6f);
    }
}
