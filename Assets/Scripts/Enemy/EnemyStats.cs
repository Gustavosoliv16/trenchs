using UnityEngine;

[CreateAssetMenu(menuName = "Trincheira/Enemy Stats", fileName = "EnemyStats")]
public class EnemyStats : ScriptableObject
{
    [Header("Type")]
    public EnemyType enemyType = EnemyType.Rifleman;
    
    [Header("Basic Stats")]
    public string enemyName = "Enemy";
    public int maxHealth = 2;
    public float moveSpeed = 2.5f;
    
    [Header("Combat - Rifleman")]
    public float minFiringDistance = 6f;
    public float maxFiringDistance = 9f;
    public float telegraphDuration = 0.4f;
    public float attackCooldown = 1.5f;
    public int projectileDamage = 1;
    public float projectileSpeed = 12f;
    public float projectileHeight = 0.6f;
    
    [Header("Combat - Raider")]
    public float meleeRange = 1.5f;
    public float raiderTelegraphDuration = 0.5f;
    public int meleeDamage = 1;
    
    [Header("Combat - Boss")]
    public float chargeTelegraphDuration = 0.8f;
    public int chargeDamage = 2;
    public int spreadProjectileCount = 5;
    public float spreadAngle = 45f;
    public float phaseTransitionHealthPercent = 0.5f;
}
