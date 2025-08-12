using UnityEngine;

[DisallowMultipleComponent]
public sealed class ProTower : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private TowerDataSO data;

    [Header("Aiming")]
    [SerializeField] private Transform rotatingPart;
    [SerializeField, Min(0f)] private float turnSpeed = 360f;
    [SerializeField, Min(0f)] private float fireAngleTolerance = 8f;

    [Header("Targeting & Lead")]
    [SerializeField] private bool resetCooldownOnTargetChange = true;
    [SerializeField] private bool useLead = true;
    [SerializeField, Min(0f)] private float leadMaxSeconds = 0.7f;
    [SerializeField, Min(0f)] private float velocitySmoothing = 10f;

    [Header("Refs")]
    [SerializeField] private Transform[] muzzles;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private PoolService pool;

    [Header("Debug")]
    [SerializeField] private bool debugDraw = false;

    float cooldown;
    static readonly Collider[] hits = new Collider[16];

    Transform currentTarget;
    Vector3 targetVelocity;
    Vector3 lastTargetPos;
    bool hasLastPos;

    void OnValidate()
    {
        if (!rotatingPart) rotatingPart = transform;
        if (!pool) pool = FindFirstObjectByType<PoolService>(FindObjectsInactive.Include);

        if (muzzles == null || muzzles.Length == 0)
        {
            var list = new System.Collections.Generic.List<Transform>();
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name.StartsWith("Muzzle")) list.Add(t);
            muzzles = list.Count > 0 ? list.ToArray() : new[] { transform };
        }
    }

    void Awake()
    {
        if (!rotatingPart) rotatingPart = transform;
        if (!pool) pool = FindFirstObjectByType<PoolService>();
        if (muzzles == null || muzzles.Length == 0) muzzles = new[] { transform };
    }

    void Update()
    {
        var proj = data ? data.projectile : null;
        if (!proj || !proj.prefab) return;

        if (cooldown > 0f) cooldown -= Time.deltaTime;

        var prevTarget = currentTarget;
        currentTarget = AcquireClosestTarget();
        if (!currentTarget) return;

        if (resetCooldownOnTargetChange && prevTarget != currentTarget)
            cooldown = 0f;

        UpdateTargetVelocity(currentTarget);

        var basePos = rotatingPart.position;
        Vector3 flatDir = currentTarget.position - basePos;
        flatDir.y = 0f;
        if (flatDir.sqrMagnitude > 1e-4f)
        {
            var desiredYaw = Quaternion.LookRotation(flatDir.normalized, Vector3.up);
            var yawOnly = Quaternion.Euler(0f, desiredYaw.eulerAngles.y, 0f);
            rotatingPart.rotation = Quaternion.RotateTowards(
                rotatingPart.rotation, yawOnly, turnSpeed * Time.deltaTime);
        }

        Transform mz = GetBestMuzzle(currentTarget);

        Vector3 aimPoint = PredictAimPoint(mz.position, currentTarget.position, targetVelocity);
        Vector3 shootDir = (aimPoint - mz.position).normalized;

        Vector3 fwd = rotatingPart.forward; fwd.y = 0f;
        Vector3 flatToTarget = currentTarget.position - basePos; flatToTarget.y = 0f;
        float aimAngle = Vector3.Angle(fwd.normalized, flatToTarget.normalized);
        if (aimAngle > fireAngleTolerance || cooldown > 0f) return;

        Quaternion rot = Quaternion.LookRotation(shootDir, Vector3.up);
        GameObject go = pool
            ? pool.Spawn(proj.prefab, mz.position, rot)
            : Instantiate(proj.prefab, mz.position, rot);

        if (go.TryGetComponent<Projectile>(out var prj))
        {
            prj.Configure(proj, pool);
            prj.Launch(shootDir, currentTarget);
        }

        if (go.TryGetComponent<ProjectileHitHandler>(out var hit))
            hit.ConfigureFrom(proj, enemyMask);

        cooldown = 1f / Mathf.Max(0.0001f, data.fireRate);
    }

    Transform AcquireClosestTarget()
    {
        float range = data ? data.range : 0f;
        if (range <= 0f) return null;

        int n = Physics.OverlapSphereNonAlloc(transform.position, range, hits, enemyMask);
        if (n <= 0) return null;

        Transform bestT = null; float best = float.MaxValue;
        Vector3 selfPos = transform.position;
        for (int i = 0; i < n; i++)
        {
            var t = hits[i] ? hits[i].transform : null;
            if (!t) continue;
            float d2 = (t.position - selfPos).sqrMagnitude;
            if (d2 < best) { best = d2; bestT = t; }
        }
        return bestT;
    }

    void UpdateTargetVelocity(Transform target)
    {
        if (!target) { targetVelocity = Vector3.zero; hasLastPos = false; return; }

        if (target.TryGetComponent<Rigidbody>(out var rb))
        {
#if UNITY_6000_0_OR_NEWER
            var v = rb.linearVelocity;
#else
            var v = rb.velocity;
#endif
            targetVelocity = Vector3.Lerp(targetVelocity, v, 1f - Mathf.Exp(-velocitySmoothing * Time.deltaTime));
            hasLastPos = false;
            return;
        }

        if (!hasLastPos)
        {
            lastTargetPos = target.position;
            hasLastPos = true;
            targetVelocity = Vector3.zero;
            return;
        }

        var dt = Mathf.Max(Time.deltaTime, 1e-4f);
        var instVel = (target.position - lastTargetPos) / dt;
        targetVelocity = Vector3.Lerp(targetVelocity, instVel, 1f - Mathf.Exp(-velocitySmoothing * Time.deltaTime));
        lastTargetPos = target.position;
    }

    Transform GetBestMuzzle(Transform target)
    {
        if (muzzles == null || muzzles.Length == 0) return transform;

        Transform best = muzzles[0];
        float bestD = float.MaxValue;
        Vector3 tp = target ? target.position : transform.position;

        for (int i = 0; i < muzzles.Length; i++)
        {
            var m = muzzles[i];
            if (!m) continue;
            float d = (tp - m.position).sqrMagnitude;
            if (d < bestD) { bestD = d; best = m; }
        }
        return best;
    }

    Vector3 PredictAimPoint(Vector3 muzzlePos, Vector3 targetPos, Vector3 targetVel)
    {
        var proj = data ? data.projectile : null;
        if (!useLead || proj == null || proj.speed <= 0f)
            return targetPos;

        float dist = Vector3.Distance(muzzlePos, targetPos);
        float t = Mathf.Clamp(dist / proj.speed, 0f, leadMaxSeconds);
        return targetPos + targetVel * t;
    }

    void OnDrawGizmosSelected()
    {
        if (!debugDraw) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, data ? data.range : 6f);
    }
}
