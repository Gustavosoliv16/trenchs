# Technical Design Document

## Overview

This document provides the technical design for a 2D trench warfare gameplay prototype in Unity. The prototype validates whether the core loop—shooting from the trench, leaving to the field, dodging, and using cover—is engaging for 4-6 minutes of play.

The system uses a data-driven architecture with ScriptableObjects, a state machine-based player controller, AI with behavior trees, simulated depth through height values, and Unity's Input System for cross-platform input handling.

### Key Design Decisions

1. **State Machine Architecture**: Player and enemy behavior managed through explicit state machines for predictable, testable behavior
2. **Simulated Depth**: Height values stored as data determine projectile/cover interactions without 3D physics
3. **Data-Driven Tuning**: All gameplay values stored in ScriptableObjects to enable iteration without code recompilation
4. **Dual Collision System**: Separate footprint (movement) and hurtbox (damage) colliders for each entity
5. **Block-Based Level Structure**: Phases represented as a sequence of configurable blocks enabling flexible level flow

## Implementation Status

**Completed (Passos 1-2)**:
- ✅ Unity 2D Project setup with URP
- ✅ Input System (keyboard/mouse/gamepad) via `PlayerInputReader`
- ✅ Player field movement (360°) in `PlayerController`
- ✅ Camera fixed frame system in `FixedFieldCamera`
- ✅ PlayerStats ScriptableObject with all gameplay parameters
- ✅ PlayerState enum with 4 core states
- ✅ TrenchZone geometry definition with rail, parapet, walls

**In Progress (Passos 3-11)**:
- Passo 3: Trench rail integration into PlayerController
- Passo 4: Shooting system and health
- Passo 5+: Enemies, phases, polish

## Architecture

### High-Level Component Diagram

```mermaid
graph TD
    GameManager[Game Manager] --> PhaseController[Phase Controller]
    GameManager --> InputManager[Input Manager]
    
    PhaseController --> DefensePhase[Defense Phase Block]
    PhaseController --> TransitionPhase[Transition Phase Block]
    PhaseController --> ExitPhase[Exit Phase Block]
    
    InputManager --> PlayerController[Player Controller]
    
    PlayerController --> PlayerStateMachine[Player State Machine]
    PlayerController --> WeaponSystem[Weapon System]
    PlayerController --> HealthComponent[Health Component]
    
    WeaponSystem --> ProjectilePool[Projectile Pool]
    
    EnemySpawner[Enemy Spawner] --> EnemyController[Enemy Controller]
    EnemyController --> EnemyStateMachine[Enemy State Machine]
    EnemyController --> EnemyAI[Enemy AI]
    EnemyController --> HealthComponent
    
    EnemyAI --> Navigation[Navigation System]
    
    CameraController[Camera Controller] --> FixedCamera[Fixed Camera Mode]
    CameraController --> FollowCamera[Follow Camera Mode]
    
    ProjectilePool --> HeightSystem[Height Comparison System]
    HeightSystem --> CoverObject[Cover Objects]
    
    VisualOrderer[Sprite Ordering System] --> PlayerController
    VisualOrderer --> EnemyController
    VisualOrderer --> CoverObject
```

### Core Systems

1. **Game Manager**: Singleton that initializes systems and manages global state
2. **Phase Controller**: Executes phase blocks sequentially and monitors completion conditions
3. **Input Manager**: Abstracts input sources using Unity's Input System
4. **Player Controller**: Orchestrates player state, movement, shooting, and health
5. **Enemy System**: Spawner, controller, state machine, and AI behavior
6. **Navigation System**: 2D pathfinding around cover obstacles
7. **Camera Controller**: Manages camera modes and smooth transitions
8. **Height System**: Compares projectile and cover heights for blocking logic
9. **Visual Ordering System**: Updates sprite rendering order based on Y-position

## Components and Interfaces

### Implemented Components (Passos 1-2)

**PlayerInputReader** ✅
- Reads WASD/Gamepad movement and mouse/stick aiming
- Input actions created in code (no asset file needed)
- Handles aim source switching (mouse vs. stick with deadzone)
- Interface: `Move` property, `GetAimDirection(Vector2 origin, Camera cam)`

**PlayerStats** ✅
- ScriptableObject with all gameplay values
- Fields: Movement (trench/field speed, accel time), Shooting (projectile speed, damage, range), Dodge, Health, Parry
- Marked as `[CreateAssetMenu]` for easy asset creation
- Fully data-driven, no recompilation needed for tuning

**PlayerState** ✅
- Enum: `NaTrincheira`, `Saindo`, `Entrando`, `NoCampo`
- Future states: `Esquivando`, `Atingido`, `Morto`, `Parrying` (Passos 7, 12)

**PlayerController** ✅ (Partial - Passo 2 only)
- Requires: `Rigidbody2D`, `PlayerInputReader`
- Currently: Field movement (360°), aim tracking, optional aimPivot rotation
- Physics: Dynamic body, no gravity, interpolation
- Acceleration/deceleration via `Vector2.MoveTowards()` with `accelTime` curve
- Property: `AimDirection` (read-only, used by weapon system)
- TODO: State machine integration, trench rail logic, transitions

**FixedFieldCamera** ✅
- Orthographic camera for defense phase
- Maintains minimum viewport of 24×13.5 units (16:9 aspect ratio)
- Dynamic adjustment for different screen sizes
- TODO: Follow mode for exit phase (Passo 9)

**TrenchZone** ✅
- Defines trench geometry as a centered box
- Configurable: size, wall thickness, rail inset, exit gap, enter reach
- Creates 4 wall colliders at runtime: Parapeito (front), Fundo (back), limits (top/bottom)
- Key methods: `Contains()`, `IsAtParapetFront()`, `RailPosition()`, `ExitX()`
- Provides Gizmo visualization (yellow box, cyan rail, red parapet)
- Interface properties: `FrontWall` (collider reference), `RailX` (rail position)

### Core Components (Passos 3-11, TODO)

