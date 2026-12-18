# Requirements Document

## Introduction

This document specifies the requirements for a 2D trench warfare gameplay prototype in Unity. The prototype's core objective is to answer one question: **Is the loop of shooting from the trench, leaving to the field, dodging, and using cover fun for five minutes?**

The prototype features a player with restricted movement in a trench and free movement outside, shooting, health, dodge with invincibility frames, cover, and simulated depth. Enemies move freely across the field with three minimum types. The level consists of two blocks: defense in waves and an exit to defeat a mini-boss.

Target playtime: 4-6 minutes per run.

## Glossary

- **Player**: The player-controlled character that defends the trench and attacks enemy positions.
- **Trench**: A horizontal defensive position where the Player moves along a rail (Y-axis only).
- **Field**: The open area between the trench and enemy positions where both Player and enemies can move freely in 2D.
- **Rail**: The constrained movement path within the Trench along the Y-axis.
- **Dodge**: A quick dash movement with invincibility frames (iframes).
- **Iframes**: Invincibility frames - a period during which the Player cannot take damage.
- **Cover**: Stationary objects in the Field that block projectiles based on height comparison.
- **Height**: A simulated depth value for entities and projectiles, used to determine cover blocking.
- **Footprint**: A small collision area at the base of entities used for movement and collision with cover.
- **Hurtbox**: The area of an entity that can receive damage from projectiles.
- **Telegraph**: A visual warning signal before an enemy attack executes.
- **Parry**: An advanced defensive technique that deflects projectiles or staggers enemies.
- **Stagger**: A temporary stun state applied to enemies after a successful parry.
- **Mini-boss**: The final enemy encounter that must be defeated to win the level.
- **Defense Phase**: The first block where waves of enemies attack from the right.
- **Exit Phase**: The second block where the Player traverses a wider map to reach the mini-boss.
- **Wave**: A group of enemies that spawn together during the Defense Phase.

## Requirements

### Requirement 1: Player Movement in Trench

**User Story:** As a player, I need to move along the trench rail so that I can position myself to defend against enemies.

#### Acceptance Criteria

1.1 WHEN the Player is in the NaTrincheira state, THE system SHALL restrict movement to the Y-axis within the trench rail boundaries

1.2 WHEN the Player provides vertical input in the NaTrincheira state, THE system SHALL move the Player at 5 units per second along the Y-axis

1.3 WHEN the Player changes direction in the NaTrincheira state, THE system SHALL apply acceleration over 0.08 seconds

1.4 WHEN the Player stops input in the NaTrincheira state, THE system SHALL apply deceleration over 0.08 seconds

1.5 WHEN the Player reaches the upper or lower boundary of the trench rail, THE system SHALL prevent further movement in that direction

### Requirement 2: Player Transition Between Trench and Field

**User Story:** As a player, I need to enter and exit the trench so that I can choose between defensive positioning and aggressive movement.

#### Acceptance Criteria

2.1 WHEN the Player pushes movement input toward the right edge of the trench while in NaTrincheira state, THE system SHALL transition to the Saindo state

2.2 WHEN the Player is in the Saindo state, THE system SHALL prevent shooting for 0.25 seconds

2.3 WHEN the Player is in the Saindo state, THE system SHALL allow the Player to receive damage

2.4 WHEN 0.25 seconds elapse in the Saindo state, THE system SHALL transition to the NoCampo state

2.5 WHEN the Player pushes movement input toward the left edge while in NoCampo state and at the trench boundary, THE system SHALL transition to the Entrando state

2.6 WHEN the Player is in the Entrando state, THE system SHALL prevent shooting for 0.25 seconds

2.7 WHEN 0.25 seconds elapse in the Entrando state, THE system SHALL transition to the NaTrincheira state

### Requirement 3: Player Movement in Field

**User Story:** As a player, I need to move freely in the field so that I can navigate around cover and enemies.

#### Acceptance Criteria

