using Godot;

/// Scene builder — run: dotnet build && timeout 60 godot --headless --script scenes/BuildMain.cs
public partial class BuildMain : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: main");

        var temp = new Node();
        var root = new Node2D();
        root.Name = "Main";
        temp.AddChild(root);

        // GameField
        var fieldScene = GD.Load<PackedScene>("res://scenes/game_field.tscn");
        var field = fieldScene.Instantiate<Node2D>();
        field.Name = "GameField";
        root.AddChild(field);
        field.Owner = root;

        // Paddle 1 (left)
        var paddle1Scene = GD.Load<PackedScene>("res://scenes/paddle.tscn");
        var paddle1 = paddle1Scene.Instantiate<CharacterBody2D>();
        paddle1.Name = "Paddle1";
        paddle1.Position = new Vector2(80, 360);
        root.AddChild(paddle1);
        paddle1.Owner = root;

        // Paddle 2 (right)
        var paddle2Scene = GD.Load<PackedScene>("res://scenes/paddle.tscn");
        var paddle2 = paddle2Scene.Instantiate<CharacterBody2D>();
        paddle2.Name = "Paddle2";
        paddle2.Position = new Vector2(1200, 360);
        root.AddChild(paddle2);
        paddle2.Owner = root;

        // Ball
        var ballScene = GD.Load<PackedScene>("res://scenes/ball.tscn");
        var ball = ballScene.Instantiate<CharacterBody2D>();
        ball.Name = "Ball";
        ball.Position = new Vector2(640, 360);
        root.AddChild(ball);
        ball.Owner = root;

        // ScoreUI
        var scoreUIScene = GD.Load<PackedScene>("res://scenes/score_ui.tscn");
        var scoreUI = scoreUIScene.Instantiate<CanvasLayer>();
        scoreUI.Name = "ScoreUI";
        root.AddChild(scoreUI);
        scoreUI.Owner = root;

        // GameManager
        var gameManager = new GameManager();
        gameManager.Name = "GameManager";
        gameManager.Set("autoplay", true);
        root.AddChild(gameManager);
        gameManager.Owner = root;

        // Set scripts LAST (SetScript disposes C# wrapper)
        paddle1.SetScript(GD.Load("res://scripts/PaddleController.cs"));
        paddle2.SetScript(GD.Load("res://scripts/PaddleController.cs"));
        ball.SetScript(GD.Load("res://scripts/BallController.cs"));
        gameManager.SetScript(GD.Load("res://scripts/GameManager.cs"));
        scoreUI.SetScript(GD.Load("res://scripts/ScoreUIManager.cs"));

        // Re-obtain root (old wrapper is disposed)
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/main.tscn");
    }
}