**PlayerController** (State Machine Integration - Passo 3)
- TODO: Integrate PlayerState enum for state transitions
- TODO: NaTrincheira state (Y-axis only, rail constraints)
- TODO: Saindo/Entrando transitions (0.25s, shooting disabled)
- TODO: State-specific movement logic

**WeaponSystem** (Passo 4)
- TODO: Handles player shooting mechanics
- Interface: `Fire(Vector2 direction, PlayerStats stats)`

**HealthComponent** (Passo 4)
- TODO: Reusable health and damage system
- Interface: `Initialize(int maxHealth)`, `TakeDamage(int amount)`, `SetInvulnerable(bool)`
- Events: `OnDamageTaken`, `OnDeath`

**EnemyController** (Passos 6, 8, 10)
- TODO: Enemy behavior orchestrator
- Interface: `Initialize(EnemyStats, Transform target)`, `ApplyStagger(float duration)`, `IsInState(EnemyState)`

## Correctness Properties

### Property 1: State Transitions Are Deterministic
For any given player state and input condition, the transition to the next state is always the same.

**Validates: Requirements 1.1, 2.1, 2.5, 3.1**

### Property 2: Health Cannot Go Below Zero
Player and enemy health always respects the invariant: `0 <= currentHealth <= maxHealth`

**Validates: Requirements 6.1, 6.4**

### Property 3: Invulnerability Frames Prevent Damage
During iframe periods (dodge, hit state), `TakeDamage()` calls have no effect.

**Validates: Requirements 5.5, 6.3**

### Property 4: Projectile Height Comparison Is Deterministic
For any projectile/cover combination, the blocking decision (block or pass-through) is always the same based on `projectile.height` vs `cover.height`.

**Validates: Requirements 7.3, 7.4, 7.5**

### Property 5: Sprite Rendering Order Reflects Y-Position
Entities with lower Y-position always render behind entities with higher Y-position.

**Validates: Requirements 8.1, 8.2, 8.3**
- State Machine: Manages EnemyState transitions

**NavigationAgent**
- 2D pathfinding and movement
- Interface: `SetDestination(Vector2)`, `HasReachedDestination()`, `OnObstacleDetected()`

**CameraController**
- Multi-mode camera system
- Interface: `SetFixedMode(Vector3)`, `SetFollowMode(Transform, Bounds)`, `TransitionToFollowMode(Transform, Bounds, float)`, `ApplyShake(float, float)`

**Projectile**
- Pooled projectile with height-based collision
- Interface: `Initialize(Vector3 pos, Vector2 dir, float speed, int damage, float height, float range, ProjectileOwner)`, `Redirect(Vector2, float speedMult, float damageMult)`

**CoverObject**
- Static obstacle with height value
- Interface: `Height` property (read-only)

**SpriteOrderer**
- Automatic Y-position based sprite sorting
- Interface: Automatic, no public methods (updates in LateUpdate)

### Component Dependencies

```
GameManager
└── PhaseController
    ├── DefensePhaseBlock
    ├── TransitionPhaseBlock
    └── ExitPhaseBlock

InputManager
└── PlayerController
    ├── WeaponSystem
    │   └── ProjectilePool
    ├── HealthComponent
    └── PlayerStateMachine

EnemySpawner
└── EnemyController
    ├── EnemyStateMachine
    ├── NavigationAgent
    └── HealthComponent

CameraController (singleton)
HeightComparisonSystem (static utility)
AudioManager (singleton)
```

## Data Models

### ScriptableObject Data Assets

#### PlayerStats
```csharp
// Validates: Requirements 1.2, 1.3, 1.4, 3.2, 3.3, 5.2, 6.1
public class PlayerStats : ScriptableObject
{
    [Header("Movement")]
    public float trenchSpeed = 5f;              // Req 1.2
    public float fieldSpeed = 4.5f;             // Req 3.2
    public float accelerationTime = 0.08f;      // Req 1.3, 1.4, 3.3
    
    [Header("Combat")]
    public int maxHealth = 5;                   // Req 6.1
    public float damageCooldown = 0.6f;         // Req 6.3
    
    [Header("Dodge")]
    public float dodgeDistance = 3f;            // Req 5.2
    public float dodgeDuration = 0.2f;          // Req 5.2
    public float dodgeIframeDuration = 0.15f;   // Req 5.5
    public float dodgeCooldown = 0.8f;          // Req 5.6
    
    [Header("Transitions")]
    public float transitionDuration = 0.25f;    // Req 2.2, 2.6
    
    [Header("Parry")]
    public float parryWindowDuration = 0.15f;   // Req 21.1
    public float parryRadius = 1.2f;            // Req 21.2
    public float parryArcDegrees = 90f;         // Req 21.2
    public float parryCooldown = 0.5f;          // Req 21.6
    public float parrySpeedMultiplier = 1.5f;   // Req 21.4
    public float parryDamageMultiplier = 2f;    // Req 21.4
    public float parryStaggerDuration = 1f;     // Req 21.5
}
```

#### WeaponStats
```csharp
// Validates: Requirements 4.4, 4.5, 4.6
public class WeaponStats : ScriptableObject
{
    public float projectileSpeed = 18f;         // Req 4.4
    public int projectileDamage = 1;            // Req 4.5
    public float projectileHeight = 1.2f;       // Req 4.5
    public float projectileMaxRange = 20f;      // Req 4.6
    public float fireRate = 1f;                 // Single shot per input
}
```

#### EnemyStats
```csharp
// Validates: Requirements 9.1, 10.1, 11.1
public class EnemyStats : ScriptableObject
{
    public EnemyType enemyType;
    public int maxHealth;
    public float moveSpeed;
    
    [Header("Rifleman")]
    public float minFiringDistance = 6f;        // Req 9.2
    public float maxFiringDistance = 9f;        // Req 9.2
    public float telegraphDuration = 0.4f;      // Req 9.4
    public float attackCooldown = 1.5f;         // Req 9.6
    
    [Header("Raider")]
    public float meleeRange = 1.5f;             // Req 10.3
    public float raiderTelegraphDuration = 0.5f;// Req 10.3
    public int meleeDamage = 1;                 // Req 10.4
    
    [Header("Mini-Boss")]
    public float chargeTelegraphDuration = 0.8f;// Req 11.2
    public int chargeDamage = 2;                // Req 11.3
    public int spreadProjectileCount = 5;       // Req 11.5
    public float spreadAngle = 45f;             // Req 11.5
    public float phaseTransitionHealthPercent = 0.5f; // Req 11.6
}
```

