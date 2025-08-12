using UnityEngine;

[CreateAssetMenu(fileName = "WaveDefinitionSO", menuName = "Scriptable Objects/WaveDefinitionSO")]
public class WaveDefinitionSO : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        public EnemyDataSO enemy;
        public int count;       
        public float interval;  
    }

    public Entry[] entries;
    public bool useLanes;             

    [Header("Wave Settings")]
    public float waveDelay = 5f;       
}