3.1 WHEN the Player is in the NoCampo state, THE system SHALL allow movement in 360 degrees based on input direction

3.2 WHEN the Player provides movement input in the NoCampo state, THE system SHALL move the Player at 4.5 units per second

3.3 WHEN the Player changes direction in the NoCampo state, THE system SHALL apply acceleration over a short duration

3.4 WHEN the Player's footprint collides with a Cover object's footprint, THE system SHALL prevent movement through the cover

3.5 WHEN the Player's footprint collides with an enemy's footprint, THE system SHALL prevent movement through the enemy

### Requirement 4: Player Shooting

**User Story:** As a player, I need to shoot enemies so that I can eliminate threats.

#### Acceptance Criteria

4.1 WHEN the Player is in NaTrincheira or NoCampo state and provides aiming input, THE system SHALL orient the aim direction toward the cursor position for mouse input

4.2 WHEN the Player is in NaTrincheira or NoCampo state and provides aiming input, THE system SHALL orient the aim direction toward the right analog stick direction for gamepad input

4.3 WHEN the Player presses the shoot button while in NaTrincheira or NoCampo state, THE system SHALL fire one projectile in the aim direction

4.4 WHEN the Player fires a projectile, THE system SHALL create a projectile traveling at 18 units per second

4.5 WHEN a Player projectile is created, THE system SHALL assign it a damage value of 1 and a height of 1.2 units

4.6 WHEN a Player projectile travels 20 units from its origin, THE system SHALL destroy the projectile

4.7 WHEN a Player projectile's hurtbox intersects with an enemy's hurtbox, THE system SHALL apply 1 damage to the enemy and destroy the projectile

### Requirement 5: Player Dodge

**User Story:** As a player, I need to dodge attacks so that I can avoid damage through invincibility frames.

#### Acceptance Criteria

5.1 WHEN the Player presses the dodge button and the dodge cooldown has elapsed, THE system SHALL transition to the Esquivando state

5.2 WHEN the Player enters the Esquivando state while moving, THE system SHALL dash 3 units in the current movement direction over 0.2 seconds

5.3 WHEN the Player enters the Esquivando state while stationary, THE system SHALL dash 3 units in the current aim direction over 0.2 seconds

5.4 WHEN the Player is in the Esquivando state and in the NaTrincheira context, THE system SHALL constrain the dash to the Y-axis along the trench rail

5.5 WHEN the Player is in the Esquivando state during the first 0.15 seconds, THE system SHALL grant invincibility frames preventing all damage

5.6 WHEN the Player exits the Esquivando state, THE system SHALL start a 0.8 second cooldown before the next dodge is allowed

### Requirement 6: Player Health and Damage

**User Story:** As a player, I need a health system so that I face consequences for taking damage and can experience failure states.

#### Acceptance Criteria

6.1 WHEN the game starts, THE system SHALL initialize the Player with 5 health points

6.2 WHEN an enemy attack's hurtbox intersects the Player's hurtbox and the Player is not in iframes, THE system SHALL reduce the Player's health by the attack's damage value

6.3 WHEN the Player takes damage, THE system SHALL transition to the Atingido state and grant 0.6 seconds of invincibility frames

6.4 WHEN the Player's health reaches zero, THE system SHALL transition to the Morto state

6.5 WHEN the Player is in the Morto state, THE system SHALL end the current attempt and display the defeat screen

### Requirement 7: Simulated Depth and Cover System

**User Story:** As a player, I need cover to block projectiles based on height so that I can use tactical positioning to avoid damage.

#### Acceptance Criteria

7.1 WHEN a projectile is created, THE system SHALL assign it a height value in units

7.2 WHEN a cover object is created, THE system SHALL assign it a height value in units

7.3 WHEN a projectile's path intersects a cover object in the XY plane, THE system SHALL check if the cover's height exceeds the projectile's height