#### WaveDefinition
```csharp
// Validates: Requirement 13
public class WaveDefinition : ScriptableObject
{
    public int waveNumber;
    public List<EnemySpawnData> enemies;
    public float delayAfterPreviousWave = 5f;   // Req 13.2, 13.3
    
    [System.Serializable]
    public struct EnemySpawnData
    {
        public EnemyStats enemyStats;
        public Vector2 spawnPosition;
    }
}
```

#### PhaseBlockDefinition
```csharp
// Validates: Requirements 13, 14, 15
public class PhaseBlockDefinition : ScriptableObject
{
    public PhaseBlockType blockType;
    public List<WaveDefinition> waves;          // For Defense blocks
    public float mapWidth = 60f;                // For Exit blocks (Req 15.1)
    public int exitPhaseEnemyCount = 6;         // Req 15.1
    public float cameraTransitionDuration = 1.5f; // Req 14.2
}
```

### Runtime Data Structures

#### Player State
```csharp
public enum PlayerState
{
    NaTrincheira,    // In trench (Req 1.1)
    Saindo,          // Exiting trench (Req 2.1)
    NoCampo,         // In field (Req 3.1)
    Entrando,        // Entering trench (Req 2.5)
    Esquivando,      // Dodging (Req 5.1)
    Atingido,        // Hit (Req 6.3)
    Morto,           // Dead (Req 6.4)
    Parrying         // Parrying (Req 21.1)
}
```

#### Enemy State
```csharp
public enum EnemyState
{
    Surgir,          // Spawning
    Aproximar,       // Approaching (Req 9.2, 10.2)
    Posicionar,      // Positioning (Req 9.3)
    Telegrafar,      // Telegraphing attack (Req 9.4, 10.3)
    Atacar,          // Attacking (Req 9.5, 10.4)
    Recuperar,       // Recovering
    Atordoado,       // Staggered (Req 21.5)
    Morrer           // Dying (Req 9.7, 10.6, 11.7)
}
```

## Component Design

### Player Controller

**Validates: Requirements 1-6, 17, 21**

The Player Controller is the central component orchestrating all player behavior.

