using UnityEngine;

/// <summary>
/// Passo 9: Base class para blocos de fase (Req 13.1, 14.1, 15.1)
/// </summary>
public abstract class PhaseBlock : MonoBehaviour
{
    public abstract void Enter();
    public abstract void Exit();
    public abstract bool IsComplete();
}
