using Godot;
/**
* Responsible for rendering generated maps to a physical scene.
*/
public partial class MapRenderer : Node2D{

	private const int CellSize = 32; // Pixels
	private MapData mapData;
	public void SetMap(MapData mapData)
	{
		this.mapData = mapData;
		Vector2 mapSize = new(mapData.Width * CellSize, mapData.Height * CellSize);
		// Takes the viewport and centralizes it.
		if (mapSize.X < GetViewportRect().Size.X && mapSize.Y < GetViewportRect().Size.Y)
		{
			this.Position = (GetViewportRect().Size - mapSize) / 2.0f;
		}
		QueueRedraw();
	}
	public override void _Draw(){
		if (mapData == null)
			return;

		// Runs the map in a O(n²) setting
		for (int x = 0; x < mapData.Width; x++){
			for (int y = 0; y < mapData.Height; y++){
				Vector2 position = new(x * CellSize, y * CellSize);
				Rect2 rectangle = new(position, new Vector2(CellSize, CellSize));

				// Draws the cell proper
				DrawRect(rectangle, GetColor(mapData.GetTile(x, y)));
				// Draws the border of the cell
				DrawRect(rectangle, Colors.Black, false, 1.0f);
			}
		}
	}

	private Color GetColor(TileType type)
	{
		return type switch
		{
			TileType.Transposable => Colors.White,
			TileType.Intransposable => Colors.Gray,
			TileType.Danger => Colors.Red,
			TileType.Spawn => Colors.Blue,
			TileType.Goal => Colors.Green,
			_ => Colors.Black
		};
	}
}