7.4 IF a cover object's height exceeds an intersecting projectile's height, THEN THE system SHALL destroy the projectile and prevent it from traveling further

7.5 IF a cover object's height is less than or equal to an intersecting projectile's height, THEN THE system SHALL allow the projectile to pass through without obstruction

7.6 WHEN a projectile has a height of 0.6 units and intersects a cover with height 1.0 units, THE system SHALL block the projectile

7.7 WHEN a projectile has a height of 1.2 units and intersects a cover with height 1.0 units, THE system SHALL allow the projectile to pass

7.8 WHEN a projectile has a height of 1.2 units and intersects a cover with height 2.0 units, THE system SHALL block the projectile

### Requirement 8: Visual Ordering by Y-Position

**User Story:** As a player, I need sprites to be drawn in correct depth order so that I can understand spatial relationships between entities.

#### Acceptance Criteria

8.1 WHEN multiple entities exist in the scene, THE system SHALL render sprites ordered by their Y-axis position

8.2 WHEN entity A has a lower Y-position than entity B, THE system SHALL render entity A behind entity B

8.3 WHEN the Player moves vertically past an enemy or cover object, THE system SHALL update the rendering order to maintain correct visual layering

### Requirement 9: Rifleman Enemy Behavior

**User Story:** As a designer, I need a rifleman enemy type so that players face ranged threats that use cover.

#### Acceptance Criteria

9.1 WHEN a Rifleman enemy spawns, THE system SHALL initialize it with 2 health points and a movement speed of 2.5 units per second

9.2 WHEN a Rifleman is in the Aproximar state, THE system SHALL navigate toward the Player until reaching a distance between 6 and 9 units

9.3 WHEN a Rifleman reaches firing distance, THE system SHALL transition to the Posicionar state and navigate to the nearest cover object within range

9.4 WHEN a Rifleman is in cover and in the Telegrafar state, THE system SHALL display a visual telegraph (laser or line) for 0.4 seconds aimed at the Player's position

9.5 WHEN a Rifleman's telegraph duration completes, THE system SHALL transition to the Atacar state and fire one projectile toward the Player

9.6 WHEN a Rifleman fires a projectile, THE system SHALL wait 1.5 seconds before beginning the next attack cycle

9.7 WHEN a Rifleman's health reaches zero, THE system SHALL transition to the Morrer state and remove the enemy from the scene

### Requirement 10: Raider Enemy Behavior

**User Story:** As a designer, I need a raider enemy type so that players face melee threats that pressure close combat.

#### Acceptance Criteria

10.1 WHEN a Raider enemy spawns, THE system SHALL initialize it with 3 health points and a movement speed of 4 units per second

10.2 WHEN a Raider is in the Aproximar state, THE system SHALL navigate directly toward the Player's current position

10.3 WHEN a Raider reaches melee range of the Player, THE system SHALL transition to the Telegrafar state and display a visual telegraph for 0.5 seconds

10.4 WHEN a Raider's telegraph duration completes, THE system SHALL transition to the Atacar state and execute a melee attack dealing 1 damage

10.5 WHEN a Raider's melee attack hurtbox intersects the Player's hurtbox and the Player is not in iframes, THE system SHALL apply 1 damage to the Player

10.6 WHEN a Raider's health reaches zero, THE system SHALL transition to the Morrer state and remove the enemy from the scene

### Requirement 11: Mini-Boss Enemy Behavior

**User Story:** As a designer, I need a mini-boss enemy so that players have a climactic encounter to complete the level.

#### Acceptance Criteria

11.1 WHEN the Mini-boss spawns, THE system SHALL initialize it with 20 health points and a movement speed of 2 units per second

11.2 WHEN the Mini-boss is in the Telegrafar state for a charge attack, THE system SHALL display a visual telegraph for 0.8 seconds

11.3 WHEN the Mini-boss's charge telegraph completes, THE system SHALL execute a charge attack dealing 2 damage to the Player on hit

