using Godot;
using System;

public partial class Player : Node2D
{
	[Signal]
    public delegate void GridPositionChangedEventHandler(Vector2I position);
	private const float CellSize = 32f;

	public Vector2I GridPosition { get; private set; }

    public void SetGridPosition(Vector2I position)
    {
        GridPosition = position;
        Position = new Vector2(
            position.X * CellSize,
            position.Y * CellSize
        );
        QueueRedraw();
		EmitSignal(SignalName.GridPositionChanged, GridPosition);
    }

	public override void _Draw()
    {
        DrawRect(
            new Rect2(6, 6, CellSize - 12, CellSize - 12),
            Colors.Yellow
        );
    }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
