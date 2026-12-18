# Basic Architecture

MapGenerator generates a map structure (based on RNG seeds, ideally) and creates a MapData type. This type concentrates information regarding Tile positions and others. This is then passed to a MapRenderer, in which task is to physically render the map to the viewport. This is all encapsulated by the Level class, which represents the actual scene that orchestrates a player, the map, etc. 
