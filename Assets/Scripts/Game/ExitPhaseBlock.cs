using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Passo 9/10: Fase de saída (Req 15.1-15.5)
/// Mapa horizontal de 60 unidades, 6 inimigos + Boss ao final
/// </summary>
public class ExitPhaseBlock : PhaseBlock
{
    [Header("Enemy Prefabs")]
    [SerializeField] GameObject riflemanPrefab;
    [SerializeField] GameObject raiderPrefab;
    [SerializeField] GameObject bossPrefab;

    [Header("Enemy Stats")]
    [SerializeField] EnemyStats riflemanStats;
    [SerializeField] EnemyStats raiderStats;
    [SerializeField] EnemyStats bossStats;

    [Header("Map Settings")]
    [SerializeField] float mapStartX = 0f;
    [SerializeField] float mapWidth = 60f;
    [SerializeField] int enemyCount = 6;

    Transform playerTransform;
    List<GameObject> spawnedEnemies = new List<GameObject>();
    bool setupComplete;

    public override void Enter()
    {
        setupComplete = false;
        spawnedEnemies.Clear();

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
            playerTransform = player.transform;

        SpawnEnemies();
        SetupCamera();

        setupComplete = true;
        Debug.Log("Exit phase started!");
    }

    public override void Exit()
    {
        foreach (GameObject obj in spawnedEnemies)
        {
            if (obj != null) Destroy(obj);
        }
        spawnedEnemies.Clear();
    }

    public override bool IsComplete()
    {
        if (!setupComplete) return false;
        spawnedEnemies.RemoveAll(e => e == null);
        return spawnedEnemies.Count == 0;
    }

    void SpawnEnemies()
    {
        if (playerTransform == null) return;

        // Spawn regular enemies distributed across map
        for (int i = 0; i < enemyCount; i++)
        {
            bool isRifleman = i % 2 == 0;
            GameObject prefab = isRifleman ? riflemanPrefab : raiderPrefab;
            EnemyStats stats = isRifleman ? riflemanStats : raiderStats;

            if (prefab == null || stats == null)
            {
                Debug.LogWarning($"ExitPhase: Missing prefab or stats for enemy {i}");
                continue;
            }

            float xPos = mapStartX + (mapWidth * (i + 1) / (enemyCount + 1));
            float yPos = Random.Range(-2f, 2f);

            GameObject enemy = Instantiate(prefab, new Vector2(xPos, yPos), Quaternion.identity);
            EnemyController ctrl = enemy.GetComponent<EnemyController>();
            if (ctrl != null)
                ctrl.Initialize(stats, playerTransform);

            spawnedEnemies.Add(enemy);
        }

        Debug.Log($"Spawned {enemyCount} enemies");

        // Spawn Boss at end of map (Req 15.2, 11.7)
        if (bossPrefab != null && bossStats != null)
        {
            Vector2 bossPos = new Vector2(mapStartX + mapWidth - 5f, 0f);
            GameObject boss = Instantiate(bossPrefab, bossPos, Quaternion.identity);
            EnemyController bossCtrl = boss.GetComponent<EnemyController>();
            if (bossCtrl != null)
                bossCtrl.Initialize(bossStats, playerTransform);

            spawnedEnemies.Add(boss);
            Debug.Log("MiniBoss spawned!");
        }
    }

    void SetupCamera()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) return;

        CameraFollowPlayer followCam = mainCam.GetComponent<CameraFollowPlayer>();
        if (followCam != null)
        {
            followCam.SetBoundaries(mapStartX, mapStartX + mapWidth, -5f, 5f);
        }
    }
}
