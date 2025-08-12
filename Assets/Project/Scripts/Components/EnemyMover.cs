using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemyMover : MonoBehaviour
{
    public event Action<EnemyMover> Escaped;

    [SerializeField, Min(0f)] float arriveDistance = 0.05f;
    [SerializeField, Min(0f)] float turnSpeed = 10f;

    Transform[] path;
    int currentIndex;
    float speed;
    bool reachedGoal;

    Rigidbody rb;     
    bool useRb;       

    static readonly float EPS = 0.0001f;

    void Awake()
    {
        TryGetComponent(out rb);
        useRb = rb && !rb.isKinematic;
    }

    public void SetSpeed(float s) => speed = Mathf.Max(0f, s);

    public void ResetState()
    {
        path = null;
        currentIndex = 0;
        reachedGoal = false;

        if (!rb) return;

        if (rb.isKinematic)
        {
            rb.Sleep();
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    public void Init(Transform[] waypoints)
    {
        path = waypoints;
        reachedGoal = false;
        currentIndex = (path != null && path.Length > 1) ? 1 : 0;
    }

    void Update()
    {
        if (path == null || path.Length == 0 || reachedGoal || speed <= 0f) return;

        var pos = useRb ? rb.position : transform.position;
        var target = path[currentIndex].position;

        var dir = target - pos;
        var dist = dir.magnitude;

        if (dist <= arriveDistance)
        {
            currentIndex++;
            if (currentIndex >= path.Length)
            {
                reachedGoal = true;
                Escaped?.Invoke(this);
            }
            return;
        }

        var inv = 1f / Mathf.Max(dist, EPS);
        var step = dir * inv * (speed * Time.deltaTime);
        var newPos = pos + step;

        if (useRb)
            rb.MovePosition(newPos);
        else
            transform.position = newPos;

        if (dist > EPS)
        {
            var look = Quaternion.LookRotation(dir * inv, Vector3.up);
            var slerp = Quaternion.Slerp(useRb ? rb.rotation : transform.rotation, look, Time.deltaTime * turnSpeed);

            if (useRb)
                rb.MoveRotation(slerp);
            else
                transform.rotation = slerp;
        }
    }
}