11.4 WHEN the Mini-boss is in the Telegrafar state for a spread attack, THE system SHALL display a visual telegraph indicating the fan pattern

11.5 WHEN the Mini-boss's spread telegraph completes, THE system SHALL fire 5 projectiles in a fan pattern toward the Player

11.6 WHEN the Mini-boss's health reaches 50% (10 health points), THE system SHALL change attack patterns

11.7 WHEN the Mini-boss's health reaches zero, THE system SHALL transition to the Morrer state and trigger the victory condition

### Requirement 12: Enemy Navigation and Pathfinding

**User Story:** As a designer, I need enemies to navigate around obstacles so that they behave intelligently in the field.

#### Acceptance Criteria

12.1 WHEN an enemy needs to move toward a target position, THE system SHALL calculate a path that avoids cover objects' footprints

12.2 WHEN an enemy's path is blocked by an obstacle, THE system SHALL recalculate a path around the obstacle

12.3 WHEN an enemy reaches its target position, THE system SHALL stop navigation and transition to the appropriate next state

### Requirement 13: Defense Phase Gameplay

**User Story:** As a player, I need a defense phase so that I can experience wave-based combat.

#### Acceptance Criteria

13.1 WHEN the Defense Phase begins, THE system SHALL spawn wave 1 consisting of 4 Rifleman enemies at the right edge of the defense area

13.2 WHEN all enemies in wave 1 are defeated, THE system SHALL wait 5 seconds and spawn wave 2 consisting of 3 Rifleman and 2 Raider enemies

13.3 WHEN all enemies in wave 2 are defeated, THE system SHALL wait 5 seconds and spawn wave 3 consisting of 4 Rifleman and 3 Raider enemies

13.4 WHEN all enemies in wave 3 are defeated, THE system SHALL complete the Defense Phase and trigger the transition phase

13.5 WHILE the Defense Phase is active, THE system SHALL maintain the camera in a fixed position framing the trench and near field

### Requirement 14: Transition Phase

**User Story:** As a player, I need a clear transition between defense and exit phases so that I understand the game flow.

#### Acceptance Criteria

14.1 WHEN the Defense Phase completes, THE system SHALL play a whistle sound effect

14.2 WHEN the transition begins, THE system SHALL smoothly move the camera from fixed position to player-following mode over 1.5 seconds

14.3 WHEN the camera transition completes, THE system SHALL complete the Transition Phase and begin the Exit Phase

14.4 WHILE the camera is transitioning, THE system SHALL prevent the Player from manually controlling the camera

### Requirement 15: Exit Phase and Victory

**User Story:** As a player, I need an exit phase so that I can complete the level by defeating the mini-boss.

#### Acceptance Criteria

15.1 WHEN the Exit Phase begins, THE system SHALL create a map 60 units wide with 6 enemies distributed across the field

15.2 WHEN the Exit Phase begins, THE system SHALL place the Mini-boss at the right side of the map at an enemy outpost

15.3 WHILE the Exit Phase is active, THE system SHALL configure the camera to follow the Player with boundary limits at the map edges

15.4 WHEN the Player defeats the Mini-boss, THE system SHALL complete the Exit Phase and trigger the victory screen

15.5 WHEN the victory screen is displayed, THE system SHALL provide a restart option

### Requirement 16: Defeat and Restart

**User Story:** As a player, I need to restart after defeat so that I can try again immediately.

#### Acceptance Criteria

16.1 WHEN the Player's health reaches zero, THE system SHALL display the defeat screen

16.2 WHEN the defeat screen is displayed, THE system SHALL provide a restart option

16.3 WHEN the Player selects restart from either the victory or defeat screen, THE system SHALL reset the level to the initial state and begin the Defense Phase

### Requirement 17: Input System

**User Story:** As a player, I need responsive controls for keyboard, mouse, and gamepad so that I can play with my preferred input method.

#### Acceptance Criteria

