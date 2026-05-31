# Ping Pong

## Dimension: 2D

## Input Actions

| Action | Keys |
|--------|------|
| paddle_up_left | W |
| paddle_down_left | S |
| paddle_up_right | Up Arrow |
| paddle_down_right | Down Arrow |

## Scenes

### Main
- **File:** res://scenes/main.tscn
- **Root type:** Node2D
- **Children:** GameField, Paddle1, Paddle2, Ball, ScoreUI, GameManager

### GameField
- **File:** res://scenes/game_field.tscn
- **Root type:** Node2D
- **Children:** Background, Border, Field, CenterLine, TopWall, BottomWall

### Paddle
- **File:** res://scenes/paddle.tscn
- **Root type:** CharacterBody2D
- **Children:** PaddleSprite (ColorRect), CollisionShape2D, HitArea (Area2D)

### Ball
- **File:** res://scenes/ball.tscn
- **Root type:** CharacterBody2D
- **Children:** BallSprite (ColorRect), CollisionShape2D (CircleShape2D), HitArea (Area2D)

### ScoreUI
- **File:** res://scenes/score_ui.tscn
- **Root type:** CanvasLayer
- **Children:** ScorePanel, HBox → Player1Score, Player2Score (Labels)

## Scripts

### GameManager
- **File:** res://scripts/GameManager.cs
- **Extends:** Node2D
- **Attaches to:** Main
- **Signals emitted:** Scored(player, score1, score2)
- **Runtime state:** _player1Score, _player2Score, _gameActive, _paddle1, _paddle2, _ball
- **Exports:** WinScore=10, BallSpawnDelay=1.0, AutoPlay=false
- **Manages:** ball reset, score updates, game flow, auto-play AI

### PaddleController
- **File:** res://scripts/PaddleController.cs
- **Extends:** CharacterBody2D
- **Attaches to:** Paddle1, Paddle2
- **Signals emitted:** HitBall(ball)
- **Exports:** Speed=500, PlayerNumber=1/2, PaddleHeight=120, PaddleWidth=15
- **Input:** paddle_up_left/paddle_down_left (player 1) or paddle_up_right/paddle_down_right (player 2)
- **Collision layer:** 2 (paddle)

### BallController
- **File:** res://scripts/BallController.cs
- **Extends:** CharacterBody2D
- **Attaches to:** Ball
- **Signals emitted:** ScoredLeft, ScoredRight
- **Exports:** Speed=400, BounceAngleVariation=0.6
- **Runtime state:** _velocity, _launched, _scoredThisRound, _hitArea
- **Behavior:** bounces off top/bottom walls via collision normals, bounces off paddles via Area2D body detection, score detection at X < -50 and X > 1330

### ScoreUIManager
- **File:** res://scripts/ScoreUIManager.cs
- **Extends:** CanvasLayer
- **Attaches to:** ScoreUI
- **Runtime state:** _player1Label, _player2Label, _gameManager
- **Updates:** score display on labels via Scored signal connection

## Signal Map

- BallController:ScoredLeft -> GameManager.OnPlayer2Scored
- BallController:ScoredRight -> GameManager.OnPlayer1Scored
- GameManager:Scored -> ScoreUIManager.OnScoreChanged

## Layer Names

| Layer | Name |
|-------|------|
| 2D Physics Layer 1 | default |
| 2D Physics Layer 2 | paddle |
| 2D Physics Layer 3 | ball |
| 2D Physics Layer 4 | walls |

## Build System

- Scene builders in `scenes/Build*.cs` extend `SceneBuilderBase` and generate `.tscn` files headlessly via `PackAndSave`.
- Scripts are attached via `SetScript` in `BuildMain.cs` after scene instantiation.
- `dotnet build` compiles all C# code to `.godot/mono/temp/bin/Debug/PingPong.dll`.
- Godot must be launched with `DOTNET_ROOT=/snap/dotnet-sdk/current` to resolve .NET host libraries.
