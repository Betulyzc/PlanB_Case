using UnityEngine;

[CreateAssetMenu(fileName = "EnemyDataSO", menuName = "Scriptable Objects/EnemyDataSO")]
public class EnemyDataSO : ScriptableObject
{
    public string id;
    public GameObject prefab;       
    public float maxHealth = 10f;
    public float moveSpeed = 3.5f;   
    public int rewardGold = 5;
}
