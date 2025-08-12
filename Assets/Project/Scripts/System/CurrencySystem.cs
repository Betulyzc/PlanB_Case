using UnityEngine;
using UnityEngine.Events;

public sealed class CurrencySystem : MonoBehaviour
{
    [SerializeField] int startGold = 50;
    public int Gold { get; private set; }
    public UnityEvent<int> OnGoldChanged = new();

    void Awake() { Gold = startGold; OnGoldChanged.Invoke(Gold); }
    public void Add(int v) { Gold += v; OnGoldChanged.Invoke(Gold); }
    public bool TrySpend(int v)
    {
        if (Gold < v) return false;
        Gold -= v; OnGoldChanged.Invoke(Gold); return true;
    }
}