17.1 WHEN the Player presses WASD keys or moves the left analog stick, THE system SHALL translate the input to movement direction

17.2 WHEN the Player moves the mouse or right analog stick, THE system SHALL translate the input to aim direction

17.3 WHEN the Player presses the left mouse button or right trigger, THE system SHALL register a shoot command

17.4 WHEN the Player presses the Space key or south gamepad button (A/X), THE system SHALL register a dodge command

17.5 WHEN the Player presses the R key or Start button, THE system SHALL register a restart command

### Requirement 18: Camera System

**User Story:** As a player, I need appropriate camera framing so that I can see relevant gameplay elements in each phase.

#### Acceptance Criteria

18.1 WHEN the Defense Phase is active, THE system SHALL position the camera in a fixed frame showing approximately 24 x 13.5 units in 16:9 aspect ratio

18.2 WHEN the Exit Phase is active, THE system SHALL configure the camera to follow the Player's position

18.3 WHEN the camera is in follow mode and the Player approaches a map boundary, THE system SHALL stop camera movement at the boundary limit

18.4 WHEN transitioning between camera modes, THE system SHALL smoothly interpolate the camera position over approximately 1.5 seconds

### Requirement 19: Data-Driven Configuration

**User Story:** As a designer, I need gameplay values stored in data so that I can adjust tuning without recompiling code.

#### Acceptance Criteria

19.1 THE system SHALL store Player statistics (health, speed, dodge distance, iframe durations) in ScriptableObject assets

19.2 THE system SHALL store weapon statistics (fire rate, projectile speed, damage, range) in ScriptableObject assets

19.3 THE system SHALL store enemy statistics (health, speed, behavior parameters) in ScriptableObject assets for each enemy type

19.4 THE system SHALL store wave definitions (enemy types, counts, spawn positions) in ScriptableObject assets

19.5 THE system SHALL store phase block definitions (block type, content, completion conditions) in ScriptableObject assets

### Requirement 20: Game Feel Polish

**User Story:** As a player, I need responsive feedback so that actions feel impactful.

#### Acceptance Criteria

20.1 WHEN the Player or an enemy fires a successful shot that hits a target, THE system SHALL pause game time for 40-60 milliseconds (hit stop)

20.2 WHEN the Player shoots, THE system SHALL apply a slight camera shake effect

20.3 WHEN the Player takes damage, THE system SHALL apply a slight camera shake effect

20.4 WHEN the Player takes damage, THE system SHALL flash the Player sprite to indicate damage

20.5 WHEN an enemy takes damage, THE system SHALL flash the enemy sprite to indicate damage

20.6 WHEN an enemy enters the Telegrafar state, THE system SHALL display a clear visual indicator of the attack direction and timing

20.7 WHEN gameplay actions occur (shooting, hit, dodge, whistle), THE system SHALL play placeholder sound effects

### Requirement 21: Parry Mechanic

**User Story:** As a skilled player, I want an optional advanced technique so that I can be rewarded for precise timing.

#### Acceptance Criteria

21.1 WHEN the Player presses the parry button, THE system SHALL activate a 0.15 second parry window

21.2 WHEN the parry window is active, THE system SHALL check a 90-degree arc with 1.2 unit radius in front of the Player for incoming projectiles or telegraphed melee attacks

21.3 IF a projectile enters the parry area during the active window, THEN THE system SHALL redirect the projectile toward the Player's current aim direction

21.4 WHEN a parry redirects a projectile, THE system SHALL multiply the projectile's speed by 1.5 and damage by 2

21.5 IF a telegraphed melee attack is in the parry area during the active window, THEN THE system SHALL apply a 1 second stagger state to the attacking enemy

21.6 WHEN the parry window completes, THE system SHALL start a 0.5 second cooldown before the next parry is allowed

21.7 WHEN the Player attempts to parry, THE system SHALL NOT provide tutorial hints, visual indicators, or explicit reward notifications
