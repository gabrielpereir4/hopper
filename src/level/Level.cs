using Godot;
using System;

public partial class Level : Node2D
{
	[Export]
	public int Seed { get; set; }

	private MapData mapData;
	private MapRenderer mapRenderer;
	private Player player;
	private Stopwatch stopwatch;
	private Label stopwatchLabel;
	private Label resultLabel;
	private Label dangerLabel;
	// Looks like the Tween class is used for animating the danger message fade out.
	private Tween dangerMessageTween;

	public override void _Ready()
	{
		mapRenderer = GetNode<MapRenderer>("MapRenderer");
		player = GetNode<Player>("MapRenderer/Player");
		stopwatchLabel = GetNode<Label>("CanvasLayer/MarginContainer/VBoxContainer/StopwatchLabel");
		resultLabel = GetNode<Label>("CanvasLayer/MarginContainer/VBoxContainer/ResultLabel");
		dangerLabel = GetNode<Label>("CanvasLayer/MarginContainer/VBoxContainer/DangerLabel");
		dangerLabel.Modulate = new Color(1, 1, 1, 0);

		stopwatch = new Stopwatch();
		stopwatchLabel.Text = FormatTime(stopwatch.TotalSeconds);

		mapData = new MapData(10, 10);
		new MapGenerator(Seed).GenerateMap(mapData);
		mapRenderer.SetMap(mapData);

		player.GridPositionChanged += OnPlayerMoved;
		player.SetGridPosition(mapData.StartPosition);
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("ui_text_clear_carets_and_selection"))
		{
			GetTree().ChangeSceneToFile("res://scenes/ui/MainMenu.tscn");
			return;
		}

		stopwatchLabel.Text = FormatTime(stopwatch.TotalSeconds);
		MovePlayer();
	}

	private void MovePlayer()
	{
		Vector2I newPosition = player.GridPosition;
		if (Input.IsActionJustPressed("ui_right"))
			newPosition += Vector2I.Right;
		else if (Input.IsActionJustPressed("ui_left"))
			newPosition += Vector2I.Left;
		else if (Input.IsActionJustPressed("ui_down"))
			newPosition += Vector2I.Down;
		else if (Input.IsActionJustPressed("ui_up"))
			newPosition += Vector2I.Up;

		if (player.GridPosition == newPosition || !mapData.IsPositionValid(newPosition))
			return;

		if (player.GridPosition == mapData.StartPosition)
			stopwatch.Start();

		player.SetGridPosition(newPosition);
	}

	private static string FormatTime(double seconds)
	{
		long totalCentiseconds = (long)Math.Round(seconds * 100);
		long minutes = totalCentiseconds / 6000;
		long remainingSeconds = totalCentiseconds % 6000 / 100;
		long centiseconds = totalCentiseconds % 100;

		return FormattableString.Invariant($"{minutes:00}:{remainingSeconds:00}.{centiseconds:00}");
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
				player.SetGridPosition(mapData.StartPosition);
				break;

			case TileType.Danger:
				GD.Print("Perigo!");
				ShowDangerMessage();
				player.SetGridPosition(mapData.StartPosition);
				break;
		}
	}

	private void ShowDangerMessage()
	{
		dangerMessageTween?.Kill();
		dangerLabel.Text = "You've hit a dangerous tile...";
		dangerLabel.Modulate = Colors.White;

		dangerMessageTween = CreateTween();
		dangerMessageTween.TweenInterval(1.5);
		dangerMessageTween.TweenProperty(dangerLabel, "modulate:a", 0.0f, 0.5);
	}
}
