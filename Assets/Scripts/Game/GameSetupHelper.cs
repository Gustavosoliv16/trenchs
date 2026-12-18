using UnityEngine;
using UnityEditor;

/// <summary>
/// Helper para criar toda estrutura do Phase System automaticamente
/// </summary>
public class GameSetupHelper : MonoBehaviour
{
    #if UNITY_EDITOR
    [ContextMenu("Setup Complete Phase System")]
    public void SetupPhaseSystem()
    {
        // 1. Create GameManager
        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj == null)
        {
            gmObj = new GameObject("GameManager");
            Undo.RegisterCreatedObjectUndo(gmObj, "Create GameManager");
        }
        
        GameManager gm = gmObj.GetComponent<GameManager>();
        if (gm == null)
        {
            gm = gmObj.AddComponent<GameManager>();
            Undo.RegisterCreatedObjectUndo(gm, "Add GameManager Component");
        }
        
        // 2. Create PhaseController
        GameObject pcObj = GameObject.Find("PhaseController");
        if (pcObj == null)
        {
            pcObj = new GameObject("PhaseController");
            Undo.RegisterCreatedObjectUndo(pcObj, "Create PhaseController");
        }
        
        PhaseController pc = pcObj.GetComponent<PhaseController>();
        if (pc == null)
        {
            pc = pcObj.AddComponent<PhaseController>();
            Undo.RegisterCreatedObjectUndo(pc, "Add PhaseController Component");
        }
        
        // 3. Create DefensePhase
        GameObject defenseObj = new GameObject("DefensePhase");
        defenseObj.transform.SetParent(pcObj.transform);
        DefensePhaseBlock defensePhase = defenseObj.AddComponent<DefensePhaseBlock>();
        Undo.RegisterCreatedObjectUndo(defenseObj, "Create DefensePhase");
        
        // 4. Create TransitionPhase
        GameObject transitionObj = new GameObject("TransitionPhase");
        transitionObj.transform.SetParent(pcObj.transform);
        TransitionPhaseBlock transitionPhase = transitionObj.AddComponent<TransitionPhaseBlock>();
        Undo.RegisterCreatedObjectUndo(transitionObj, "Create TransitionPhase");
        
        // 5. Create ExitPhase
        GameObject exitObj = new GameObject("ExitPhase");
        exitObj.transform.SetParent(pcObj.transform);
        ExitPhaseBlock exitPhase = exitObj.AddComponent<ExitPhaseBlock>();
        Undo.RegisterCreatedObjectUndo(exitObj, "Create ExitPhase");
        
        // 6. Create ScriptableObjects
        CreateDefensePhaseAssets();
        
        Debug.Log("Phase System setup complete! Now configure the phases manually in Inspector.");
    }
    
    void CreateDefensePhaseAssets()
    {
        // Create PhaseBlockDefinition
        string defPath = "Assets/Data/PhaseBlockDefinition.asset";
        PhaseBlockDefinition phaseDef = AssetDatabase.LoadAssetAtPath<PhaseBlockDefinition>(defPath);
        
        if (phaseDef == null)
        {
            phaseDef = ScriptableObject.CreateInstance<PhaseBlockDefinition>();
            phaseDef.delayBetweenWaves = 5f;
            phaseDef.exitPhaseEnemyCount = 6;
            phaseDef.exitPhaseMapWidth = 60f;
            
            if (!System.IO.Directory.Exists("Assets/Data"))
                System.IO.Directory.CreateDirectory("Assets/Data");
            
            AssetDatabase.CreateAsset(phaseDef, defPath);
            Debug.Log($"Created PhaseBlockDefinition at {defPath}");
        }
        
        // Create Wave 1
        CreateWaveAsset("Wave1", new Vector2[] {
            new Vector2(10f, 2f),
            new Vector2(10f, -2f)
        });
        
        // Create Wave 2
        CreateWaveAsset("Wave2", new Vector2[] {
            new Vector2(12f, 0f),
            new Vector2(12f, 3f),
            new Vector2(12f, -3f)
        });
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
    
    void CreateWaveAsset(string waveName, Vector2[] positions)
    {
        string path = $"Assets/Data/{waveName}.asset";
        WaveDefinition wave = AssetDatabase.LoadAssetAtPath<WaveDefinition>(path);
        
        if (wave == null)
        {
            wave = ScriptableObject.CreateInstance<WaveDefinition>();
            wave.spawns = new WaveDefinition.WaveSpawn[positions.Length];
            
            for (int i = 0; i < positions.Length; i++)
            {
                wave.spawns[i] = new WaveDefinition.WaveSpawn
                {
                    spawnPosition = positions[i],
                    spawnDelay = i * 0.5f
                };
            }
            
            AssetDatabase.CreateAsset(wave, path);
            Debug.Log($"Created WaveDefinition at {path}");
        }
    }
    #endif
}
