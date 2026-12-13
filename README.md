# Pilot (Flappy Circle)

A fast-paced **2D Arcade** game built in **Unity (C#)**, engineered around
a decoupled **Manager–Element architecture** for clean state transitions,
modular obstacle behaviors, and scalable gameplay loops.

## Gameplay & Core Mechanics
* **Tap-to-Flap Physics:** Responsive vertical impulse movement with
  gravity scaling, particle trails, and boundary hazard detection.
* **Multi-Stage Dynamic Obstacles:** Escalating wave patterns featuring
  moving spiked mines and timed cannon turrets firing projectiles.
* **Health & Progression System:** Two-hit life system with hit-feedback
  particles, survival timer, score tracking, and `PlayerPrefs` high score.
* **Complete Game Loop:** Seamless state flow across Main Menu
  (`Highest Score`), `Tap to Play`, active gameplay, and `Try Again`.

## Software Architecture (Manager & Element Pattern)
To prevent tight coupling and monolithic scripts, the codebase separates
**high-level system orchestration** from **scene-level entity behavior**:

* **Managers (System Layer):** Centralized controllers responsible for
  game lifecycle states, wave progression, and UI synchronization.
  * `GameManager`: Orchestrates game states (`Menu`, `Ready`, `Playing`,
    `GameOver`), timer, scoring, and high-score persistence.
  * `UIManager`: Listens to state, health, and score updates to refresh
    HUD elements without direct dependencies from gameplay entities.
  * `SpawnManager`: Controls timed wave generation and transitions
    between spike formations and projectile turrets.
* **Elements (Entity Layer):** Self-contained, prefab-driven components
  attached to scene objects that handle localized physics and events.
  * `PlayerElement`: Handles tap input, vertical velocity, particle
    bursts, and collision detection.
  * `ObstacleElement` / `TurretElement`: Encapsulates movement patterns,
    projectile firing intervals, and player damage callbacks.

## Technical Highlights
* **Decoupled State & Event Flow:** Separated gameplay physics from UI
  updates so entities remain independent and reusable across waves.
* **Timed Difficulty Escalation:** Structured obstacle spawning around
  elapsed survival time to introduce new hazards mid-run.
* **Clean Prefab & Hierarchy Workflow:** Built modular obstacle and
  projectile prefabs alongside an organized scene hierarchy.

## Project Structure
```text
Assets/
├── Scenes/             # Main gameplay scene
└── Scripts/
    ├── Managers/       # GameManager, UIManager, SpawnManager
    └── Elements/       # Player, Spikes, Turrets, Projectiles
```
