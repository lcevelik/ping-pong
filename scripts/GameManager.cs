using Godot;

/// res://scripts/GameManager.cs
public partial class GameManager : Node2D
{
    [Signal] public delegate void ScoredEventHandler(int player, int score1, int score2);

    [Export] public int WinScore = 10;
    [Export] public float BallSpawnDelay = 1.0f;
    [Export] public bool AutoPlay = false;

    private int _player1Score;
    private int _player2Score;
    private bool _gameActive;
    private PaddleController _paddle1;
    private PaddleController _paddle2;
    private BallController _ball;

    public override void _Ready()
    {
        try
        {
            GD.Print("[GameManager] _Ready start");
            _player1Score = 0;
            _player2Score = 0;
            _gameActive = false;

            _paddle1 = GetParent().GetNode<PaddleController>("Paddle1");
            GD.Print("[GameManager] Paddle1 ok: ", _paddle1);
            _paddle2 = GetParent().GetNode<PaddleController>("Paddle2");
            GD.Print("[GameManager] Paddle2 ok: ", _paddle2);
            _ball = GetParent().GetNode<BallController>("Ball");
            GD.Print("[GameManager] Ball ok: ", _ball);

            _paddle1.PlayerNumber = 1;
            _paddle2.PlayerNumber = 2;

            _ball.ScoredLeft += OnPlayer2Scored;
            _ball.ScoredRight += OnPlayer1Scored;

            CallDeferred(MethodName.StartGame);
            GD.Print("[GameManager] _Ready done");
        }
        catch (System.Exception e)
        {
            GD.PrintErr("[GameManager] _Ready EXCEPTION: ", e);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!AutoPlay || _paddle1 == null || _paddle2 == null || _ball == null)
            return;

        float ballY = _ball.Position.Y;

        // Paddle 1 auto-track
        float p1Y = _paddle1.Position.Y;
        if (ballY < p1Y - 5)
        {
            Input.ActionPress("paddle_up_left");
            Input.ActionRelease("paddle_down_left");
        }
        else if (ballY > p1Y + 5)
        {
            Input.ActionPress("paddle_down_left");
            Input.ActionRelease("paddle_up_left");
        }
        else
        {
            Input.ActionRelease("paddle_up_left");
            Input.ActionRelease("paddle_down_left");
        }

        // Paddle 2 auto-track
        float p2Y = _paddle2.Position.Y;
        if (ballY < p2Y - 5)
        {
            Input.ActionPress("paddle_up_right");
            Input.ActionRelease("paddle_down_right");
        }
        else if (ballY > p2Y + 5)
        {
            Input.ActionPress("paddle_down_right");
            Input.ActionRelease("paddle_up_right");
        }
        else
        {
            Input.ActionRelease("paddle_up_right");
            Input.ActionRelease("paddle_down_right");
        }
    }

    public override void _Process(double delta)
    {
    }

    public void StartGame()
    {
        try
        {
            GD.Print("[GameManager] StartGame called, ball=", _ball, " type=", _ball?.GetType().Name);
            _gameActive = true;
            _ball.ResetToCenterAndServe(new Vector2(640, 360));
            GD.Print("[GameManager] StartGame done");
        }
        catch (System.Exception e)
        {
            GD.PrintErr("[GameManager] StartGame EXCEPTION: ", e);
        }
    }

    private void OnPlayer1Scored(int _score)
    {
        if (!_gameActive)
            return;

        _player1Score++;
        _gameActive = false;
        EmitSignal(SignalName.Scored, 1, _player1Score, _player2Score);
        CallDeferred(MethodName.RestartRound);
    }

    private void OnPlayer2Scored(int _score)
    {
        if (!_gameActive)
            return;

        _player2Score++;
        _gameActive = false;
        EmitSignal(SignalName.Scored, 2, _player1Score, _player2Score);
        CallDeferred(MethodName.RestartRound);
    }

    private async void RestartRound()
    {
        await ToSignal(GetTree().CreateTimer(BallSpawnDelay), SceneTreeTimer.SignalName.Timeout);
        StartGame();
    }

    public int GetPlayer1Score() => _player1Score;
    public int GetPlayer2Score() => _player2Score;
    public bool IsGameActive() => _gameActive;
}
