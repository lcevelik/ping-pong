using Godot;

/// Scene builder — run: dotnet build && timeout 60 godot --headless --script scenes/BuildScoreUI.cs
public partial class BuildScoreUI : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: score_ui");

        var root = new CanvasLayer();
        root.Name = "ScoreUI";

        // Semi-transparent panel behind scores
        var panel = new ColorRect();
        panel.Name = "ScorePanel";
        panel.Set("color", new Color(0, 0, 0, 0.4f));
        panel.Position = new Vector2(440, 10);
        panel.Size = new Vector2(400, 60);
        root.AddChild(panel);
        panel.Owner = root;

        // VBox for scores
        var vbox = new VBoxContainer();
        vbox.Name = "HBox";
        vbox.Position = new Vector2(20, 10);
        vbox.Size = new Vector2(360, 40);

        root.AddChild(vbox);
        vbox.Owner = root;

        // Player 1 score
        var p1Label = new Label();
        p1Label.Name = "Player1Score";
        p1Label.Text = "0";
        p1Label.AddThemeColorOverride("font_color", Colors.White);
        p1Label.AddThemeFontSizeOverride("font_size", 36);
        p1Label.HorizontalAlignment = HorizontalAlignment.Center;
        vbox.AddChild(p1Label);
        p1Label.Owner = root;

        // Player 2 score
        var p2Label = new Label();
        p2Label.Name = "Player2Score";
        p2Label.Text = "0";
        p2Label.AddThemeColorOverride("font_color", Colors.White);
        p2Label.AddThemeFontSizeOverride("font_size", 36);
        p2Label.HorizontalAlignment = HorizontalAlignment.Center;
        vbox.AddChild(p2Label);
        p2Label.Owner = root;

        PackAndSave(root, "res://scenes/score_ui.tscn");
    }
}
