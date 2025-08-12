using UnityEngine;

[CreateAssetMenu(fileName = "TowerDataSO", menuName = "Scriptable Objects/TowerDataSO")]
public class TowerDataSO : ScriptableObject
{
    public GameObject prefab;
    public float range = 6f;
    public float fireRate = 1.2f;
    public ProjectileDataSO projectile;
    public int cost = 20;

    [Header("Health")]
    public int maxHP = 10; 
}
