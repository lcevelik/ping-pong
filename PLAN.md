# Game Plan: Ping Pong

## Risk Tasks

None identified. This is a simple 2D game with no procedural generation, complex animations, custom shaders, or dynamic navigation.

## Main Build

- **Assets needed:** None — use procedural primitives (white rectangles for paddles, white square for ball, dark green background for field, center line, border).
- **Verify:**
  - Two paddles visible on left and right sides of screen
  - Ball bounces off top/bottom walls and paddles
  - Score increments when ball passes a paddle
  - Player 1 controls paddle with W/S keys
  - Player 2 controls paddle with Up/Down arrow keys
  - Scores displayed at top of screen
  - Game resets ball to center after each point
  - Auto-play mode available (GameManager.AutoPlay)
  - Win condition at configurable score (default 10)
  - No visual glitches, clipping, or placeholder assets

## Runbook

```bash
dotnet build
DOTNET_ROOT=/snap/dotnet-sdk/current godot --path . --headless --run scenes/main.tscn
```

Requires Godot 4.6.2 Mono build and .NET 8.0 SDK (snap).
