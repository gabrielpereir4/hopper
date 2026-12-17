using Godot;
using System;

public partial class Level : Node2D
{
	private MapData mapData;
	private MapRenderer mapRenderer;
	private Player player;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		mapRenderer = GetNode<MapRenderer>("MapRenderer");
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
		player.SetGridPosition(newPosition);
	}
	}

	private void OnPlayerMoved(Vector2I position)
{
    TileType type = mapData.GetTile(position.X, position.Y);

    switch (type)
    {
        case TileType.Goal:
            GD.Print("Goal alcançado!");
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
