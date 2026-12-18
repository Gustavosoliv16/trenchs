using UnityEngine;
using System;

/// <summary>
/// Passo 9: Definição de wave (Req 13.1-13.3, 19.4)
/// </summary>
[CreateAssetMenu(menuName = "Trincheira/Wave Definition", fileName = "Wave")]
public class WaveDefinition : ScriptableObject
{
    [Header("Wave Configuration")]
    public WaveSpawn[] spawns;
    
    [Serializable]
    public class WaveSpawn
    {
        public GameObject enemyPrefab;
        public EnemyStats enemyStats;
        public Vector2 spawnPosition;
        public float spawnDelay = 0f; // Delay after wave starts
    }
}
