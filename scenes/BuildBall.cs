using Godot;

/// Scene builder — run: dotnet build && timeout 60 godot --headless --script scenes/BuildBall.cs
public partial class BuildBall : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: ball");

        var root = new CharacterBody2D();
        root.Name = "Ball";

        // Ball sprite (white circle via ColorRect)
        var sprite = new ColorRect();
        sprite.Name = "BallSprite";
        sprite.Set("color", Colors.White);
        sprite.Size = new Vector2(20, 20);
        sprite.Position = new Vector2(-10, -10);
        sprite.AnchorLeft = 0.0f;
        sprite.AnchorTop = 0.0f;
        sprite.AnchorRight = 1.0f;
        sprite.AnchorBottom = 1.0f;
        sprite.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        sprite.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        root.AddChild(sprite);
        sprite.Owner = root;

        // Collision shape
        var collision = new CollisionShape2D();
        collision.Name = "CollisionShape2D";
        var shape = new CircleShape2D();
        shape.Radius = 10;
        collision.Shape = shape;
        root.AddChild(collision);
        collision.Owner = root;

        // Hit area (for paddle detection)
        var hitArea = new Area2D();
        hitArea.Name = "HitArea";
        hitArea.CollisionLayer = 4; // ball layer
        hitArea.CollisionMask = 2; // paddle layer
        var hitCol = new CollisionShape2D();
        var hitShape = new CircleShape2D();
        hitShape.Radius = 12;
        hitCol.Shape = hitShape;
        hitArea.AddChild(hitCol);
        hitCol.Owner = hitArea;
        hitArea.Position = new Vector2(0, 0);
        root.AddChild(hitArea);
        hitArea.Owner = root;

        PackAndSave(root, "res://scenes/ball.tscn");
    }
}
