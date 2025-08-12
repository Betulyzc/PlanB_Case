using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PoolService : MonoBehaviour
{
    private readonly Dictionary<GameObject, Stack<GameObject>> pools = new();
    private readonly Dictionary<GameObject, GameObject> origin = new();

    public GameObject Spawn(GameObject prefab, Vector3 pos, Quaternion rot)
    {
        var stack = GetOrCreateStack(prefab);

        GameObject go = stack.Count > 0 ? stack.Pop() : Instantiate(prefab);
        origin[go] = prefab;

        go.transform.SetPositionAndRotation(pos, rot);
        go.SetActive(true);

        if (go.TryGetComponent<IPoolable>(out var p)) p.OnSpawned();
        return go;
    }

    public void Despawn(GameObject instance)
    {
        if (!origin.TryGetValue(instance, out var prefab))
        {
            instance.SetActive(false);
            return;
        }

        var stack = GetOrCreateStack(prefab);

        if (instance.TryGetComponent<IPoolable>(out var p)) p.OnDespawned();
        instance.SetActive(false);
        stack.Push(instance);
    }

    public void Return(GameObject instance) => Despawn(instance);

    public void Prewarm(GameObject prefab, int count)
    {
        var stack = GetOrCreateStack(prefab);

        for (int i = 0; i < count; i++)
        {
            var go = Instantiate(prefab);
            origin[go] = prefab;
            go.SetActive(false);
            stack.Push(go);
        }
    }

    private Stack<GameObject> GetOrCreateStack(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out var stack))
            pools[prefab] = stack = new Stack<GameObject>(16);
        return stack;
    }
}
