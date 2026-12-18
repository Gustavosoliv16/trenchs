# Implementation Plan: Trench Warfare Prototype

## Overview

This implementation plan breaks down the trench warfare prototype into sections with tasks updated based on current implementation status (Passos 1-2 complete).

Each section builds upon previous work to progressively deliver a complete, playable prototype. The plan starts with foundational systems already in place (input, physics, basic movement) and continues with player state management, shooting mechanics, enemy AI, and level flow.

**Current Status**: Steps 1-2 (Project Setup, Field Movement, Camera) are complete
**Next Priority**: Passo 3 (Trench Rail Integration)
**Estimated Timeline**: 3-4 weeks for remaining core implementation (steps 3-11), plus 1 week for parry mechanic if included.

## Completed Tasks (Passos 1-2)

✅ **Section 1: Project Setup and Input System**
- 1.1 ✅ Create Unity 2D project with URP settings
- 1.2 ✅ Install Unity Input System package
- 1.3 ✅ Configure Input Actions via code (PlayerInputReader)
- 1.4 ✅ Create InputReader component for cross-platform input
- 1.5 ✅ Set up physics layers (Player, Cover, etc.)
- 1.6 ✅ Configure collision matrix

✅ **Section 2: Player Field Movement and Camera**
- 2.1 ✅ Create PlayerController component with basic structure
- 2.2 ✅ Implement PlayerState enum (4 core states)
- 2.3 ✅ Create PlayerStats ScriptableObject with field movement values
- 2.4 ✅ Implement NoCampo state with 360-degree movement
- 2.5 ✅ Add movement acceleration and deceleration
- 2.6 ✅ Implement aim direction from mouse/gamepad input
- 2.7 ✅ Create FixedFieldCamera for defense phase
- 2.8 ✅ Set up main scene with camera at fixed position

## Tasks

### Section 3: Trench Rail System and Transitions

- [x] 3.1 Add PlayerState.NaTrincheira movement logic to PlayerController
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 1.5_

- [x] 3.2 Create state transition from NoCampo to Saindo
  - _Requirements: 2.1, 2.2, 2.3, 2.4_

- [x] 3.3 Implement Saindo state with 0.25s duration
  - _Requirements: 2.2, 2.3, 2.4_

- [x] 3.4 Create state transition from NoCampo to Entrando at parapet
  - _Requirements: 2.5, 2.6, 2.7_

- [x] 3.5 Implement Entrando state with 0.25s duration
  - _Requirements: 2.6, 2.7_

- [x] 3.6 Add state machine Update() logic to PlayerController
  - _Requirements: 1.1, 2.1, 2.5, 3.1_

- [x] 3.7 Integrate TrenchZone into PlayerController.Initialize()
  - _Requirements: 1.1, 1.5_

- [x] 3.8 Test rail movement and transitions in scene
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 1.5_

### Section 4: Shooting and Projectile System

- [x] 4.1 Create WeaponStats ScriptableObject
  - _Requirements: 4.4, 4.5, 4.6, 19.2_

- [x] 4.2 Create Projectile component with height property
  - _Requirements: 4.4, 4.5, 4.6, 7.1_

- [x] 4.3 Implement ProjectilePool for object pooling
  - _Requirements: 4.4_

- [x] 4.4 Create WeaponSystem component with Fire method
  - _Requirements: 4.3, 4.4_

- [x] 4.5 Integrate shooting input in PlayerController
  - _Requirements: 4.1, 4.2, 4.3_

- [x] 4.6 Implement projectile movement and lifetime
  - _Requirements: 4.4, 4.6_

- [x] 4.7 Create HealthComponent with damage and death events
  - _Requirements: 6.1, 6.2, 6.3, 6.4, 6.5_

- [x] 4.8 Implement projectile-enemy collision and damage
  - _Requirements: 4.7_

- [x] 4.9 Add projectile destruction on hit
  - _Requirements: 4.7_

### Section 5: Height System, Cover, and Sprite Ordering

- [x] 5.1 Create CoverObject component with height property
  - _Requirements: 7.1, 7.2_

- [x] 5.2 Implement height comparison logic in Projectile
  - _Requirements: 7.3, 7.4, 7.5_

- [x] 5.3 Add projectile blocking when cover height > projectile height
  - _Requirements: 7.4, 7.6, 7.8_

- [x] 5.4 Add projectile pass-through when cover height <= projectile height
  - _Requirements: 7.5, 7.7_

- [x] 5.5 Set up cover objects with footprint colliders
  - _Requirements: 3.4_

- [x] 5.6 Create SpriteOrderer component
  - _Requirements: 8.1, 8.2, 8.3_

- [x] 5.7 Implement Y-position based sorting order calculation
  - _Requirements: 8.1, 8.2, 8.3_

