using Godot;
using System;

public partial class Level : Node2D
{
	private MapData mapData;
	private MapRenderer mapRenderer;
	private Player player;
    private Stopwatch stopwatch;
    private Label stopwatchLabel;
    private Label resultLabel;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        // TODO organize node retrieval and initialization
        stopwatch = new Stopwatch();
		mapRenderer = GetNode<MapRenderer>("MapRenderer");
        stopwatchLabel = GetNode<Label>("CanvasLayer/MarginContainer/StopwatchLabel");
        stopwatchLabel.Text = "0.0";
        resultLabel = GetNode<Label>("CanvasLayer/MarginContainer/ResultLabel");
		mapData = new MapData(10, 10);
		// TODO add seed support
		MapGenerator mapGenerator = new MapGenerator();
		mapGenerator.GenerateMap(mapData);
		mapRenderer.SetMap(mapData);

		player = GetNode<Player>("MapRenderer/Player");
		player.GridPositionChanged += OnPlayerMoved;

		player.SetGridPosition(mapData.StartPosition);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
    if (Input.IsActionJustPressed("ui_text_clear_carets_and_selection"))
    {
        GetTree().ChangeSceneToFile("res://scenes/ui/MainMenu.tscn");
        return;
    }
    stopwatchLabel.Text = FormatTime(stopwatch.TotalSeconds);
    Vector2I newPosition = player.GridPosition;
    if (Input.IsActionJustPressed("ui_right"))
    {
        // Move right.
        newPosition += new Vector2I(1, 0);
    } else if (Input.IsActionJustPressed("ui_left"))
    {
        // Move left.
        newPosition += new Vector2I(-1, 0);
    } else if (Input.IsActionJustPressed("ui_down"))
    {
        // Move down.
        newPosition += new Vector2I(0, 1);
    } else if (Input.IsActionJustPressed("ui_up"))
    {
        // Move up.
        newPosition += new Vector2I(0, -1);
    }
	if (player.GridPosition != newPosition && mapData.IsPositionValid(newPosition))
	{
        Vector2I oldPosition = player.GridPosition;
        // Start the stopwatch if the player is moving from the start position.
        if (oldPosition == mapData.StartPosition)
            {
                stopwatch.Start();
            }
		player.SetGridPosition(newPosition);
	}
	}

    private string FormatTime(double seconds)
    {
        // TODO: organize formatting and locale for minutes and seconds if needed
        long totalCentiseconds = (long)Math.Round(seconds * 100);
        long minutes = totalCentiseconds / 6000;
        double remainingSeconds = (totalCentiseconds % 6000) / 100.0;

        return $"{minutes:00}:{remainingSeconds:00.00}";
    }

	private void OnPlayerMoved(Vector2I position)
{
    TileType type = mapData.GetTile(position.X, position.Y);

    switch (type)
    {
        case TileType.Goal:
            GD.Print("Goal alcançado!");
            double elapsedTime = stopwatch.Stop();
            GD.Print("Tempo decorrido: " + elapsedTime);
            resultLabel.Text = "Your result was " + FormatTime(elapsedTime);
            stopwatch.Reset();
            // parar timer e finalizar partida
			player.SetGridPosition(mapData.StartPosition);
            break;

        case TileType.Danger:
            GD.Print("Perigo!");
            // aplicar penalidade
            break;
    }
}
}