```csharp
public class PlayerController : MonoBehaviour
{
    // Dependencies
    [SerializeField] private PlayerStats stats;
    [SerializeField] private WeaponSystem weapon;
    private HealthComponent health;
    private Rigidbody2D rb;
    private CircleCollider2D footprint;
    private BoxCollider2D hurtbox;
    
    // State
    private PlayerState currentState;
    private Vector2 movementInput;
    private Vector2 aimDirection;
    private float stateTimer;
    
    // Trench boundaries
    private float trenchMinY;
    private float trenchMaxY;
    private float trenchExitX;
    
    // Dodge state
    private bool canDodge = true;
    private Vector2 dodgeDirection;
    
    // Parry state
    private bool canParry = true;
    private float parryTimer;
    
    public void Initialize(PlayerStats playerStats, Bounds trenchBounds)
    {
        stats = playerStats;
        health = GetComponent<HealthComponent>();
        health.Initialize(stats.maxHealth);
        health.OnDamageTaken += HandleDamageTaken;
        health.OnDeath += HandleDeath;
        
        // Set trench boundaries (Req 1.1, 1.5)
        trenchMinY = trenchBounds.min.y;
        trenchMaxY = trenchBounds.max.y;
        trenchExitX = trenchBounds.max.x;
        
        currentState = PlayerState.NaTrincheira;
    }
    
    private void Update()
    {
        stateTimer += Time.deltaTime;
        
        switch (currentState)
        {
            case PlayerState.NaTrincheira:
                UpdateTrenchMovement();      // Req 1
                UpdateAiming();              // Req 4.1, 4.2
                break;
                
            case PlayerState.Saindo:
                UpdateTransition();          // Req 2.2, 2.4
                break;
                
            case PlayerState.NoCampo:
                UpdateFieldMovement();       // Req 3
                UpdateAiming();              // Req 4.1, 4.2
                break;
                
            case PlayerState.Entrando:
                UpdateTransition();          // Req 2.6, 2.7
                break;
                
            case PlayerState.Esquivando:
                UpdateDodge();               // Req 5
                break;
                
            case PlayerState.Atingido:
                UpdateHitState();            // Req 6.3
                break;
                
            case PlayerState.Parrying:
                UpdateParry();               // Req 21
                break;
        }
    }
    
    private void UpdateTrenchMovement()
    {
        // Req 1.2, 1.3, 1.4, 1.5: Y-axis only movement with acceleration
        float targetY = movementInput.y * stats.trenchSpeed;
        float newY = Mathf.Lerp(rb.velocity.y, targetY, 
            Time.deltaTime / stats.accelerationTime);
        
        newY = Mathf.Clamp(newY, trenchMinY, trenchMaxY);
        rb.velocity = new Vector2(0, newY);
        
        // Check for exit input (Req 2.1)
        if (movementInput.x > 0 && transform.position.x >= trenchExitX - 0.5f)
        {
            TransitionState(PlayerState.Saindo);
        }
    }
    
    private void UpdateFieldMovement()
    {
        // Req 3.1, 3.2, 3.3: 360-degree movement
        Vector2 targetVelocity = movementInput.normalized * stats.fieldSpeed;
        rb.velocity = Vector2.Lerp(rb.velocity, targetVelocity, 
            Time.deltaTime / stats.accelerationTime);
        
        // Check for trench entry (Req 2.5)
        if (movementInput.x < 0 && transform.position.x <= trenchExitX + 0.5f)
        {
            TransitionState(PlayerState.Entrando);
        }
    }
    
    public void OnShootInput()
    {
        // Req 4.3: Fire projectile if in valid state
        if (currentState == PlayerState.NaTrincheira || 
            currentState == PlayerState.NoCampo)
        {
            weapon.Fire(aimDirection, stats);
        }
    }
    
    public void OnDodgeInput()
    {
        // Req 5.1: Start dodge if cooldown elapsed
        if (!canDodge) return;
        
        // Req 5.2, 5.3: Determine dodge direction
        dodgeDirection = movementInput.magnitude > 0.1f 
            ? movementInput.normalized 
            : aimDirection;
        
        // Req 5.4: Constrain to Y-axis in trench
        if (currentState == PlayerState.NaTrincheira)
        {
            dodgeDirection = new Vector2(0, dodgeDirection.y);
        }
        
        TransitionState(PlayerState.Esquivando);
        canDodge = false;
        StartCoroutine(DodgeCooldownCoroutine());
    }
    
    private void UpdateDodge()
    {
        // Req 5.2: Move over 0.2 seconds
        float progress = stateTimer / stats.dodgeDuration;
        
        if (progress >= 1f)
        {
            // Return to previous context state
            TransitionState(transform.position.x < trenchExitX 
                ? PlayerState.NaTrincheira 
                : PlayerState.NoCampo);
            return;
        }
        
        // Smooth dash movement
        rb.velocity = dodgeDirection * (stats.dodgeDistance / stats.dodgeDuration);
        
        // Req 5.5: Iframes during first 0.15 seconds
        health.SetInvulnerable(stateTimer < stats.dodgeIframeDuration);
    }
    
    public void OnParryInput()
    {
        // Req 21.1: Activate parry window
        if (!canParry) return;
        
        TransitionState(PlayerState.Parrying);
        canParry = false;
        parryTimer = 0f;
        StartCoroutine(ParryCooldownCoroutine());
    }
    
    private void UpdateParry()
    {
        parryTimer += Time.deltaTime;
        
        // Req 21.1: 0.15 second window
        if (parryTimer < stats.parryWindowDuration)
        {
            // Req 21.2: Check 90-degree arc for projectiles/attacks
            CheckParryArea();
        }
        else
        {
            // Window expired, return to previous state
            TransitionState(transform.position.x < trenchExitX 
                ? PlayerState.NaTrincheira 
                : PlayerState.NoCampo);
        }
    }
    
    private void CheckParryArea()
    {
        // Req 21.2: 90-degree arc, 1.2 unit radius
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, 
            stats.parryRadius, 
            LayerMask.GetMask("EnemyProjectile", "Enemy"));
        
        foreach (var hit in hits)
        {
            Vector2 toTarget = hit.transform.position - transform.position;
            float angle = Vector2.Angle(aimDirection, toTarget);
            
            if (angle > stats.parryArcDegrees / 2f) continue;
            
            // Check if projectile
            var projectile = hit.GetComponent<Projectile>();
            if (projectile != null)
            {
                // Req 21.3, 21.4: Redirect with amplified speed and damage
                projectile.Redirect(
                    aimDirection, 
                    stats.parrySpeedMultiplier, 
                    stats.parryDamageMultiplier);
                return;
            }
            
            // Check if enemy in telegraph state
            var enemy = hit.GetComponent<EnemyController>();
            if (enemy != null && enemy.IsInState(EnemyState.Telegrafar))
            {
                // Req 21.5: Apply 1 second stagger
                enemy.ApplyStagger(stats.parryStaggerDuration);
                return;
            }
        }
    }
    
    private void HandleDamageTaken(int damage)
    {
        // Req 6.2: Take damage only if not invulnerable
        // Req 6.3: Transition to hit state with iframes
        if (currentState != PlayerState.Morto)
        {
            TransitionState(PlayerState.Atingido);
            health.SetInvulnerable(true);
            Invoke(nameof(ClearHitState), stats.damageCooldown);
        }
    }
    
    private void HandleDeath()
    {
        // Req 6.4, 6.5: Transition to death state
        TransitionState(PlayerState.Morto);
        GameManager.Instance.ShowDefeatScreen();
    }
    
    private void TransitionState(PlayerState newState)
    {
        currentState = newState;
        stateTimer = 0f;
        
        // State entry logic
        if (newState == PlayerState.Esquivando)
        {
            health.SetInvulnerable(true);
        }
    }
}
```

### Weapon System

**Validates: Requirement 4**

```csharp
public class WeaponSystem : MonoBehaviour
{
    [SerializeField] private WeaponStats stats;
    [SerializeField] private Transform firePoint;
    private ProjectilePool projectilePool;
    
    public void Fire(Vector2 direction, PlayerStats playerStats)
    {
        // Req 4.3, 4.4, 4.5: Fire projectile
        var projectile = projectilePool.Get();
        projectile.Initialize(
            firePoint.position,
            direction,
            stats.projectileSpeed,
            stats.projectileDamage,
            stats.projectileHeight,
            stats.projectileMaxRange,
            ProjectileOwner.Player
        );
        
        // Game feel: camera shake (Req 20.2)
        CameraController.Instance.ApplyShake(0.1f, 0.1f);
    }
}
```

### Projectile System

**Validates: Requirements 4.6, 4.7, 7**

