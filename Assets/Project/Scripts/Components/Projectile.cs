using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
[DisallowMultipleComponent]
public sealed class Projectile : MonoBehaviour, IPoolable
{
    public enum FlightType { Straight, Ballistic, Homing }

    [Header("Flight")]
    [SerializeField] FlightType flight = FlightType.Straight;
    [SerializeField] bool faceVelocity = true;
    [SerializeField, Min(0f)] float homingTurnRate = 360f;
    [SerializeField, Min(0f)] float ballisticDrag = 0.02f;

    PoolService pool;
    Rigidbody rb;
    float speed;
    float life;
    bool armed;

    int damage;
    public int Damage => damage;

    Vector3 launchDir;
    Transform homingTarget;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    public void OnSpawned() => armed = true;

    public void OnDespawned()
    {
        armed = false;
        CancelInvoke();
        homingTarget = null;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = false;
        rb.linearDamping = 0f;
    }

    public void Configure(float projectileSpeed, float lifetime, PoolService p)
    {
        speed = projectileSpeed;
        life = Mathf.Max(0.01f, lifetime);
        pool = p;

        CancelInvoke();
        Invoke(nameof(Despawn), life);
    }

    public void Configure(ProjectileDataSO data, PoolService p)
    {
        damage = Mathf.RoundToInt(data.damage);
        Configure(data.speed, data.lifetime, p);
    }

    public void Launch(Vector3 dir, Transform target = null)
    {
        launchDir = dir.sqrMagnitude > 0f ? dir.normalized : Vector3.forward;
        homingTarget = target;

        bool ballistic = flight == FlightType.Ballistic;
        rb.useGravity = ballistic;
        rb.linearDamping = ballistic ? ballisticDrag : 0f;
        rb.linearVelocity = launchDir * speed;

        if (faceVelocity && rb.linearVelocity.sqrMagnitude > 1e-6f)
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity, Vector3.up);
    }

    void FixedUpdate()
    {
        switch (flight)
        {
            case FlightType.Straight:
                rb.linearVelocity = launchDir * speed;
                break;
            case FlightType.Ballistic:
                // Yer çekimi etkisi devrede, ekstra iþlem gerekmez.
                break;
            case FlightType.Homing:
                if (homingTarget)
                {
                    Vector3 desired = (homingTarget.position - transform.position).normalized;
                    Vector3 newDir = Vector3.RotateTowards(
                        rb.linearVelocity.normalized, desired,
                        Mathf.Deg2Rad * homingTurnRate * Time.fixedDeltaTime, 1f);
                    rb.linearVelocity = newDir * speed;
                }
                else
                {
                    rb.linearVelocity = launchDir * speed;
                }
                break;
        }

        if (faceVelocity && rb.linearVelocity.sqrMagnitude > 1e-6f)
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity, Vector3.up);
    }

    public bool IsArmed => armed;

    public void Despawn()
    {
        if (pool != null)
            pool.Return(gameObject); 
        else
            Destroy(gameObject);
    }
}