- [x] 5.8 Add SpriteOrderer to player, enemies, and cover prefabs
  - _Requirements: 8.1, 8.2, 8.3_

- [x] 5.9 Test cover blocking with different height combinations
  - _Requirements: 7.6, 7.7, 7.8_

### Section 6: Rifleman Enemy

- [x] 6.1 Create EnemyStats ScriptableObject for Rifleman
  - _Requirements: 9.1, 19.3_

- [x] 6.2 Create EnemyController component with state machine
  - _Requirements: 9.2, 9.3, 9.4, 9.5, 9.6, 9.7_

- [x] 6.3 Implement EnemyState enum
  - _Requirements: 9.2, 9.3, 9.4, 9.5_

- [x] 6.4 Implement Aproximar state with distance checking
  - _Requirements: 9.2_

- [x] 6.5 Implement Posicionar state to find nearest cover
  - _Requirements: 9.3_

- [x] 6.6 Create NavigationAgent component for pathfinding
  - _Requirements: 12.1, 12.2, 12.3_

- [x] 6.7 Integrate pathfinding (grid-based A*)
  - _Requirements: 12.1, 12.2_

- [x] 6.8 Implement Telegrafar state with visual indicator
  - _Requirements: 9.4, 20.6_

- [x] 6.9 Implement Atacar state to fire projectile
  - _Requirements: 9.5_

- [x] 6.10 Add attack cooldown between shots (1.5s)
  - _Requirements: 9.6_

- [x] 6.11 Integrate HealthComponent for enemy damage and death
  - _Requirements: 9.7_

- [x] 6.12 Implement Morrer state with enemy removal
  - _Requirements: 9.7_

- [x] 6.13 Create Rifleman prefab with all components
  - _Requirements: 9.1, 9.2, 9.3, 9.4, 9.5, 9.6, 9.7_

### Section 7: Player Dodge System

- [x] 7.1 Add dodge parameters to PlayerStats
  - _Requirements: 5.2, 5.5, 5.6, 19.1_

- [x] 7.2 Implement Esquivando state in PlayerController
  - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5, 5.6_

- [x] 7.3 Add dodge direction logic (movement or aim direction)
  - _Requirements: 5.2, 5.3_

- [x] 7.4 Constrain dodge to Y-axis when in trench
  - _Requirements: 5.4_

- [x] 7.5 Implement iframes during first 0.15 seconds
  - _Requirements: 5.5_

- [x] 7.6 Add invulnerability check in HealthComponent
  - _Requirements: 5.5, 6.2, 6.3_

- [x] 7.7 Implement dodge cooldown system (0.8s)
  - _Requirements: 5.6_

- [x] 7.8 Add visual feedback for dodge (trail or sprite change)
  - _Requirements: 5.1_

### Section 8: Raider Enemy

- [x] 8.1 Create EnemyStats for Raider
  - _Requirements: 10.1, 19.3_

- [x] 8.2 Extend EnemyController for Raider behavior
  - _Requirements: 10.2, 10.3, 10.4, 10.5, 10.6_

- [x] 8.3 Implement Raider Aproximar logic (direct pursuit)
  - _Requirements: 10.2_

- [x] 8.4 Add melee range detection
  - _Requirements: 10.3_

- [x] 8.5 Implement Raider telegraph with 0.5s duration
  - _Requirements: 10.3, 20.6_

- [x] 8.6 Implement melee attack with hurtbox
  - _Requirements: 10.4, 10.5_

- [x] 8.7 Add melee damage application to player
  - _Requirements: 10.5_

- [x] 8.8 Integrate death behavior
  - _Requirements: 10.6_

- [x] 8.9 Create Raider prefab (manual via Inspector - scripts ready)
  - _Requirements: 10.1, 10.2, 10.3, 10.4, 10.5, 10.6_

### Section 9: Phase System and Level Flow

- [x] 9.1 Create PhaseBlockDefinition ScriptableObject
  - _Requirements: 13.1, 13.2, 13.3, 15.1, 19.5_

- [x] 9.2 Create WaveDefinition ScriptableObject
  - _Requirements: 13.1, 13.2, 13.3, 19.4_

- [x] 9.3 Create GameManager singleton
  - _Requirements: 6.5, 16.1, 16.2, 16.3, 20.1_

- [x] 9.4 Create PhaseController component
  - _Requirements: 13.4, 14.3, 15.4_

- [x] 9.5 Implement PhaseBlock base class
  - _Requirements: 13.1, 14.1, 15.1_

- [x] 9.6 Create DefensePhaseBlock class
  - _Requirements: 13.1, 13.2, 13.3, 13.4, 13.5_

- [x] 9.7 Implement wave spawning system
  - _Requirements: 13.1, 13.2, 13.3_

