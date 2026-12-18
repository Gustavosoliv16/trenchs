using UnityEngine;

/// <summary>
/// Helper para spawnar inimigos com configuração automática
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] EnemyStats enemyStats;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] bool spawnOnStart = true;
    
    void Start()
    {
        if (spawnOnStart)
        {
            SpawnAll();
        }
    }
    
    public void SpawnAll()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Player not found - cannot spawn enemies");
            return;
        }
        
        foreach (Transform spawnPoint in spawnPoints)
        {
            SpawnAt(spawnPoint.position, player.transform);
        }
    }
    
    public GameObject SpawnAt(Vector2 position, Transform target)
    {
        if (enemyPrefab == null || enemyStats == null)
        {
            Debug.LogError("EnemySpawner: missing prefab or stats");
            return null;
        }
        
        GameObject enemy = Instantiate(enemyPrefab, position, Quaternion.identity);
        EnemyController controller = enemy.GetComponent<EnemyController>();
        
        if (controller != null)
        {
            controller.Initialize(enemyStats, target);
            Debug.Log($"Spawned {enemyStats.enemyName} at {position}");
        }
        
        return enemy;
    }
}
