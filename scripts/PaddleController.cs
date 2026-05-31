using Godot;

/// res://scripts/PaddleController.cs
public partial class PaddleController : CharacterBody2D
{
    [Signal] public delegate void HitBallEventHandler(Node2D ball);

    [Export] public float Speed = 500.0f;
    [Export] public int PlayerNumber = 1;
    [Export] public float PaddleHeight = 120.0f;
    [Export] public float PaddleWidth = 15.0f;

    private Vector2 _direction;
    private Rect2 _playArea;

    public override void _Ready()
    {
        _playArea = new Rect2(0, 0, 1280, 720);

        // Ball hit detection listens for body collisions on paddle layer.
        CollisionLayer = 2;
    }

    public override void _PhysicsProcess(double delta)
    {
        _direction = Vector2.Zero;

        if (PlayerNumber == 1)
        {
            if (Input.IsActionPressed("paddle_up_left"))
                _direction.Y = -1;
            if (Input.IsActionPressed("paddle_down_left"))
                _direction.Y = 1;
        }
        else
        {
            if (Input.IsActionPressed("paddle_up_right"))
                _direction.Y = -1;
            if (Input.IsActionPressed("paddle_down_right"))
                _direction.Y = 1;
        }

        if (_direction != Vector2.Zero)
            _direction = _direction.Normalized();

        Velocity = _direction * Speed;
        MoveAndSlide();

        // Clamp to play area
        Position = new Vector2(
            Mathf.Clamp(Position.X, _playArea.Position.X + PaddleWidth / 2, _playArea.End.X - PaddleWidth / 2),
            Mathf.Clamp(Position.Y, _playArea.Position.Y + PaddleHeight / 2, _playArea.End.Y - PaddleHeight / 2)
        );
    }

    public void SetPlayArea(Rect2 area)
    {
        _playArea = area;
    }
}