```csharp
public class Projectile : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private int damage;
    private float height;
    private float maxRange;
    private Vector3 origin;
    private ProjectileOwner owner;
    private bool isRedirected = false;
    
    public void Initialize(Vector3 startPos, Vector2 dir, float spd, 
        int dmg, float h, float range, ProjectileOwner own)
    {
        transform.position = startPos;
        origin = startPos;
        direction = dir.normalized;
        speed = spd;
        damage = dmg;
        height = h;
        maxRange = range;
        owner = own;
    }
    
    private void Update()
    {
        // Move projectile
        transform.position += (Vector3)direction * speed * Time.deltaTime;
        
        // Req 4.6: Destroy after max range
        if (Vector3.Distance(origin, transform.position) >= maxRange)
        {
            ReturnToPool();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check cover (Req 7.3, 7.4, 7.5)
        var cover = collision.GetComponent<CoverObject>();
        if (cover != null)
        {
            // Req 7.4: Block if cover height > projectile height
            if (cover.Height > height)
            {
                ReturnToPool();
                return;
            }
            // Req 7.5: Pass through if cover height <= projectile height
            return;
        }
        
        // Req 4.7: Damage enemies
        if (owner == ProjectileOwner.Player)
        {
            var enemy = collision.GetComponent<HealthComponent>();
            if (enemy != null && enemy.CompareTag("Enemy"))
            {
                enemy.TakeDamage(damage);
                
                // Game feel: hit stop (Req 20.1)
                GameManager.Instance.ApplyHitStop(0.05f);
                
                ReturnToPool();
            }
        }
        else if (owner == ProjectileOwner.Enemy)
        {
            var player = collision.GetComponent<PlayerController>();
            if (player != null)
            {
                player.GetComponent<HealthComponent>().TakeDamage(damage);
                ReturnToPool();
            }
        }
    }
    
    public void Redirect(Vector2 newDirection, float speedMult, float damageMult)
    {
        // Req 21.3, 21.4: Parry redirects projectile
        direction = newDirection.normalized;
        speed *= speedMult;
        damage = Mathf.RoundToInt(damage * damageMult);
        owner = ProjectileOwner.Player; // Now belongs to player
        isRedirected = true;
        
        // Reset origin for range calculation
        origin = transform.position;
    }
}
```

### Health Component

**Validates: Requirement 6**

```csharp
public class HealthComponent : MonoBehaviour
{
    private int currentHealth;
    private int maxHealth;
    private bool isInvulnerable = false;
    
    public event Action<int> OnDamageTaken;
    public event Action OnDeath;
    
    public void Initialize(int max)
    {
        maxHealth = max;
        currentHealth = maxHealth;
    }
    
    public void TakeDamage(int amount)
    {
        // Req 6.2: Only take damage if not invulnerable
        if (isInvulnerable) return;
        
        currentHealth -= amount;
        OnDamageTaken?.Invoke(amount);
        
        // Game feel: damage flash (Req 20.4, 20.5)
        GetComponent<SpriteRenderer>()?.Flash();
        
        // Req 6.4: Check death
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnDeath?.Invoke();
        }
    }
    
    public void SetInvulnerable(bool invulnerable)
    {
        isInvulnerable = invulnerable;
    }
}
```

### Enemy Controller

**Validates: Requirements 9, 10, 11**

```csharp
public class EnemyController : MonoBehaviour
{
    [SerializeField] private EnemyStats stats;
    private EnemyStateMachine stateMachine;
    private HealthComponent health;
    private NavigationAgent navigation;
    private Transform target;
    
    private EnemyState currentState;
    private float stateTimer;
    
    public void Initialize(EnemyStats enemyStats, Transform playerTransform)
    {
        stats = enemyStats;
        target = playerTransform;
        
        health = GetComponent<HealthComponent>();
        health.Initialize(stats.maxHealth);
        health.OnDeath += HandleDeath;
        
        navigation = GetComponent<NavigationAgent>();
        
        currentState = EnemyState.Surgir;
        TransitionToState(EnemyState.Aproximar);
    }
    
    private void Update()
    {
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
                
            case EnemyState.Atordoado:
                UpdateStagger();
                break;
        }
    }
    
    private void UpdateApproach()
    {
        switch (stats.enemyType)
        {
            case EnemyType.Rifleman:
                // Req 9.2: Approach until 6-9 units away
                float distToPlayer = Vector2.Distance(transform.position, target.position);
                if (distToPlayer >= stats.minFiringDistance && 
                    distToPlayer <= stats.maxFiringDistance)
                {
                    TransitionToState(EnemyState.Posicionar);
                }
                else
                {
                    navigation.SetDestination(target.position);
                }
                break;
                
            case EnemyType.Raider:
                // Req 10.2: Move directly toward player
                navigation.SetDestination(target.position);
                
                // Req 10.3: Enter melee range
                if (Vector2.Distance(transform.position, target.position) <= stats.meleeRange)
                {
                    TransitionToState(EnemyState.Telegrafar);
                }
                break;
                
            case EnemyType.MiniBoss:
                // Boss-specific approach logic
                UpdateMiniBossPattern();
                break;
        }
    }
    
    private void UpdatePositioning()
    {
        // Req 9.3: Navigate to nearest cover
        var nearestCover = FindNearestCover();
        if (nearestCover != null)
        {
            navigation.SetDestination(nearestCover.transform.position);
            
            if (navigation.HasReachedDestination())
            {
                TransitionToState(EnemyState.Telegrafar);
            }
        }
    }
    
    private void UpdateTelegraph()
    {
        float telegraphDuration = stats.enemyType == EnemyType.Rifleman 
            ? stats.telegraphDuration 
            : stats.raiderTelegraphDuration;
        
        // Req 9.4, 10.3, 11.2: Display telegraph
        if (stateTimer == 0)
        {
            ShowTelegraph();
        }
        
        // Complete after duration
        if (stateTimer >= telegraphDuration)
        {
            TransitionToState(EnemyState.Atacar);
        }
    }
    
    private void UpdateAttack()
    {
        switch (stats.enemyType)
        {
            case EnemyType.Rifleman:
                // Req 9.5: Fire projectile
                FireProjectile();
                // Req 9.6: Wait 1.5 seconds before next cycle
                StartCoroutine(AttackCooldown(stats.attackCooldown));
                break;
                
            case EnemyType.Raider:
                // Req 10.4: Execute melee attack
                ExecuteMeleeAttack();
                break;
                
            case EnemyType.MiniBoss:
                ExecuteMiniBossAttack();
                break;
        }
        
        TransitionToState(EnemyState.Aproximar);
    }
    
    private void ExecuteMiniBossAttack()
    {
        // Determine attack based on health percentage
        float healthPercent = (float)health.CurrentHealth / stats.maxHealth;
        
        // Req 11.6: Change patterns at 50% health
        if (healthPercent <= stats.phaseTransitionHealthPercent)
        {
            // Phase 2 attack pattern
            ExecuteSpreadAttack();
        }
        else
        {
            // Phase 1 attack pattern
            ExecuteChargeAttack();
        }
    }
    
    private void ExecuteChargeAttack()
    {
        // Req 11.3: Charge attack dealing 2 damage
        Vector2 chargeDirection = (target.position - transform.position).normalized;
        // Implement charge logic
    }
    
    private void ExecuteSpreadAttack()
    {
        // Req 11.5: Fire 5 projectiles in fan pattern
        float baseAngle = Mathf.Atan2(
            target.position.y - transform.position.y,
            target.position.x - transform.position.x) * Mathf.Rad2Deg;
        
        float angleStep = stats.spreadAngle / (stats.spreadProjectileCount - 1);
        float startAngle = baseAngle - stats.spreadAngle / 2f;
        
        for (int i = 0; i < stats.spreadProjectileCount; i++)
        {
            float angle = startAngle + angleStep * i;
            Vector2 direction = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad)
            );
            FireProjectileInDirection(direction);
        }
    }
    
    public void ApplyStagger(float duration)
    {
        // Req 21.5: Apply stagger state
        TransitionToState(EnemyState.Atordoado);
        Invoke(nameof(ExitStagger), duration);
    }
    
    private void HandleDeath()
    {
        // Req 9.7, 10.6, 11.7: Remove from scene
        TransitionToState(EnemyState.Morrer);
        Destroy(gameObject, 0.5f); // Small delay for death animation
    }
    
    public bool IsInState(EnemyState state)
    {
        return currentState == state;
    }
    
    private void TransitionToState(EnemyState newState)
    {
        currentState = newState;
        stateTimer = 0f;
    }
}
```

