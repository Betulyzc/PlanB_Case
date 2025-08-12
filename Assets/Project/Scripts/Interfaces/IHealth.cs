using UnityEngine;

public interface IHealth
{
    float Current { get; }
    float Max { get; }
    void Apply(float dmg);
}
