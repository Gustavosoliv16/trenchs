using UnityEngine;

/// <summary>
/// Passo 4 da spec: dados de arma (velocidade, dano, altura do projétil).
/// Todos os valores vêm em dados para permitir ajuste sem recompilar.
/// </summary>
[CreateAssetMenu(menuName = "Trincheira/Weapon Stats", fileName = "WeaponStats")]
public class WeaponStats : ScriptableObject
{
    [Header("Projétil (spec 4.4, 4.5, 4.6)")]
    [Min(1f)] public float projectileSpeed = 18f;
    [Min(0)] public int projectileDamage = 1;
    [Min(0f)] public float projectileHeight = 1.2f;
    [Min(0.1f)] public float projectileMaxRange = 20f;
    
    [Header("Taxa de fogo")]
    [Tooltip("Intervalo mínimo entre tiros (em segundos). Deixe 0 para 1 tiro por pressionamento.")]
    [Min(0f)] public float fireInterval = 0f;
}