### Navigation System

**Validates: Requirement 12**

```csharp
public class NavigationAgent : MonoBehaviour
{
    private Vector2 destination;
    private List<Vector2> path;
    private int currentPathIndex;
    private float moveSpeed;
    
    public void SetDestination(Vector2 target)
    {
        // Req 12.1: Calculate path avoiding obstacles
        path = PathfindingSystem.Instance.FindPath(
            transform.position, 
            target, 
            LayerMask.GetMask("Cover"));
        
        currentPathIndex = 0;
        destination = target;
    }
    
    private void Update()
    {
        if (path == null || path.Count == 0) return;
        
        // Move along path
        Vector2 currentTarget = path[currentPathIndex];
        Vector2 direction = (currentTarget - (Vector2)transform.position).normalized;
        
        transform.position += (Vector3)direction * moveSpeed * Time.deltaTime;
        
        // Check if reached waypoint
        if (Vector2.Distance(transform.position, currentTarget) < 0.1f)
        {
            currentPathIndex++;
            
            // Req 12.3: Stop when destination reached
            if (currentPathIndex >= path.Count)
            {
                path = null;
            }
        }
    }
    
    public bool HasReachedDestination()
    {
        return path == null || path.Count == 0;
    }
    
    public void OnObstacleDetected()
    {
        // Req 12.2: Recalculate path
        if (destination != Vector2.zero)
        {
            SetDestination(destination);
        }
    }
}
```

### Cover Object

**Validates: Requirement 7**

```csharp
public class CoverObject : MonoBehaviour
{
    [SerializeField] private float height = 1.0f; // Req 7.2
    
    public float Height => height;
    
    private void Start()
    {
        // Req 7.2: Assign height on creation
        // Height configured in inspector or ScriptableObject
    }
}
```

### Camera Controller

**Validates: Requirement 18**

```csharp
public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }
    
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform target;
    
    private CameraMode currentMode;
    private Vector3 fixedPosition;
    private Bounds mapBounds;
    private float transitionProgress;
    private float transitionDuration = 1.5f;
    private Vector3 transitionStartPos;
    private Vector3 transitionEndPos;
    
    public void SetFixedMode(Vector3 position)
    {
        // Req 18.1: Fixed position for defense phase
        currentMode = CameraMode.Fixed;
        fixedPosition = position;
        
        // Set orthographic size for 24x13.5 view in 16:9
        mainCamera.orthographicSize = 13.5f / 2f;
    }
    
    public void SetFollowMode(Transform followTarget, Bounds bounds)
    {
        // Req 18.2: Follow mode for exit phase
        currentMode = CameraMode.Follow;
        target = followTarget;
        mapBounds = bounds;
    }
    
    public void TransitionToFollowMode(Transform followTarget, Bounds bounds, float duration)
    {
        // Req 14.2, 18.4: Smooth transition over 1.5 seconds
        transitionStartPos = transform.position;
        transitionEndPos = followTarget.position;
        transitionDuration = duration;
        transitionProgress = 0f;
        
        currentMode = CameraMode.Transitioning;
        target = followTarget;
        mapBounds = bounds;
    }
    
    private void LateUpdate()
    {
        switch (currentMode)
        {
            case CameraMode.Fixed:
                transform.position = fixedPosition;
                break;
                
            case CameraMode.Follow:
                UpdateFollowCamera();
                break;
                
            case CameraMode.Transitioning:
                UpdateTransition();
                break;
        }
    }
    
    private void UpdateFollowCamera()
    {
        if (target == null) return;
        
        Vector3 targetPos = target.position;
        
        // Req 18.3: Clamp to map boundaries
        targetPos.x = Mathf.Clamp(targetPos.x, 
            mapBounds.min.x + mainCamera.orthographicSize * mainCamera.aspect,
            mapBounds.max.x - mainCamera.orthographicSize * mainCamera.aspect);
        
        targetPos.y = Mathf.Clamp(targetPos.y,
            mapBounds.min.y + mainCamera.orthographicSize,
            mapBounds.max.y - mainCamera.orthographicSize);
        
        targetPos.z = transform.position.z;
        transform.position = targetPos;
    }
    
    private void UpdateTransition()
    {
        transitionProgress += Time.deltaTime / transitionDuration;
        
        if (transitionProgress >= 1f)
        {
            // Transition complete (Req 14.3)
            currentMode = CameraMode.Follow;
            transitionProgress = 1f;
        }
        
        // Smooth interpolation
        Vector3 pos = Vector3.Lerp(transitionStartPos, target.position, transitionProgress);
        pos.z = transform.position.z;
        transform.position = pos;
    }
    
    public void ApplyShake(float intensity, float duration)
    {
        // Req 20.2, 20.3: Camera shake effect
        StartCoroutine(ShakeCoroutine(intensity, duration));
    }
    
    private IEnumerator ShakeCoroutine(float intensity, float duration)
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * intensity;
            float y = Random.Range(-1f, 1f) * intensity;
            
            transform.localPosition = originalPos + new Vector3(x, y, 0);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        transform.localPosition = originalPos;
    }
}

public enum CameraMode
{
    Fixed,
    Follow,
    Transitioning
}
```

