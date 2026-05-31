using Godot;

/// Presentation script — captures gameplay video.
/// Run: godot --path . --write-movie "screenshots/result/{N}/frame.png" --fixed-fps 30 --quit-after 450 --script test/Presentation.cs
public partial class Presentation : SceneTree
{
    private const int TotalFrames = 450;
    private const int SkipFrames = 5; // Skip initial frames for movie writer frame 0
    private int _frameCount;
    private int _skipCount;
    private Node2D _root;
    private CharacterBody2D _paddle1;
    private CharacterBody2D _paddle2;
    private CharacterBody2D _ball;
    private GameManager _gameManager;

    public override void _Initialize()
    {
        // Load the main scene
        var scene = GD.Load<PackedScene>("res://scenes/main.tscn");
        _root = scene.Instantiate<Node2D>();
        Root.AddChild(_root);

        // Manually call _Ready since we bypassed normal scene tree init
        _root.Call("_ready");

        // Find nodes
        _paddle1 = (CharacterBody2D)_root.GetNode("Paddle1");
        _paddle2 = (CharacterBody2D)_root.GetNode("Paddle2");
        _ball = (CharacterBody2D)_root.GetNode("Ball");
        _gameManager = (GameManager)_root.GetNode("GameManager");

        // Start the game
        _gameManager.Call("StartGame");
        _frameCount = 0;
        _skipCount = 0;
    }

    public override bool _Process(double delta)
    {
        _frameCount++;

        // Skip first few frames (movie writer captures frame 0 before _Process)
        if (_skipCount < SkipFrames)
        {
            _skipCount++;
            if (_frameCount >= TotalFrames)
                Quit(0);
            return true;
        }

        // Auto-play: paddles follow the ball vertically
        if (_paddle1 != null && _ball != null)
        {
            float ballY = _ball.Position.Y;
            float paddleY = _paddle1.Position.Y;

            if (ballY < paddleY - 5)
                Input.ActionPress("paddle_up_left");
            else if (ballY > paddleY + 5)
                Input.ActionPress("paddle_down_left");
            else
            {
                Input.ActionRelease("paddle_up_left");
                Input.ActionRelease("paddle_down_left");
            }
        }

        if (_paddle2 != null && _ball != null)
        {
            float ballY = _ball.Position.Y;
            float paddleY = _paddle2.Position.Y;

            if (ballY < paddleY - 5)
                Input.ActionPress("paddle_up_right");
            else if (ballY > paddleY + 5)
                Input.ActionPress("paddle_down_right");
            else
            {
                Input.ActionRelease("paddle_up_right");
                Input.ActionRelease("paddle_down_right");
            }
        }

        // Quit after enough frames
        if (_frameCount >= TotalFrames + SkipFrames)
            Quit(0);

        return true;
    }
}
