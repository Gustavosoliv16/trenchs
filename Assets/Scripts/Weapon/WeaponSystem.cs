using UnityEngine;

/// <summary>
/// Passo 4 da spec: sistema de tiro (Req 4.1-4.5).
/// Instancia projéteis na direção de mira com velocidade e dano configuráveis.
/// </summary>
public class WeaponSystem : MonoBehaviour
{
    [SerializeField] WeaponStats stats;
    [SerializeField] Transform firePoint;
    [SerializeField] ProjectilePool projectilePool;
    
    float lastFireTime;
    
    void Awake()
    {
        if (firePoint == null)
        {
            firePoint = transform;
        }
        lastFireTime = -stats.fireInterval; // Permite disparar imediatamente
    }
    
    /// <summary>Dispara um projétil na direção dada (spec 4.1-4.5).</summary>
    public bool TryFire(Vector2 direction)
    {
        if (stats.fireInterval > 0f)
        {
            if (Time.time - lastFireTime < stats.fireInterval)
                return false;
        }
        
        lastFireTime = Time.time;
        
        var proj = projectilePool.Get();
        proj.Initialize(
            firePoint.position,
            direction,
            stats.projectileSpeed,
            stats.projectileDamage,
            stats.projectileHeight,
            stats.projectileMaxRange
        );
        
        return true;
    }
}
