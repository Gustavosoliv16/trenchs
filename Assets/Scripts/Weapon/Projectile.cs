using UnityEngine;

/// <summary>
/// Passo 4 da spec: projétil individual (Req 4.4, 4.5, 4.6, 7).
/// Viaja em linha reta até atingir o alcance máximo ou colidir com algo.
/// Altura é usada para comparação com cobertura (spec 7).
/// Reutilizável via ProjectilePool.
/// </summary>
public class Projectile : MonoBehaviour
{
    Vector3 origin;
    Vector2 direction;
    float speed;
    int damage;
    float maxRange;
    float height;
    bool active;
    bool isPlayerProjectile = true; // Track if fired by player
    
    Rigidbody2D rb;
    CircleCollider2D col;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CircleCollider2D>();
        
        // Projétil é dinâmico, sem gravidade, sem rotação por física.
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }
    
    /// <summary>Inicializa o projétil com todos os parâmetros (spec 4.3, 4.4, 4.5).</summary>
    public void Initialize(Vector3 startPos, Vector2 dir, float spd, int dmg, float h, float range)
    {
        origin = startPos;
        transform.position = startPos;
        direction = dir.normalized;
        speed = spd;
        damage = dmg;
        height = h;
        maxRange = range;
        active = true;
        isPlayerProjectile = true; // Default to player projectile
        
        rb.linearVelocity = direction * speed;
    }
    
    /// <summary>Mark this as enemy projectile (used by enemies)</summary>
    public void SetAsEnemyProjectile()
    {
        isPlayerProjectile = false;
    }

    public bool IsPlayerProjectile => isPlayerProjectile;

    /// <summary>Passo 12 (Req 21.3, 21.4): Redireciona projétil inimigo no parry.</summary>
    public void Redirect(Vector2 newDirection, float speedMult, float damageMult)
    {
        direction = newDirection.normalized;
        speed *= speedMult;
        damage = Mathf.RoundToInt(damage * damageMult);
        isPlayerProjectile = true;
        origin = transform.position;
        if (rb != null)
            rb.linearVelocity = direction * speed;
    }
    
    /// <summary>Altura do projétil para comparação com cobertura (spec 7.1).</summary>
    public float Height => height;
    
    /// <summary>Dano causado ao acertar (spec 4.5, 4.7).</summary>
    public int Damage => damage;
    
    void Update()
    {
        if (!active) return;
        
        // Spec 4.6: destruir após percorrer maxRange
        float distance = Vector3.Distance(origin, transform.position);
        if (distance >= maxRange)
        {
            Deactivate();
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!active) return;
        
        // Spec 7.3, 7.4, 7.5: comparar altura com cobertura
        var cover = other.GetComponent<CoverObject>();
        if (cover != null)
        {
            if (cover.Height > height)
            {
                // Cobertura bloqueia o projétil
                Deactivate();
            }
            // Senão passa através (altura baixa demais)
            return;
        }
        
        // Spec 4.7: dano ao inimigo (player projectile hits enemy)
        if (isPlayerProjectile)
        {
            var enemyHealth = other.GetComponent<EnemyController>();
            if (enemyHealth != null)
            {
                var health = other.GetComponent<HealthComponent>();
                if (health != null)
                {
                    health.TakeDamage(damage);
                    GameManager.Instance?.ApplyHitstop(0.05f);
                    AudioManager.Instance.PlayHit();
                    Deactivate();
                }
            }
        }
        else
        {
            // Enemy projectile hits player
            var playerController = other.GetComponent<PlayerController>();
            if (playerController != null)
            {
                var health = other.GetComponent<HealthComponent>();
                if (health != null)
                {
                    health.TakeDamage(damage);
                    CameraShake.Shake(0.12f, 0.1f);
                    AudioManager.Instance.PlayHit();
                    Deactivate();
                }
            }
        }
    }
    
    public void Deactivate()
    {
        active = false;
        gameObject.SetActive(false);
    }
    
    public bool IsActive => active;
}
