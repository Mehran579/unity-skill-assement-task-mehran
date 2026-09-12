# Unity Skill Assessment Task
## Drone vs Enemy Combat Simulation — Prototype

A Unity prototype built for the iPage UM Services Unity Skill Assessment Task. The player pilots a drone, fires missiles, and fights NavMesh-driven enemy soldiers who patrol, detect, and shoot back.

## Controls

| Input | Action |
|---|---|
| **W / A / S / D** | Move the drone (camera-relative horizontal movement) |
| **Q / E** | Ascend / descend |
| **Mouse** | Look around / orbit camera (FreeLook camera follows the drone) |
| **Spacebar** (Attack input) | Fire missile |
| **Restart** | Reloads the current scene |


## Features Implemented

**Player Drone**
- Physics-based flight using `Rigidbody.AddForce`, camera-relative horizontal movement (WASD) and vertical thrust (Q/E)
- Procedural tilt/roll based on movement direction for a more dynamic flight feel
- Missile firing with cooldown (coroutine-based fire rate limiting) and recoil force applied back on the drone
- Camera follows the drone (FreeLook)

**Missile System**
- Missile prefab (Rigidbody-based) with attached particle trail and audio (sourced from an asset pack; all collision/damage/explosion logic is custom-written)
- On collision: spawns an explosion particle effect, applies radial explosion force (`Physics.OverlapSphere` + `AddExplosionForce`) to nearby physics objects, excluding the missile itself and the player
- Destroys/damages enemies and static targets on hit; ignores the player
- Auto-destroys after 7 seconds if it doesn't hit anything, to avoid leaked objects

**Enemy AI**
- NavMesh-based patrol between assigned waypoints
- Simple finite state machine (Patrol → Shoot → Death) driven by an enum + switch statement
- Detects the player via a distance check + raycast line-of-sight within a configurable detection radius
- Rotates to face and fires bullets at the player when in range; returns to patrol when the player leaves range
- On missile hit: transitions to a Death state (agent stopped, collider disabled, death animation triggered) and is removed from the scene once the animation finishes
- Enemy bullets are physically simulated (Rigidbody + impulse force) for visual weight, but are harmless to the player by design — bullet collider is disabled after contact with the player rather than dealing damage

**Target Objects**
- Static dummy objects tagged `"Target"`, destroyable by missile impact
- Contains Rigidbody Components hence are affected by real world physics and gets blown by the explosion force (Rigidbody.AddExplosionForce) caused by the missile

## Screenshots

<img width="1920" height="1080" alt="Screenshot (533)" src="https://github.com/user-attachments/assets/f1207de0-6f00-49c0-8dbf-b3dda26a7198" />
<img width="1920" height="1080" alt="Screenshot (536)" src="https://github.com/user-attachments/assets/7e9d224f-33a7-44ee-8136-9289776d192d" />
<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/480995ac-5546-48c3-8e83-9a04d9e14e06" />

## Known Bugs / Limitations

- Enemy bullets do not currently damage the player — they are visually simulated (rigidbody physics, impulse force) for feedback, but combat damage to the player is not implemented in this prototype.
- Enemy death does not use ragdoll physics — deaths are handled via a triggered death animation rather than physics-based ragdoll, due to scope/time constraints.
- No explicit health/HP values are tracked for enemies — a single missile hit is a guaranteed kill.
- Target objects are removed via `Destroy()` rather than a visual destruction effect (no breakage/debris) — though nearby targets do get knocked back convincingly by the missile's explosion force just before disappearing.
- Only the target directly hit by the missile (the one that triggers the collision) is destroyed — other targets caught in the explosion's blast radius are knocked back by the explosion force but are not destroyed unless directly hit.
- Target and sphere/cylinder/capsule primitives use a single wraparound texture for their curved surfaces, which distorts slightly compared to the cube (flat-face UV maps cleanly; curved UVs do not).
- No win/lose condition or UI/HUD has been implemented — this is a combat-logic functional prototype, not a full game loop.

## Credits

Missile visual/audio (mesh, particle trail, sound effect) sourced from a third-party asset pack. All gameplay logic — movement, collision handling, damage, AI state machine, explosion physics — is custom-written for this assessment.
