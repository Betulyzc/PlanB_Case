using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileDataSO", menuName = "Scriptable Objects/ProjectileDataSO")]
public class ProjectileDataSO : ScriptableObject
{
    public GameObject prefab;   
    public float speed = 18f;
    public float lifetime = 3f;
    public float damage = 2f;
}
