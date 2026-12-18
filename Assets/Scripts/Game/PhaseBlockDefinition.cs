using UnityEngine;

/// <summary>
/// Passo 9: Definição de bloco de fase (Req 13.1, 15.1, 19.5)
/// </summary>
[CreateAssetMenu(menuName = "Trincheira/Phase Block Definition", fileName = "PhaseBlock")]
public class PhaseBlockDefinition : ScriptableObject
{
    [Header("Defense Phase")]
    public WaveDefinition[] waves;
    public float delayBetweenWaves = 5f;
    
    [Header("Exit Phase")]
    public int exitPhaseEnemyCount = 6;
    public float exitPhaseMapWidth = 60f;
}
