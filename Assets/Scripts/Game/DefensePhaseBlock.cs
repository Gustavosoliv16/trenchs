using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Passo 9: Fase de defesa com sistema de waves (Req 13.1-13.5)
/// </summary>
public class DefensePhaseBlock : PhaseBlock
{
    [Header("Defense Configuration")]
    [SerializeField] PhaseBlockDefinition definition;
    [SerializeField] Transform playerTransform;
    
    [Header("Simple Setup (if no definition)")]
    [SerializeField] GameObject riflemanPrefab;
    [SerializeField] GameObject raiderPrefab;
    [SerializeField] EnemyStats riflemanStats;
    [SerializeField] EnemyStats raiderStats;
    [SerializeField] int numberOfWaves = 2;
    [SerializeField] int enemiesPerWave = 3;
    
    int currentWaveIndex = -1;
    float timeSinceWaveComplete;
    bool waitingForNextWave;
    bool isSpawningWave;
    List<GameObject> activeEnemies = new List<GameObject>();
    
    public override void Enter()
    {
        currentWaveIndex = -1;
        waitingForNextWave = false;
        activeEnemies.Clear();
        
        if (playerTransform == null)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
                playerTransform = player.transform;
        }
        
        StartNextWave();
    }
    
    public override void Exit()
    {
        // Cleanup
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }
        activeEnemies.Clear();
    }
    
    public override bool IsComplete()
    {
        // All waves spawned and all enemies defeated
        int totalWaves = definition != null && definition.waves != null && definition.waves.Length > 0 
            ? definition.waves.Length 
            : numberOfWaves;
            
        return currentWaveIndex >= totalWaves - 1 && !isSpawningWave && !waitingForNextWave && activeEnemies.Count == 0;
    }
    
    void Update()
    {
        // Remove destroyed enemies from tracking
        activeEnemies.RemoveAll(e => e == null);
        
        // Check if waiting for next wave
        if (waitingForNextWave)
        {
            timeSinceWaveComplete += Time.deltaTime;
            
            float delayTime = definition != null ? definition.delayBetweenWaves : 5f;
            
            if (timeSinceWaveComplete >= delayTime)
            {
                waitingForNextWave = false;
                StartNextWave();
            }
        }
        // Check if current wave is complete
        else if (!isSpawningWave && currentWaveIndex >= 0 && activeEnemies.Count == 0)
        {
            int totalWaves = definition != null && definition.waves != null && definition.waves.Length > 0 
                ? definition.waves.Length 
                : numberOfWaves;
                
            if (currentWaveIndex < totalWaves - 1)
            {
                // More waves remaining - wait before next
                waitingForNextWave = true;
                timeSinceWaveComplete = 0f;
                float delayTime = definition != null ? definition.delayBetweenWaves : 5f;
                Debug.Log($"Wave {currentWaveIndex + 1} complete! Next wave in {delayTime}s");
            }
        }
    }
    
    void StartNextWave()
    {
        currentWaveIndex++;
        
        // Check if using definition or simple setup
        if (definition != null && definition.waves != null && definition.waves.Length > 0)
        {
            // Use definition
            if (currentWaveIndex >= definition.waves.Length)
            {
                Debug.Log("All waves complete!");
                return;
            }
            
            WaveDefinition wave = definition.waves[currentWaveIndex];
            Debug.Log($"Starting wave {currentWaveIndex + 1}/{definition.waves.Length}");
            StartCoroutine(SpawnWave(wave));
        }
        else
        {
            // Use simple setup
            if (currentWaveIndex >= numberOfWaves)
            {
                Debug.Log("All waves complete!");
                return;
            }
            
            Debug.Log($"Starting wave {currentWaveIndex + 1}/{numberOfWaves} (simple mode)");
            StartCoroutine(SpawnSimpleWave(currentWaveIndex));
        }
    }
    
    IEnumerator SpawnWave(WaveDefinition wave)
    {
        isSpawningWave = true;
        foreach (var spawn in wave.spawns)
        {
            if (spawn.spawnDelay > 0f)
                yield return new WaitForSeconds(spawn.spawnDelay);
            
            SpawnEnemy(spawn);
        }
        isSpawningWave = false;
    }
    
    void SpawnEnemy(WaveDefinition.WaveSpawn spawn)
    {
        if (spawn.enemyPrefab == null || spawn.enemyStats == null)
        {
            Debug.LogWarning("DefensePhase: Invalid spawn configuration");
            return;
        }
        
        GameObject enemy = Instantiate(spawn.enemyPrefab, spawn.spawnPosition, Quaternion.identity);
        EnemyController controller = enemy.GetComponent<EnemyController>();
        
        if (controller != null && playerTransform != null)
        {
            controller.Initialize(spawn.enemyStats, playerTransform);
        }
        
        activeEnemies.Add(enemy);
    }
    
    IEnumerator SpawnSimpleWave(int waveIndex)
    {
        isSpawningWave = true;
        int enemyCount = enemiesPerWave + waveIndex; // More enemies each wave
        
        for (int i = 0; i < enemyCount; i++)
        {
            yield return new WaitForSeconds(0.5f);
            
            // Alternate between Rifleman and Raider
            bool isRifleman = i % 2 == 0;
            GameObject prefab = isRifleman ? riflemanPrefab : raiderPrefab;
            EnemyStats stats = isRifleman ? riflemanStats : raiderStats;
            
            if (prefab == null || stats == null)
            {
                Debug.LogWarning("DefensePhase: Missing prefabs or stats for simple mode");
                continue;
            }
            
            // Spawn at right side of screen
            float xPos = Random.Range(8f, 12f);
            float yPos = Random.Range(-3f, 3f);
            Vector2 spawnPos = new Vector2(xPos, yPos);
            
            GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
            EnemyController controller = enemy.GetComponent<EnemyController>();
            
            if (controller != null && playerTransform != null)
            {
                controller.Initialize(stats, playerTransform);
            }
            
            activeEnemies.Add(enemy);
        }
        isSpawningWave = false;
    }
}
