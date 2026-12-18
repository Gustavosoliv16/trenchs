using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(NavigationAgent), typeof(HealthComponent))]
public class EnemyController : MonoBehaviour
{
    [SerializeField] EnemyStats stats;
    [SerializeField] LineRenderer telegraphLine;
    [SerializeField] CircleCollider2D meleeHitbox;
    
    Transform target;
    EnemyState currentState;
    float stateTimer;
    
    Rigidbody2D rb;
    NavigationAgent navigation;
    HealthComponent health;
    SpriteRenderer spriteRenderer;
    
    // Boss specific
    bool bossUsingCharge = true;
    bool bossPhase2 = false;
    
    public EnemyState CurrentState => currentState;
    
    void Start()
    {
        // Auto-initialize if stats is set in Inspector
        if (stats != null && target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Initialize(stats, player.transform);
            }
        }
    }
    
    public void Initialize(EnemyStats enemyStats, Transform playerTarget)
    {
        stats = enemyStats;
        target = playerTarget;
        
        rb = GetComponent<Rigidbody2D>();
        navigation = GetComponent<NavigationAgent>();
        health = GetComponent<HealthComponent>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        health.Initialize(stats.maxHealth);
        health.OnDeath += HandleDeath;
        
        // Setup melee hitbox for Raider
        if (stats.enemyType == EnemyType.Raider && meleeHitbox != null)
        {
            meleeHitbox.radius = stats.meleeRange;
            meleeHitbox.enabled = false;
        }
        
        TransitionTo(EnemyState.Aproximar);
    }
    
    void Update()
    {
        if (currentState == EnemyState.Morrer) return;
        
        stateTimer += Time.deltaTime;
        
        switch (currentState)
        {
            case EnemyState.Aproximar:
                UpdateApproach();
                break;
                
            case EnemyState.Posicionar:
                UpdatePositioning();
                break;
                
            case EnemyState.Telegrafar:
                UpdateTelegraph();
                break;
                
            case EnemyState.Atacar:
                UpdateAttack();
                break;
                
            case EnemyState.Recuperar:
                UpdateRecover();
                break;
        }
    }
    
    void UpdateApproach()
    {
        if (target == null) return;
        
        float distToPlayer = Vector2.Distance(transform.position, target.position);
        
        if (stats.enemyType == EnemyType.Rifleman)
        {
            // Para em qualquer distância dentro do range de ataque
            // Se chegou perto demais, recua um pouco
            if (distToPlayer <= stats.maxFiringDistance)
            {
                navigation.Stop();
                TransitionTo(EnemyState.Posicionar);
                return;
            }
        }
        else if (stats.enemyType == EnemyType.Raider)
        {
            // Req 10.2: Move directly to player
            // Req 10.3: Enter melee range
            if (distToPlayer <= stats.meleeRange)
            {
                navigation.Stop();
                TransitionTo(EnemyState.Telegrafar);
                return;
            }
        }
        else if (stats.enemyType == EnemyType.Boss)
        {
            // Req 11.2: Boss charge attack range
            float attackRange = bossUsingCharge ? stats.meleeRange * 3f : stats.maxFiringDistance;
            if (distToPlayer <= attackRange)
            {
                navigation.Stop();
                TransitionTo(EnemyState.Telegrafar);
                return;
            }
            
            // Req 11.6: Check phase transition at 50% HP
            HealthComponent hp = GetComponent<HealthComponent>();
            if (hp != null && !bossPhase2 && hp.CurrentHealth <= hp.MaxHealth * stats.phaseTransitionHealthPercent)
            {
                bossPhase2 = true;
                bossUsingCharge = false; // Switch to spread attack in phase 2
                Debug.Log("Boss entered phase 2 - spread attacks!");
                if (spriteRenderer != null)
                    spriteRenderer.color = new Color(0.5f, 0f, 0.5f); // Purple in phase 2
            }
        }
        
        navigation.SetDestination(target.position);
        navigation.Move(stats.moveSpeed);
    }
    
    void UpdatePositioning()
    {
        // Rifleman only - find cover
        navigation.Stop();
        TransitionTo(EnemyState.Telegrafar);
    }
    
    void UpdateTelegraph()
    {
        float duration = stats.enemyType == EnemyType.Raider 
            ? stats.raiderTelegraphDuration 
            : stats.enemyType == EnemyType.Boss
                ? stats.chargeTelegraphDuration
                : stats.telegraphDuration;
        
        // Show telegraph
        if (telegraphLine != null && target != null && stats.enemyType == EnemyType.Rifleman)
        {
            telegraphLine.enabled = true;
            telegraphLine.SetPosition(0, transform.position);
            telegraphLine.SetPosition(1, target.position);
        }
        
        // Raider visual telegraph (sprite flash)
        if (stats.enemyType == EnemyType.Raider && spriteRenderer != null)
        {
            float flash = Mathf.PingPong(stateTimer * 10f, 1f);
            spriteRenderer.color = Color.Lerp(Color.yellow, Color.white, flash);
        }
        
        // Boss visual telegraph (sprite flash purple/white)
        if (stats.enemyType == EnemyType.Boss && spriteRenderer != null)
        {
            Color bossColor = bossPhase2 ? new Color(0.5f, 0f, 0.5f) : new Color(0.8f, 0f, 0f);
            float flash = Mathf.PingPong(stateTimer * 8f, 1f);
            spriteRenderer.color = Color.Lerp(bossColor, Color.white, flash);
        }
        
        if (stateTimer >= duration)
        {
            if (telegraphLine != null)
                telegraphLine.enabled = false;
            
            if (spriteRenderer != null)
                spriteRenderer.color = stats.enemyType == EnemyType.Raider ? new Color(1f, 0.5f, 0f) : Color.red;
            
            TransitionTo(EnemyState.Atacar);
        }
    }
    
    void UpdateAttack()
    {
        if (stats.enemyType == EnemyType.Rifleman)
        {
            FireProjectile();
        }
        else if (stats.enemyType == EnemyType.Raider)
        {
            ExecuteMeleeAttack();
        }
        else if (stats.enemyType == EnemyType.Boss)
        {
            if (bossUsingCharge)
                ExecuteChargeAttack();
            else
                ExecuteSpreadAttack();
        }
        
        TransitionTo(EnemyState.Recuperar);
    }
    
    void ExecuteMeleeAttack()
    {
        // Req 10.4: Execute melee attack
        if (target == null) return;
        
        float distToPlayer = Vector2.Distance(transform.position, target.position);
        
        // Req 10.5: Apply damage if in range
        if (distToPlayer <= stats.meleeRange)
        {
            var playerHealth = target.GetComponent<HealthComponent>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(stats.meleeDamage);
            }
        }
    }
    
    void UpdateRecover()
    {
        if (stateTimer >= stats.attackCooldown)
        {
            TransitionTo(EnemyState.Aproximar);
        }
    }
    
    void FireProjectile()
    {
        if (target == null) return;
        
        ProjectilePool pool = FindFirstObjectByType<ProjectilePool>();
        if (pool == null) return;
        
        Vector2 direction = (target.position - transform.position).normalized;
        
        var proj = pool.Get();
        
        proj.Initialize(
            transform.position,
            direction,
            stats.projectileSpeed,
            stats.projectileDamage,
            stats.projectileHeight,
            20f
        );
        proj.SetAsEnemyProjectile();
        
        var projSprite = proj.GetComponent<SpriteRenderer>();
        if (projSprite != null)
            projSprite.color = Color.red;
    }
    
    // Req 11.2-11.3: Boss charge attack
    void ExecuteChargeAttack()
    {
        if (target == null) return;
        
        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = direction * stats.moveSpeed * 3f;
        
        // Apply damage if in range
        float dist = Vector2.Distance(transform.position, target.position);
        if (dist <= stats.meleeRange * 2f)
        {
            var playerHealth = target.GetComponent<HealthComponent>();
            if (playerHealth != null)
                playerHealth.TakeDamage(stats.chargeDamage);
        }
        
        // Alternate attacks in phase 1
        bossUsingCharge = !bossUsingCharge;
    }
    
    // Req 11.4-11.5: Boss spread attack (5 projectiles in fan)
    void ExecuteSpreadAttack()
    {
        if (target == null) return;
        
        ProjectilePool pool = FindFirstObjectByType<ProjectilePool>();
        if (pool == null) return;
        
        Vector2 baseDir = (target.position - transform.position).normalized;
        float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;
        
        int count = stats.spreadProjectileCount;
        float totalSpread = stats.spreadAngle;
        float step = totalSpread / (count - 1);
        float startAngle = baseAngle - totalSpread * 0.5f;
        
        for (int i = 0; i < count; i++)
        {
            float angle = (startAngle + step * i) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            
            var proj = pool.Get();
            proj.Initialize(transform.position, dir, stats.projectileSpeed, stats.projectileDamage, stats.projectileHeight, 20f);
            proj.SetAsEnemyProjectile();
            
            var projSprite = proj.GetComponent<SpriteRenderer>();
            if (projSprite != null)
                projSprite.color = new Color(0.5f, 0f, 0.5f); // Purple projectiles
        }
        
        // Alternate attacks in phase 2
        bossUsingCharge = !bossUsingCharge;
    }
    
    void HandleDeath()
    {
        Debug.Log($"[EnemyController] {gameObject.name} HandleDeath() called at {transform.position}");
        TransitionTo(EnemyState.Morrer);
        navigation.Stop();
        
        // Req 11.7: Boss death triggers victory
        if (stats != null && stats.enemyType == EnemyType.Boss)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.HandleVictory();
        }
        
        Destroy(gameObject, 0.5f);
    }

    void OnDestroy()
    {
        Debug.Log($"[EnemyController] {gameObject.name} OnDestroy() called (state={currentState})");
    }
    
    void TransitionTo(EnemyState newState)
    {
        currentState = newState;
        stateTimer = 0f;
    }
    
    public bool IsInState(EnemyState state)
    {
        return currentState == state;
    }
    
    public void ApplyStagger(float duration)
    {
        TransitionTo(EnemyState.Atordoado);
        StartCoroutine(StaggerCoroutine(duration));
    }
    
    IEnumerator StaggerCoroutine(float duration)
    {
        navigation.Stop();
        yield return new WaitForSeconds(duration);
        TransitionTo(EnemyState.Aproximar);
    }
}
