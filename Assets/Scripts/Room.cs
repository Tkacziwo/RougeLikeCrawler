using UnityEngine;

public class Room : MonoBehaviour
{
    public int width;

    public int length;

    [SerializeField] private GameObject wallPrefab;

    [SerializeField] private GameObject corridorPrefab;

    public void InitDimensions(int width, int length)
    {
        this.width = width;
        this.length = length;
    }

    public void ConstructWalls(RoomContructionInfo info)
    {
        info.ConstructPosVector(transform.position, width, length);

        PlaceWallOrCorridor(info.North, info.NorthPos);
        PlaceWallOrCorridor(info.East, info.EastPos);
        PlaceWallOrCorridor(info.South, info.SouthPos);
        PlaceWallOrCorridor(info.West, info.WestPos);
    }

    private void PlaceWallOrCorridor(ConstructionInfo direction, Vector3 pos)
    {
        if (IsCorridor(direction))
        {
            Instantiate(corridorPrefab, pos, Quaternion.identity);
        }
        else if (IsWall(direction))
        {
            Instantiate(wallPrefab, pos, Quaternion.identity);
        }
    }

    private bool IsCorridor(ConstructionInfo constructionInfo)
        => constructionInfo == ConstructionInfo.Corridor;

    private bool IsWall(ConstructionInfo constructionInfo)
        => constructionInfo == ConstructionInfo.Wall;
}

public class RoomContructionInfo
{
    public ConstructionInfo North { get; set; }

    public Vector3 NorthPos { get; set; }

    public ConstructionInfo East { get; set; }

    public Vector3 EastPos { get; set; }

    public ConstructionInfo South { get; set; }

    public Vector3 SouthPos { get; set; }

    public ConstructionInfo West { get; set; }

    public Vector3 WestPos { get; set; }

    public void ConstructPosVector(Vector3 pos, float roomWidth, float roomLength)
    {
        NorthPos = pos + new Vector3(0, 0, pos.z + roomLength / 2);
        EastPos = pos + new Vector3(pos.x + roomWidth / 2, 0, 0);
        SouthPos = pos + new Vector3(0, 0, pos.z - roomLength / 2);
        WestPos = pos + new Vector3(pos.x - roomWidth / 2, 0, 0);
    }
}

public enum ConstructionInfo
{
    Wall,
    Corridor,
    None
}