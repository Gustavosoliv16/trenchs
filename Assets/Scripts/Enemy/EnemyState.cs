using UnityEngine;

/// <summary>
/// Passo 6 da spec: estados do inimigo (Req 9.2-9.7, 10.2-10.6, 11.2-11.7).
/// </summary>
public enum EnemyState
{
    Surgir,         // Spawning
    Aproximar,      // Approaching
    Posicionar,     // Positioning (Rifleman only)
    Telegrafar,     // Telegraphing attack
    Atacar,         // Attacking
    Recuperar,      // Recovering
    Atordoado,      // Staggered (parry)
    Morrer          // Dying
}
