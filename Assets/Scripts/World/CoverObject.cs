using UnityEngine;

/// <summary>
/// Passo 5 da spec: objeto de cobertura com altura (Req 7.1, 7.2).
/// Projéteis podem passar através (altura baixa) ou são bloqueados (altura alta).
/// </summary>
public class CoverObject : MonoBehaviour
{
    [Tooltip("Altura da cobertura. Projéteis com altura <= este valor passam através.")]
    [Min(0f)] public float height = 1f;
    
    /// <summary>Altura da cobertura (read-only).</summary>
    public float Height => height;
}
