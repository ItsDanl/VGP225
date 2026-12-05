# Warden's Arena – VGP225 AI Game Programming

A 3rd-person kinematic platformer with scripted enemy AI (Assignment 2) and a boss fight driven by a hierarchical state machine (Assignment 3).

Daniel Thai · Toronto Film School · Unity 6000.3.2f1

## How to play / open or use

1. Download [**Executable/WardensArena-Windows.zip**](https://github.com/ItsDanl/VGP225/raw/main/Executable/WardensArena-Windows.zip).
2. Unzip and run `WardensArena/WardensArena.exe`
3. Pick **Platformer Level** or **Boss Arena**

| Key | Action |
| --- | --- |
| W A S D | Move |
| Space | Jump |
| Mouse | Camera |
| R | Restart level |
| Esc | Back to menu |

## Enemies

| Enemy | Colour | Behaviour |
| --- | --- | --- |
| Basic | Blue → red → yellow | Idle (Wander) → Attack (Seek + Arrive) when you're close → Cooldown (Flee) after hitting you. Stomp it to kill it. |
| Patroller | Purple |  Wwaypoints with Seek + Arrive, reverses when it bumps another enemy, knocks you back. Can't be killed. |
| Hopper (bonus) | Orange | Leaps with prediction, wind up before leap (Pursue + projectile time of flight). Stomp while it recovers. |
| The Warden (boss) | Red | Hunts, lobs bombs, charges. Make it charge into a wall to stun it, then stomp it. |

## Course concepts in the code

| Concept | Script |
| --- | --- |
| Kinematic Seek, Flee, Arrive, Wander, Pursue | `KinematicSteering.cs` |
| Finite state machines (enum + switch) | `BasicEnemy.cs`, `HopperEnemy.cs` |
| Hierarchical state machine | `WardenBoss.cs` |
| Waypoint patrol | `PatrolEnemy.cs` |
| Projectile motion (launch velocity from flight time) | `BossProjectile.cs` |
| Gravity, collisions, knockback | `PlayerController.cs`, `EnemyMotor.cs` |

No NavMesh is used; all movement is scripted with `CharacterController`.

## Open project

Clone the repo, add the folder in Unity Hub with **6000.3.2f1**, and open `Assets/Scenes/MainMenu`.
