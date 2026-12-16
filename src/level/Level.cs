using Godot;
using System;

public partial class Level : Node2D
{
	private MapData mapData;
	private MapRenderer mapRenderer;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		mapRenderer = GetNode<MapRenderer>("MapRenderer");
		mapData = new MapData(10, 10);
		// TODO add seed support
		MapGenerator mapGenerator = new MapGenerator();
		mapGenerator.GenerateMap(mapData);
		mapRenderer.SetMap(mapData);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
