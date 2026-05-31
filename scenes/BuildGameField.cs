using Godot;

/// Scene builder — run: dotnet build && timeout 60 godot --headless --script scenes/BuildGameField.cs
public partial class BuildGameField : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: game_field");

        var root = new Node2D();
        root.Name = "GameField";

        // Background
        var bg = new ColorRect();
        bg.Name = "Background";
        bg.Set("color", new Color(0.05f, 0.08f, 0.05f));
        bg.AnchorLeft = 0.0f;
        bg.AnchorTop = 0.0f;
        bg.AnchorRight = 1.0f;
        bg.AnchorBottom = 1.0f;
        bg.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        bg.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        root.AddChild(bg);
        bg.Owner = root;

        // Border
        var border = new ColorRect();
        border.Name = "Border";
        border.Set("color", new Color(0.3f, 0.5f, 0.3f));
        border.Position = new Vector2(-5, -5);
        border.Size = new Vector2(1290, 730);
        border.AnchorLeft = 0.0f;
        border.AnchorTop = 0.0f;
        border.AnchorRight = 1.0f;
        border.AnchorBottom = 1.0f;
        border.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        border.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        root.AddChild(border);
        border.Owner = root;

        // Inner field (dark green)
        var field = new ColorRect();
        field.Name = "Field";
        field.Set("color", new Color(0.02f, 0.06f, 0.02f));
        field.Position = new Vector2(10, 10);
        field.Size = new Vector2(1260, 700);
        field.AnchorLeft = 0.0f;
        field.AnchorTop = 0.0f;
        field.AnchorRight = 1.0f;
        field.AnchorBottom = 1.0f;
        field.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        field.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        root.AddChild(field);
        field.Owner = root;

        // Center dashed line
        var centerLine = new ColorRect();
        centerLine.Name = "CenterLine";
        centerLine.Set("color", new Color(0.7f, 0.7f, 0.7f, 0.5f));
        centerLine.Position = new Vector2(639, 0);
        centerLine.Size = new Vector2(2, 720);
        centerLine.AnchorLeft = 0.0f;
        centerLine.AnchorTop = 0.0f;
        centerLine.AnchorRight = 1.0f;
        centerLine.AnchorBottom = 1.0f;
        centerLine.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        centerLine.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        root.AddChild(centerLine);
        centerLine.Owner = root;

        // Top wall (collision)
        var topWall = new StaticBody2D();
        topWall.Name = "TopWall";
        var topCol = new CollisionShape2D();
        var topShape = new RectangleShape2D();
        topShape.Size = new Vector2(1280, 10);
        topCol.Shape = topShape;
        topWall.AddChild(topCol);
        topCol.Owner = topWall;
        topWall.Position = new Vector2(640, 5);
        root.AddChild(topWall);
        topWall.Owner = root;

        // Bottom wall (collision)
        var bottomWall = new StaticBody2D();
        bottomWall.Name = "BottomWall";
        var bottomCol = new CollisionShape2D();
        var bottomShape = new RectangleShape2D();
        bottomShape.Size = new Vector2(1280, 10);
        bottomCol.Shape = bottomShape;
        bottomWall.AddChild(bottomCol);
        bottomCol.Owner = bottomWall;
        bottomWall.Position = new Vector2(640, 715);
        root.AddChild(bottomWall);
        bottomWall.Owner = root;

        PackAndSave(root, "res://scenes/game_field.tscn");
    }
}