- [x] 9.8 Add enemy count tracking for wave completion
  - _Requirements: 13.2, 13.3, 13.4_

- [x] 9.9 Implement 5-second delay between waves
  - _Requirements: 13.2, 13.3_

- [x] 9.10 Create TransitionPhaseBlock class
  - _Requirements: 14.1, 14.2, 14.3, 14.4_

- [x] 9.11 Add whistle sound effect playback
  - _Requirements: 14.1, 20.7_

- [x] 9.12 Implement camera transition from fixed to follow mode
  - _Requirements: 14.2, 18.4_

- [x] 9.13 Create ExitPhaseBlock class
  - _Requirements: 15.1, 15.2, 15.3, 15.4, 15.5_

- [x] 9.14 Generate 60-unit wide map layout
  - _Requirements: 15.1_

- [x] 9.15 Spawn 6 enemies in exit phase
  - _Requirements: 15.1_

- [x] 9.16 Set up camera follow mode with boundary limits
  - _Requirements: 15.3, 18.2, 18.3_

- [x] 9.17 Create UI for defeat screen
  - _Requirements: 16.1, 16.2_

- [x] 9.18 Create UI for victory screen
  - _Requirements: 15.5_

- [x] 9.19 Implement restart functionality
  - _Requirements: 16.3_

- [x] 9.20 Connect phase sequence: Defense → Transition → Exit
  - _Requirements: 13.4, 14.3, 15.4_

### Section 10: Mini-Boss Enemy

- [x] 10.1 Create EnemyStats ScriptableObject for Mini-boss
  - _Requirements: 11.1, 19.3_

- [x] 10.2 Extend EnemyController to support Mini-boss behavior
  - _Requirements: 11.2, 11.3, 11.4, 11.5, 11.6, 11.7_

- [x] 10.3 Implement charge attack with 0.8s telegraph
  - _Requirements: 11.2, 11.3_

- [x] 10.4 Add charge damage (2 points) on hit
  - _Requirements: 11.3_

- [x] 10.5 Implement spread attack telegraph
  - _Requirements: 11.4_

- [x] 10.6 Create fan pattern projectile spawning (5 projectiles)
  - _Requirements: 11.5_

- [x] 10.7 Implement health percentage tracking
  - _Requirements: 11.6_

- [x] 10.8 Add phase transition at 50% health
  - _Requirements: 11.6_

- [x] 10.9 Implement different attack patterns for each phase
  - _Requirements: 11.6_

- [x] 10.10 Connect Mini-boss death to victory condition
  - _Requirements: 11.7, 15.4_

- [x] 10.11 Create Mini-boss prefab and place in exit phase
  - _Requirements: 11.1, 15.2_

### Section 11: Game Feel and Polish

- [ ] 11.1 Implement hit stop effect (40-60ms time pause)
  - _Requirements: 20.1_

- [ ] 11.2 Add camera shake on player shoot
  - _Requirements: 20.2_

- [ ] 11.3 Add camera shake on player damage
  - _Requirements: 20.3_

- [ ] 11.4 Implement sprite flash on player damage
  - _Requirements: 20.4_

- [ ] 11.5 Implement sprite flash on enemy damage
  - _Requirements: 20.5_

- [ ] 11.6 Enhance telegraph visual indicators (clear lines/areas)
  - _Requirements: 20.6_

- [ ] 11.7 Create AudioManager for sound playback
  - _Requirements: 20.7_

- [ ] 11.8 Add placeholder sound: shooting
  - _Requirements: 20.7_

- [ ] 11.9 Add placeholder sound: hit/impact
  - _Requirements: 20.7_

- [ ] 11.10 Add placeholder sound: dodge
  - _Requirements: 20.7_

- [ ] 11.11 Add placeholder sound: whistle
  - _Requirements: 14.1, 20.7_

- [ ] 11.12 Tune acceleration times for feel
  - _Requirements: 1.3, 1.4, 3.3_

- [ ] 11.13 Adjust camera shake intensity values
  - _Requirements: 20.2, 20.3_

- [ ] 11.14 Test and tune all numeric values in ScriptableObjects
  - _Requirements: 19.1, 19.2, 19.3, 19.4, 19.5_

### Section 12: Parry Mechanic (Optional Advanced Feature)

- [ ]* 12.1 Add parry parameters to PlayerStats
  - _Requirements: 21.1, 21.2, 21.4, 21.5, 21.6, 19.1_

- [ ]* 12.2 Implement Parrying state in PlayerController
  - _Requirements: 21.1_

- [ ]* 12.3 Add parry input binding
  - _Requirements: 21.1_

- [ ]* 12.4 Implement 0.15 second parry window
  - _Requirements: 21.1_

- [ ]* 12.5 Create parry area check (90-degree arc, 1.2 unit radius)
  - _Requirements: 21.2_

