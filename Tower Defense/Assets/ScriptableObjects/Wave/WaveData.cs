using UnityEngine;

[CreateAssetMenu(fileName = "WaveData", menuName = "Scriptable Objects/WaveData")]
public class WaveData : ScriptableObject
{
    public EnemyTypes enemyTypes;
    public float spawnInterval;
    public int enemiesPerWave;
}
