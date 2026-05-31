using Godot;

/// res://scripts/ScoreUIManager.cs
public partial class ScoreUIManager : CanvasLayer
{
    private Label _player1Label;
    private Label _player2Label;
    private GameManager _gameManager;

    public override void _Ready()
    {
        try
        {
            GD.Print("[ScoreUIManager] _Ready start");
            _player1Label = GetNode<Label>("HBox/Player1Score");
            GD.Print("[ScoreUIManager] P1Label ok");
            _player2Label = GetNode<Label>("HBox/Player2Score");
            GD.Print("[ScoreUIManager] P2Label ok");
            _gameManager = GetNode<GameManager>("../GameManager");
            GD.Print("[ScoreUIManager] GameManager ok: ", _gameManager);
            _gameManager.Connect("Scored", Callable.From<int, int, int>(OnScoreChanged));
            GD.Print("[ScoreUIManager] _Ready done");
        }
        catch (System.Exception e)
        {
            GD.PrintErr("[ScoreUIManager] _Ready EXCEPTION: ", e);
        }
    }

    public void OnScoreChanged(int _player, int score1, int score2)
    {
        _player1Label.Text = score1.ToString();
        _player2Label.Text = score2.ToString();
    }

    public void UpdateScores(int score1, int score2)
    {
        _player1Label.Text = score1.ToString();
        _player2Label.Text = score2.ToString();
    }
}
