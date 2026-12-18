using UnityEngine;

/// <summary>
/// Valores de ajuste do jogador (seção 4 da spec). Todos são placeholders:
/// ficam em dados para serem alterados sem recompilar.
/// Crie o asset em: Assets > Create > Trincheira > Player Stats.
/// </summary>
[CreateAssetMenu(menuName = "Trincheira/Player Stats", fileName = "PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("Movimento (4.2, 4.3) - usado no passo 2")]
    [Min(0f)] public float trenchMoveSpeed = 5f;
    [Min(0f)] public float fieldMoveSpeed = 4.5f;
    [Tooltip("Tempo para chegar à velocidade máxima (e para parar).")]
    [Min(0f)] public float accelTime = 0.08f;

    [Header("Trincheira (4.1, 4.2) - usado no passo 3")]
    [Tooltip("Duração de Saindo/Entrando no parapeito (spec 4.1: 0,25 s).")]
    [Min(0f)] public float trenchTransitionTime = 0.25f;
    [Tooltip("Quanto o movimento horizontal precisa 'empurrar' (0 a 1) para contar como intenção de sair/entrar. NÃO está na spec: valor para ajustar no teste.")]
    [Range(0f, 1f)] public float trenchPushThreshold = 0.6f;
    [Tooltip("Por quantos segundos o empurrão precisa durar, para evitar saída acidental. NÃO está na spec: valor para ajustar no teste.")]
    [Min(0f)] public float trenchPushTime = 0.15f;

    [Header("Tiro (4.4) - passo 4")]
    [Tooltip("PLACEHOLDER: a spec 4.4 está cortada ('1 tiro '). Confirmar o valor.")]
    [Min(0.01f)] public float fireInterval = 0.8f;
    [Min(0f)] public float projectileSpeed = 18f;
    [Min(0)] public int projectileDamage = 1;
    [Min(0f)] public float projectileRange = 20f;

    [Header("Esquiva (4.5) - passo 7")]
    [Min(0f)] public float dodgeDistance = 3f;
    [Min(0.01f)] public float dodgeDuration = 0.2f;
    [Min(0f)] public float dodgeIFrameDuration = 0.15f;
    [Min(0f)] public float dodgeCooldown = 0.8f;

    [Header("Vida e dano (4.6) - passo 4")]
    [Min(1)] public int maxHealth = 5;
    [Min(0f)] public float hitIFrameDuration = 0.6f;

    [Header("Parry (4.7) - passo 12")]
    [Min(0f)] public float parryWindow = 0.15f;
    [Range(0f, 360f)] public float parryArcDegrees = 90f;
    [Min(0f)] public float parryRadius = 1.2f;
    [Min(0f)] public float parryCooldown = 0.5f;
    [Min(1f)] public float parryProjectileSpeedMultiplier = 1.5f;
    [Min(1f)] public float parryProjectileDamageMultiplier = 2f;
    [Min(0f)] public float parryStaggerDuration = 1f;
}
