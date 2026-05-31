using Godot;

/// Scene builder — run: dotnet build && timeout 60 godot --headless --script scenes/BuildPaddle.cs
public partial class BuildPaddle : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: paddle");

        var root = new CharacterBody2D();
        root.Name = "Paddle";

        // Paddle sprite (white rectangle)
        var sprite = new ColorRect();
        sprite.Name = "PaddleSprite";
        sprite.Set("color", Colors.White);
        sprite.Size = new Vector2(15, 120);
        sprite.Position = new Vector2(-7.5f, -60);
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
        var shape = new RectangleShape2D();
        shape.Size = new Vector2(13, 118);
        collision.Shape = shape;
        root.AddChild(collision);
        collision.Owner = root;

        // Hit area (for ball detection)
        var hitArea = new Area2D();
        hitArea.Name = "HitArea";
        hitArea.CollisionLayer = 2; // paddle layer
        hitArea.CollisionMask = 4; // ball layer
        var hitCol = new CollisionShape2D();
        var hitShape = new RectangleShape2D();
        hitShape.Size = new Vector2(20, 125);
        hitCol.Shape = hitShape;
        hitArea.AddChild(hitCol);
        hitCol.Owner = hitArea;
        hitArea.Position = new Vector2(0, 0);
        root.AddChild(hitArea);
        hitArea.Owner = root;

        PackAndSave(root, "res://scenes/paddle.tscn");
    }
}
