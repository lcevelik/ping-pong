using Godot;

/// res://scripts/BallController.cs
public partial class BallController : CharacterBody2D
{
    [Signal] public delegate void ScoredLeftEventHandler(int score);
    [Signal] public delegate void ScoredRightEventHandler(int score);

    [Export] public float Speed = 400.0f;
    [Export] public float BounceAngleVariation = 0.6f;

    private Vector2 _velocity;
    private bool _launched;
    private bool _scoredThisRound;
    private Area2D _hitArea;

    public override void _Ready()
    {
        try
        {
            GD.Print("[BallController] _Ready start");
            _hitArea = GetNode<Area2D>("HitArea");
            _hitArea.BodyEntered += OnBodyEntered;
            _launched = false;
            _scoredThisRound = false;
            _velocity = Vector2.Zero;
            Velocity = Vector2.Zero;
            GD.Print("[BallController] _Ready done");
        }
        catch (System.Exception e)
        {
            GD.PrintErr("[BallController] _Ready EXCEPTION: ", e);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!_launched)
            return;

        Vector2 previousVelocity = _velocity;
        Velocity = _velocity;
        MoveAndSlide();
        _velocity = Velocity;

        // Bounce from horizontal walls based on collision normals.
        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            var collision = GetSlideCollision(i);
            Vector2 normal = collision.GetNormal();

            // Top wall normal is (0, 1), bottom wall normal is (0, -1).
            if (Mathf.Abs(normal.Y) > 0.9f)
            {
                _velocity = new Vector2(previousVelocity.X, -previousVelocity.Y);
                Velocity = _velocity;
                break;
            }
        }

        // Score detection
        if (!_scoredThisRound && Position.X < -50)
        {
            _scoredThisRound = true;
            EmitSignal(SignalName.ScoredLeft, 0);
        }
        else if (!_scoredThisRound && Position.X > 1330)
        {
            _scoredThisRound = true;
            EmitSignal(SignalName.ScoredRight, 0);
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!_launched)
            return;

        // Bounce off paddles
        var paddle = body as PaddleController;
        if (paddle != null)
        {
            // Calculate bounce angle based on where ball hits the paddle
            float relativeY = (Position.Y - paddle.Position.Y) / (paddle.PaddleHeight / 2);
            float angle = relativeY * ((float)Mathf.Pi / 3f);

            float dirX = (paddle.PlayerNumber == 1) ? 1f : -1f;
            _velocity = new Vector2(Mathf.Cos(angle) * dirX * Speed, Mathf.Sin(angle) * Speed);
            Velocity = _velocity;

            // Push ball out of paddle to prevent sticking
            if (paddle.PlayerNumber == 1)
                Position = new Vector2(paddle.Position.X + paddle.PaddleWidth / 2 + 8, Position.Y);
            else
                Position = new Vector2(paddle.Position.X - paddle.PaddleWidth / 2 - 8, Position.Y);
        }
    }

    public void ResetToCenterAndServe(Vector2 startPosition)
    {
        Position = startPosition;
        _scoredThisRound = false;
        _launched = true;

        float angle = ((float)Mathf.Pi / 4f) + ((float)GD.RandRange(-BounceAngleVariation / 2.0, BounceAngleVariation / 2.0));
        float dirX = (float)GD.RandRange(0.0, 1.0) > 0.5f ? 1f : -1f;
        _velocity = new Vector2(Mathf.Cos(angle) * dirX * Speed, Mathf.Sin(angle) * Speed);
        Velocity = _velocity;
    }

    public void Reset()
    {
        _scoredThisRound = false;
        _launched = false;
        _velocity = Vector2.Zero;
        Velocity = Vector2.Zero;
    }
}