### Phase Controller

**Validates: Requirements 13, 14, 15**

```csharp
public class PhaseController : MonoBehaviour
{
    [SerializeField] private List<PhaseBlockDefinition> phaseBlocks;
    private int currentBlockIndex = 0;
    private PhaseBlock currentBlock;
    
    public void StartPhaseSequence()
    {
        currentBlockIndex = 0;
        LoadNextBlock();
    }
    
    private void LoadNextBlock()
    {
        if (currentBlockIndex >= phaseBlocks.Count)
        {
            // All phases complete
            return;
        }
        
        var blockDef = phaseBlocks[currentBlockIndex];
        
        switch (blockDef.blockType)
        {
            case PhaseBlockType.Defense:
                currentBlock = new DefensePhaseBlock(blockDef);
                break;
                
            case PhaseBlockType.Transition:
                currentBlock = new TransitionPhaseBlock(blockDef);
                break;
                
            case PhaseBlockType.Exit:
                currentBlock = new ExitPhaseBlock(blockDef);
                break;
        }
        
        currentBlock.OnBlockComplete += HandleBlockComplete;
        currentBlock.Start();
    }
    
    private void HandleBlockComplete()
    {
        currentBlockIndex++;
        LoadNextBlock();
    }
}

// Defense Phase Block
public class DefensePhaseBlock : PhaseBlock
{
    private List<WaveDefinition> waves;
    private int currentWaveIndex = 0;
    
    public override void Start()
    {
        // Req 13.5: Set camera to fixed mode
        CameraController.Instance.SetFixedMode(new Vector3(12, 0, -10));
        
        SpawnNextWave();
    }
    
    private void SpawnNextWave()
    {
        if (currentWaveIndex >= waves.Count)
        {
            // Req 13.4: All waves defeated
            Complete();
            return;
        }
        
        var wave = waves[currentWaveIndex];
        
        // Req 13.1, 13.2, 13.3: Spawn enemies for wave
        foreach (var enemyData in wave.enemies)
        {
            EnemySpawner.Instance.SpawnEnemy(
                enemyData.enemyStats,
                enemyData.spawnPosition);
        }
        
        currentWaveIndex++;
        
        // Wait for all enemies defeated before next wave
        StartCoroutine(WaitForWaveComplete(wave.delayAfterPreviousWave));
    }
    
    private IEnumerator WaitForWaveComplete(float delay)
    {
        // Wait until all enemies dead
        yield return new WaitUntil(() => EnemySpawner.Instance.GetActiveEnemyCount() == 0);
        
        // Req 13.2, 13.3: Wait 5 seconds
        yield return new WaitForSeconds(delay);
        
        SpawnNextWave();
    }
}

// Transition Phase Block
public class TransitionPhaseBlock : PhaseBlock
{
    public override void Start()
    {
        // Req 14.1: Play whistle sound
        AudioManager.Instance.PlaySound("Whistle");
        
        // Req 14.2: Transition camera to follow mode
        var player = GameObject.FindWithTag("Player").transform;
        var exitBounds = new Bounds(new Vector3(30, 0, 0), new Vector3(60, 20, 1));
        
        CameraController.Instance.TransitionToFollowMode(
            player, 
            exitBounds, 
            definition.cameraTransitionDuration);
        
        // Req 14.3: Complete when transition done
        StartCoroutine(WaitForTransition());
    }
    
    private IEnumerator WaitForTransition()
    {
        yield return new WaitForSeconds(definition.cameraTransitionDuration);
        Complete();
    }
}

// Exit Phase Block
public class ExitPhaseBlock : PhaseBlock
{
    public override void Start()
    {
        // Req 15.1: Create 60 unit wide map with 6 enemies
        CreateExitMap();
        
        // Req 15.2: Place mini-boss
        SpawnMiniBoss();
        
        // Req 15.3: Camera follows player with boundaries
        var player = GameObject.FindWithTag("Player").transform;
        var mapBounds = new Bounds(
            new Vector3(definition.mapWidth / 2f, 0, 0),
            new Vector3(definition.mapWidth, 20, 1));
        
        CameraController.Instance.SetFollowMode(player, mapBounds);
    }
    
    private void SpawnMiniBoss()
    {
        var miniBoss = EnemySpawner.Instance.SpawnEnemy(
            miniBossStats,
            new Vector2(definition.mapWidth - 5f, 0));
        
        miniBoss.GetComponent<HealthComponent>().OnDeath += HandleMiniBossDefeated;
    }
    
    private void HandleMiniBossDefeated()
    {
        // Req 15.4: Victory when mini-boss defeated
        GameManager.Instance.ShowVictoryScreen();
        Complete();
    }
}
```

### Input Manager

**Validates: Requirement 17**

