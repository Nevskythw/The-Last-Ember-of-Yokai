# The Last Ember of Yokai: Project Context

## Overview
2D metroidvania in Unity, Silksong-style movement. The player uses a scythe.
Art is pixel art at 16 PPU.

## Tech
- Unity 6000.6.11f1, URP 2D, Input System, Pixel Perfect Camera (640x360 ref)
- No Cinemachine: camera behaviours will be custom scripts (later)
- Rigidbody2D (Dynamic), velocity set directly

## Layers
Player (6), Ground (7), Enemy (8), Hazard (9)

## Architecture (Assets/Scripts)
- Player/: PlayerController (hub), PlayerInputReader, PlayerMotor,
  PlayerCollisionChecker, PlayerAbilities, PlayerAnimator
- Player/States/: PlayerState, PlayerStateMachine, Idle, Run, Jump, Fall,
  WallSlide, WallJump, Dash, Crouch, Hurt, Dead
- Data/: PlayerMovementConfig (ScriptableObject with all tuning numbers)
- Combat/, Camera/, Enemies/, UI/, World/: later

## Conventions
- One small script per job. States run in Update, Motor applies in FixedUpdate.
- Animator is driven only through PlayerAnimator, and missing clips must not break anything.
- Ability flags (double jump, dash, ...) live in PlayerAbilities.

## Controls (Input action names)
Move, Jump, Attack, Sprint (dash), Bind, Needolin, Skill, Harpoon, Look, etc.

## Combat design
3-hit scythe combo (2 normal swings + heavy finisher). Rooted on the ground
while attacking, can move in the air. Down slash on the air = pogo.

## Status
- [x] Clean slate, stubs created, input remapped
- [ ] PlayerInputReader
- [ ] Collision checker, motor, state machine
- [ ] Idle/Run, Jump/Fall, Wall slide/jump, Dash, Double jump, Glide
- [ ] Scythe combat
- [ ] Camera