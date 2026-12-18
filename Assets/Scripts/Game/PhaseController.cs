using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Passo 9: Controlador de fases (Req 13.4, 14.3, 15.4)
/// Gerencia sequência: Defense → Transition → Exit
/// </summary>
public class PhaseController : MonoBehaviour
{
    [SerializeField] List<PhaseBlock> phases = new List<PhaseBlock>();
    
    int currentPhaseIndex = -1;
    PhaseBlock currentPhase;
    
    void Start()
    {
        if (phases.Count > 0)
        {
            AdvanceToNextPhase();
        }
        else
        {
            Debug.LogWarning("PhaseController: No phases configured!");
        }
    }
    
    void Update()
    {
        if (currentPhase != null && currentPhase.IsComplete())
        {
            AdvanceToNextPhase();
        }
    }
    
    void AdvanceToNextPhase()
    {
        // Exit current phase
        if (currentPhase != null)
        {
            currentPhase.Exit();
        }
        
        currentPhaseIndex++;
        
        // Check if all phases complete
        if (currentPhaseIndex >= phases.Count)
        {
            Debug.Log("All phases complete!");
            return;
        }
        
        // Enter next phase
        currentPhase = phases[currentPhaseIndex];
        Debug.Log($"Entering phase: {currentPhase.GetType().Name}");
        currentPhase.Enter();
    }
    
    public PhaseBlock GetCurrentPhase()
    {
        return currentPhase;
    }
}