```csharp
public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerController playerController;
    
    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        playerController = FindObjectOfType<PlayerController>();
    }
    
    private void Update()
    {
        // Req 17.1: Movement input (WASD or left stick)
        Vector2 moveInput = playerInput.actions["Move"].ReadValue<Vector2>();
        playerController.SetMovementInput(moveInput);
        
        // Req 17.2: Aim input (mouse or right stick)
        Vector2 aimInput = GetAimInput();
        playerController.SetAimInput(aimInput);
        
        // Req 17.3: Shoot (left mouse or right trigger)
        if (playerInput.actions["Shoot"].triggered)
        {
            playerController.OnShootInput();
        }
        
        // Req 17.4: Dodge (Space or A/X button)
        if (playerInput.actions["Dodge"].triggered)
        {
            playerController.OnDodgeInput();
        }
        
        // Parry input
        if (playerInput.actions["Parry"].triggered)
        {
            playerController.OnParryInput();
        }
        
        // Req 17.5: Restart (R or Start)
        if (playerInput.actions["Restart"].triggered)
        {
            GameManager.Instance.RestartLevel();
        }
    }
    
    private Vector2 GetAimInput()
    {
        // Check control scheme
        if (playerInput.currentControlScheme == "Keyboard&Mouse")
        {
            // Req 17.2: Mouse position to world space
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            return (mousePos - (Vector2)playerController.transform.position).normalized;
        }
        else
        {
            // Req 17.2: Right analog stick
            return playerInput.actions["Aim"].ReadValue<Vector2>().normalized;
        }
    }
}
```

### Sprite Ordering System

**Validates: Requirement 8**

```csharp
public class SpriteOrderer : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    private void LateUpdate()
    {
        // Req 8.1, 8.2, 8.3: Order by Y-position
        // Lower Y = behind (lower sorting order)
        spriteRenderer.sortingOrder = Mathf.RoundToInt(-transform.position.y * 100);
    }
}
```

### Game Manager

**Validates: Requirements 16, 20**

```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [SerializeField] private GameObject defeatScreen;
    [SerializeField] private GameObject victoryScreen;
    
    private bool isGamePaused = false;
    
    public void ShowDefeatScreen()
    {
        // Req 16.1, 16.2: Display defeat screen with restart
        defeatScreen.SetActive(true);
        Time.timeScale = 0f;
    }
    
    public void ShowVictoryScreen()
    {
        // Req 15.5: Display victory screen with restart
        victoryScreen.SetActive(true);
        Time.timeScale = 0f;
    }
    
    public void RestartLevel()
    {
        // Req 16.3: Reset and restart
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void ApplyHitStop(float duration)
    {
        // Req 20.1: Pause for 40-60ms on hit
        if (!isGamePaused)
        {
            StartCoroutine(HitStopCoroutine(duration));
        }
    }
    
    private IEnumerator HitStopCoroutine(float duration)
    {
        isGamePaused = true;
        float originalTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        
        yield return new WaitForSecondsRealtime(duration);
        
        Time.timeScale = originalTimeScale;
        isGamePaused = false;
    }
}
```

## Physics and Collision Setup

### Layer Configuration

**Validates: Requirements 3.4, 3.5, 4.7**

| Layer | Description |
|-------|-------------|
| Player | Player GameObject with footprint and hurtbox |
| PlayerProjectile | Projectiles fired by player |
| Enemy | Enemy GameObjects with footprint and hurtbox |
| EnemyProjectile | Projectiles fired by enemies |
| Cover | Cover objects with footprint colliders |
| TrenchBounds | Invisible boundaries defining trench rail |

### Collision Matrix

| Layer | Player | PlayerProjectile | Enemy | EnemyProjectile | Cover |
|-------|--------|------------------|-------|-----------------|-------|
| Player | ❌ | ❌ | Footprint only | ✅ | Footprint only |
| PlayerProjectile | ❌ | ❌ | ✅ | ❌ | Height check |
| Enemy | Footprint only | ✅ | ❌ | ❌ | Footprint only |
| EnemyProjectile | ✅ | ❌ | ❌ | ❌ | Height check |
| Cover | Footprint only | Height check | Footprint only | Height check | ❌ |

### Collider Setup

Each entity has two colliders:
- **Footprint** (CircleCollider2D, small radius at base): Used for movement blocking (Req 3.4, 3.5)
- **Hurtbox** (BoxCollider2D or CircleCollider2D, larger): Used for damage (Req 4.7, 6.2)

## Error Handling

### Invalid State Transitions
- Log warning and prevent transition if invalid
- Fallback to safe state (NoCampo or NaTrincheira for player)

### Missing References
- Validate all required components in Awake()
- Display error message if critical component missing

### Pathfinding Failures
- If no path found, enemy moves directly toward target
- Recalculate path every 0.5 seconds if blocked

### Audio/Visual Failures
- Game continues if audio fails to play
- Use default sprite if telegraph visual missing

## Testing Strategy

### Unit Tests (C# NUnit)
- PlayerStats data validation
- State transition logic
- Height comparison calculations
- Projectile range calculations

### Integration Tests (Unity Test Framework)
- Player movement in trench vs field
- Projectile-cover interactions
- Enemy pathfinding around obstacles
- Phase transitions

### Manual Playtest Checklist
- Complete run from defense through victory (Req 13-15)
- Defeat and restart flow (Req 16)
- All input methods work (keyboard/mouse and gamepad) (Req 17)
- Cover blocks low projectiles, allows high projectiles (Req 7.6, 7.7, 7.8)
- Dodge iframes prevent damage (Req 5.5)
- Parry redirects projectiles and staggers enemies (Req 21.3, 21.5)

### Performance Targets
- 60 FPS on target hardware
- Max 50 active projectiles at once
- Max 15 enemies active simultaneously

## Implementation Notes

### Unity Version Considerations
- Use Unity Input System package for cross-platform input (Req 17)
- 2D Physics: Choose between legacy (Rigidbody2D) or 2D Physics Core based on Unity version
- Sprite ordering: Use SpriteRenderer.sortingOrder or Sorting Groups depending on complexity

### Recommended Packages
- Unity Input System (com.unity.inputsystem)
- 2D Sprite (com.unity.2d.sprite)
- 2D Animation (optional, for future polish)

### Performance Optimizations
- Object pooling for projectiles
- Spatial hashing for enemy proximity checks
- Update pathfinding on fixed interval, not every frame
- Use FixedUpdate for physics, Update for input

### Future Extension Points
- Trench modules system (turrets, barricades)
- Additional enemy types
- Meta-progression and relics
- Campaign map structure
- Assault phase (player attacks enemy trench)

## Glossary Reference

All terms defined in the requirements Glossary are used consistently throughout this design.
