public class DungeonCorridor
{
    public const int TileCount = 4;

    public DungeonRoom FirstRoom { get; }
    public DungeonRoom LastRoom { get; }

    private readonly bool[] visitedTiles = new bool[TileCount];

    public DungeonCorridor(DungeonRoom firstRoom, DungeonRoom lastRoom)
    {
        FirstRoom = firstRoom;
        LastRoom = lastRoom;
    }

    public bool IsVisited(int tileIndex)
    {
        return visitedTiles[tileIndex];
    }

    public void Visit(int tileIndex)
    {
        visitedTiles[tileIndex] = true;
    }
}
