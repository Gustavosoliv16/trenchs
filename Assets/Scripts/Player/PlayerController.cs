using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInputReader), typeof(Collider2D))]
[RequireComponent(typeof(HealthComponent))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerStats stats;
    [SerializeField] TrenchZone trench;
    [SerializeField] WeaponSystem weaponSystem;
    [SerializeField] Transform aimPivot;

    Rigidbody2D rb;
    PlayerInputReader input;
    Collider2D col;
    HealthComponent health;
    Camera cam;

    Vector2 moveInput;
    float pushTimer;
    float transitionElapsed;
    Vector2 transitionStart;
    Vector2 transitionEnd;
    
    // Dodge
    bool canDodge = true;
    Vector2 dodgeDirection;
    float dodgeTimer;

    public PlayerState State { get; private set; } = PlayerState.NoCampo;
    public Vector2 AimDirection { get; private set; } = Vector2.right;
    public bool CanShoot => State == PlayerState.NaTrincheira || State == PlayerState.NoCampo;
    float Radius => col.bounds.extents.x;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputReader>();
        col = GetComponent<Collider2D>();
        health = GetComponent<HealthComponent>();
        cam = Camera.main;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        health.Initialize(stats.maxHealth);
        health.OnDamageTaken += HandleDamage;
        health.OnDeath += HandleDeath;

        if (trench != null && trench.Contains(rb.position))
        {
            Vector2 railPos = trench.RailPosition(rb.position.y, Radius);
            rb.position = railPos;
            transform.position = railPos;
            SetState(PlayerState.NaTrincheira);
        }
        else
        {
            SetState(PlayerState.NoCampo);
        }

        if (input != null)
        {
            input.OnShoot += OnShootInput;
            input.OnDodge += OnDodgeInput;
            input.OnParry += OnParryInput;
        }
    }

    void OnDestroy()
    {
        if (input != null)
        {
            input.OnShoot -= OnShootInput;
            input.OnDodge -= OnDodgeInput;
            input.OnParry -= OnParryInput;
        }
    }

    void Update()
    {
        moveInput = Vector2.ClampMagnitude(input.Move, 1f);
        AimDirection = input.GetAimDirection(transform.position, cam);

        if (State == PlayerState.NaTrincheira && AimDirection.x < 0f)
            AimDirection = new Vector2(0f, Mathf.Sign(AimDirection.y));

        if (aimPivot != null)
        {
            float angle = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;
            aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        UpdateTrenchIntent();
    }

    void FixedUpdate()
    {
        switch (State)
        {
            case PlayerState.NoCampo:
                Accelerate(moveInput * stats.fieldMoveSpeed, stats.fieldMoveSpeed);
                break;

            case PlayerState.NaTrincheira:
                Accelerate(new Vector2(0f, moveInput.y * stats.trenchMoveSpeed), stats.trenchMoveSpeed);
                break;

            case PlayerState.Saindo:
            case PlayerState.Entrando:
                StepTransition();
                break;
                
            case PlayerState.Esquivando:
                UpdateDodge();
                break;

            case PlayerState.Parrying:
                UpdateParry();
                break;
        }
    }

    void Accelerate(Vector2 targetVelocity, float maxSpeed)
    {
        float maxDelta = stats.accelTime > 0f
            ? maxSpeed / stats.accelTime * Time.fixedDeltaTime
            : float.MaxValue;

        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, maxDelta);
    }

    void OnShootInput()
    {
        if (!CanShoot || weaponSystem == null) return;
        weaponSystem.TryFire(AimDirection);
    }
    
    bool canParry = true;
    float parryTimer;

    void OnParryInput()
    {
        if (!canParry || (State != PlayerState.NaTrincheira && State != PlayerState.NoCampo))
            return;

        canParry = false;
        parryTimer = 0f;
        SetState(PlayerState.Parrying);
        StartCoroutine(ParryCooldownRoutine());
    }

    void UpdateParry()
    {
        parryTimer += Time.fixedDeltaTime;
        rb.linearVelocity = Vector2.zero;

        if (parryTimer < stats.parryWindow)
        {
            CheckParryArea();
        }
        else
        {
            PlayerState returnState = (trench != null && trench.Contains(transform.position))
                ? PlayerState.NaTrincheira
                : PlayerState.NoCampo;
            SetState(returnState);
        }
    }

    void CheckParryArea()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, stats.parryRadius);
        foreach (var hit in hits)
        {
            Vector2 toTarget = (Vector2)hit.transform.position - (Vector2)transform.position;
            if (toTarget.sqrMagnitude > 0.0001f && Vector2.Angle(AimDirection, toTarget) > stats.parryArcDegrees * 0.5f)
                continue;

            var proj = hit.GetComponent<Projectile>();
            if (proj != null && !proj.IsPlayerProjectile)
            {
                proj.Redirect(AimDirection, stats.parryProjectileSpeedMultiplier, stats.parryProjectileDamageMultiplier);
                return;
            }

            var enemy = hit.GetComponent<EnemyController>();
            if (enemy != null && enemy.IsInState(EnemyState.Telegrafar))
            {
                enemy.ApplyStagger(stats.parryStaggerDuration);
                return;
            }
        }
    }

    System.Collections.IEnumerator ParryCooldownRoutine()
    {
        yield return new WaitForSeconds(stats.parryCooldown);
        canParry = true;
    }

    void OnDodgeInput()
    {
        if (!canDodge) return;
        
        dodgeDirection = moveInput.magnitude > 0.1f ? moveInput.normalized : AimDirection;
        
        if (State == PlayerState.NaTrincheira)
        {
            dodgeDirection = new Vector2(0f, dodgeDirection.y);
        }
        
        SetState(PlayerState.Esquivando);
        canDodge = false;
        dodgeTimer = 0f;
        health.SetInvulnerable(true);
    }
    
    void UpdateDodge()
    {
        dodgeTimer += Time.fixedDeltaTime;
        
        if (dodgeTimer < stats.dodgeDuration)
        {
            Vector2 dashVelocity = dodgeDirection * (stats.dodgeDistance / stats.dodgeDuration);
            rb.linearVelocity = dashVelocity;
            
            if (dodgeTimer >= stats.dodgeIFrameDuration)
            {
                health.SetInvulnerable(false);
            }
        }
        else
        {
            health.SetInvulnerable(false);
            rb.linearVelocity = Vector2.zero;
            
            PlayerState returnState = (trench != null && transform.position.x < trench.RailX + 1f)
                ? PlayerState.NaTrincheira 
                : PlayerState.NoCampo;
            SetState(returnState);
            
            StartCoroutine(DodgeCooldownCoroutine());
        }
    }
    
    IEnumerator DodgeCooldownCoroutine()
    {
        yield return new WaitForSeconds(stats.dodgeCooldown);
        canDodge = true;
    }
    
    void HandleDamage(int damage)
    {
        // Flash or other feedback
    }
    
    void HandleDeath()
    {
        SetState(PlayerState.Morto);
        rb.linearVelocity = Vector2.zero;
        
        // Notify GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.HandlePlayerDeath();
        }
    }

    void SetState(PlayerState newState)
    {
        State = newState;
        pushTimer = 0f;

        rb.constraints = newState == PlayerState.NaTrincheira
            ? RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation
            : RigidbodyConstraints2D.FreezeRotation;
    }

    void UpdateTrenchIntent()
    {
        if (trench == null) return;

        if (State == PlayerState.NaTrincheira)
        {
            if (moveInput.x > stats.trenchPushThreshold)
            {
                pushTimer += Time.deltaTime;
                if (pushTimer >= stats.trenchPushTime) BeginExit();
            }
            else pushTimer = 0f;
        }
        else if (State == PlayerState.NoCampo)
        {
            bool pushingLeft = moveInput.x < -stats.trenchPushThreshold;
            if (pushingLeft && trench.IsAtParapetFront(rb.position, Radius))
            {
                pushTimer += Time.deltaTime;
                if (pushTimer >= stats.trenchPushTime) BeginEnter();
            }
            else pushTimer = 0f;
        }
    }

    void BeginExit()
    {
        Vector2 start = rb.position;
        Vector2 end = new Vector2(trench.ExitX(Radius), start.y);
        BeginTransition(PlayerState.Saindo, start, end);
    }

    void BeginEnter()
    {
        Vector2 start = rb.position;
        Vector2 end = trench.RailPosition(start.y, Radius);
        BeginTransition(PlayerState.Entrando, start, end);
    }

    void BeginTransition(PlayerState transitionState, Vector2 start, Vector2 end)
    {
        SetState(transitionState);
        transitionStart = start;
        transitionEnd = end;
        transitionElapsed = 0f;
        rb.linearVelocity = Vector2.zero;

        Physics2D.IgnoreCollision(col, trench.FrontWall, true);
    }

    void StepTransition()
    {
        transitionElapsed += Time.fixedDeltaTime;
        float k = stats.trenchTransitionTime > 0f
            ? Mathf.Clamp01(transitionElapsed / stats.trenchTransitionTime)
            : 1f;

        if (k < 1f)
        {
            rb.MovePosition(Vector2.Lerp(transitionStart, transitionEnd, k));
            return;
        }

        rb.position = transitionEnd;
        rb.linearVelocity = Vector2.zero;
        Physics2D.IgnoreCollision(col, trench.FrontWall, false);
        SetState(State == PlayerState.Saindo ? PlayerState.NoCampo : PlayerState.NaTrincheira);
    }
}