- [ ]* 12.6 Implement projectile detection in parry area
  - _Requirements: 21.2, 21.3_

- [ ]* 12.7 Add projectile redirection logic
  - _Requirements: 21.3_

- [ ]* 12.8 Multiply redirected projectile speed and damage
  - _Requirements: 21.4_

- [ ]* 12.9 Implement enemy telegraph detection in parry area
  - _Requirements: 21.2, 21.5_

- [ ]* 12.10 Add Atordoado (stagger) state to EnemyController
  - _Requirements: 21.5_

- [ ]* 12.11 Apply 1-second stagger on successful parry
  - _Requirements: 21.5_

- [ ]* 12.12 Implement parry cooldown (0.5 seconds)
  - _Requirements: 21.6_

- [ ]* 12.13 Ensure no tutorial hints or explicit feedback (hidden mechanic)
  - _Requirements: 21.7_

## Task Dependency Graph

The following dependency graph shows the execution order of remaining tasks (3-12) organized into waves. Each wave contains tasks that can be executed in parallel, and each wave depends on the completion of all previous waves.

```json
{
  "waves": [
    {
      "id": 0,
      "tasks": ["3.1", "3.2", "3.3", "3.4", "3.5", "3.6", "3.7", "3.8"]
    },
    {
      "id": 1,
      "tasks": ["4.1", "4.2", "4.3", "4.4", "4.5", "4.6", "4.7", "4.8", "4.9"]
    },
    {
      "id": 2,
      "tasks": ["5.1", "5.2", "5.3", "5.4", "5.5", "5.6", "5.7", "5.8", "5.9"]
    },
    {
      "id": 3,
      "tasks": ["6.1", "6.2", "6.3", "6.4", "6.5", "6.6", "6.7", "6.8", "6.9", "6.10", "6.11", "6.12", "6.13"]
    },
    {
      "id": 4,
      "tasks": ["7.1", "7.2", "7.3", "7.4", "7.5", "7.6", "7.7", "7.8"]
    },
    {
      "id": 5,
      "tasks": ["8.1", "8.2", "8.3", "8.4", "8.5", "8.6", "8.7", "8.8", "8.9"]
    },
    {
      "id": 6,
      "tasks": ["9.1", "9.2", "9.3", "9.4", "9.5", "9.6", "9.7", "9.8", "9.9", "9.10", "9.11", "9.12", "9.13", "9.14", "9.15", "9.16", "9.17", "9.18", "9.19", "9.20"]
    },
    {
      "id": 7,
      "tasks": ["10.1", "10.2", "10.3", "10.4", "10.5", "10.6", "10.7", "10.8", "10.9", "10.10", "10.11"]
    },
    {
      "id": 8,
      "tasks": ["11.1", "11.2", "11.3", "11.4", "11.5", "11.6", "11.7", "11.8", "11.9", "11.10", "11.11", "11.12", "11.13", "11.14"]
    },
    {
      "id": 9,
      "tasks": ["12.1", "12.2", "12.3", "12.4", "12.5", "12.6", "12.7", "12.8", "12.9", "12.10", "12.11", "12.12", "12.13"]
    }
  ]
}
```

## Notes

### Implementation Strategy

**Incremental Delivery**: Each major section represents a stable milestone that should be committed to version control. This ensures there's always a working build to return to if issues arise.

**Checkpoints**:
- After Section 3: Player can move in trench and transition to/from field
- After Section 4: Player can shoot projectiles and damage
- After Section 5: Cover system functional with height-based blocking
- After Section 6: Rifleman enemy type functional
- After Section 7: Dodge mechanic fully functional
- After Section 8: Raider enemy type functional
- After Section 9: Complete playthrough possible from defense to exit
- After Section 10: Level can be completed by defeating Mini-boss
- After Section 11: Core loop feels responsive and impactful
- After Section 12: Parry mechanic functional and rewarding for skilled players

### Critical Paths

1. **Minimal Playable**: Sections 1-4 (player can shoot)
2. **First Enemy**: Section 6 (complete combat scenario)
3. **Core Loop**: Sections 1-8 (complete core gameplay)
4. **Full Game**: Sections 1-11 (complete prototype)
5. **Advanced Mechanics**: Section 12 (parry system)

### Physics and Pathfinding Decisions

**Physics**: Using legacy 2D Physics (Rigidbody2D, Collider2D) with no gravity, interpolation enabled for smooth movement.

**Pathfinding**: Recommend grid-based A* for this prototype's needs. Simpler to debug and sufficient for the design.

### Performance Considerations

- Object pooling for projectiles (implemented in 4.3)
- Limit active enemies to 15 maximum
- Limit active projectiles to 50 maximum
- Update pathfinding on 0.5s interval
- Use FixedUpdate for physics, Update for input sampling


