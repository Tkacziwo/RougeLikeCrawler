using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public enum RoomType
{
    Empty,
    General,
    Corridor
}

public class RoomGenerator : MonoBehaviour
{
    [SerializeField] private int amountOfRooms = 10;

    private int generatedRooms = 0;

    [SerializeField] private int roomWidth = 20;

    [SerializeField] private int roomLength = 20;

    [SerializeField] private GameObject testRoomPrefab;

    private float roomSpacing = 0.5f;

    private List<GameObject> rooms = new();

    private List<Vector3> usedPositions = new();

    private List<Vector3> positionsUsedForGenerate = new();

    private RoomType[,] grid = new RoomType[50, 50];

    private GameObject[,] roomGrid = new GameObject[50, 50];

    [SerializeField] private GameObject testCorridorPrefab;

    void Start()
    {
        PrepareGrid();
        CreatePathsBetweenRooms();
        SpawnRooms();
    }

    private void CreatePathsBetweenRooms()
    {
       
    }

    private void SpawnRooms()
    {
        for (int i = 0; i < 50; i++)
        {
            for (int j = 0; j < 50; j++)
            {
                if (grid[i, j] == RoomType.General)
                {
                    Vector3 pos = new(i * roomWidth, 0, j * roomLength);
                    var obj = Instantiate(testRoomPrefab, pos, Quaternion.identity);
                    Vector3 localScale = obj.transform.localScale;
                    obj.transform.localScale = new Vector3(localScale.x * roomWidth - roomSpacing, localScale.y, localScale.z * roomLength - roomSpacing);
                    roomGrid[i, j] = obj;
                }
            }
        }
    }

    private void PrepareGrid()
    {
        System.Random rnd = new();

        int maxIterations = 10000000;
        int i = 0;
        while (generatedRooms < amountOfRooms && maxIterations > i)
        {
            var posX = rnd.Next(0, 50);
            var posZ = rnd.Next(0, 50);
            if (grid[posX, posZ] == RoomType.Empty)
            {
                grid[posX, posZ] = RoomType.General;

                generatedRooms++;
            }
            i++;
        }
    }

    private void GenerateRooms()
    {
        // 1 pokoj generuje się na kordynatach x = 0, y = 0, z = 0
        Vector3 position = new(0, 0, 0);

        Vector3 parentPosition = position;
        usedPositions.Add(position);

        {
            if (generatedRooms < amountOfRooms)
            {
                var obj = Instantiate(testRoomPrefab, position, Quaternion.identity);
                Vector3 localScale = obj.transform.localScale;

                obj.transform.localScale = new Vector3(localScale.x * roomWidth - roomSpacing, localScale.y, localScale.z * roomLength - roomSpacing);
                rooms.Add(obj);
                obj.GetComponent<Room>().InitDimensions(roomWidth, roomLength);
                generatedRooms++;
            }
        }

        GenerateRoomsIterative();
        positionsUsedForGenerate.Add(position);

        GenerateRoomsIterative();
    }

    private void GenerateRoomsIterative()
    {
        var positionsUsedForThisStep = new List<Vector3>();
        foreach (var usedPosition in usedPositions)
        {
            if (positionsUsedForGenerate.Contains(usedPosition))
            {
                continue;
            }
            else
            {
                var positions = GenerateNeighbourPositions(usedPosition);
                positionsUsedForThisStep.AddRange(positions);
                positionsUsedForGenerate.Add(usedPosition);
                for (int i = 0; i < positions.Count; i++)
                {
                    if (generatedRooms < amountOfRooms)
                    {
                        var obj = Instantiate(testRoomPrefab, positions[i], Quaternion.identity);
                        Vector3 localScale = obj.transform.localScale;

                        obj.transform.localScale = new Vector3(localScale.x * roomWidth - roomSpacing, localScale.y, localScale.z * roomLength - roomSpacing);
                        rooms.Add(obj);
                        obj.GetComponent<Room>().InitDimensions(roomWidth, roomLength);
                        generatedRooms++;
                    }
                }
            }
        }
        usedPositions.AddRange(positionsUsedForThisStep);
    }

    private List<Vector3> GenerateNeighbourPositions(Vector3 centre)
    {
        List<Vector3> neighbours = new();

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                Vector3 vec = new(i * roomWidth, 0, j * roomLength);
                vec += centre;
                if (vec == centre || usedPositions.Contains(vec))
                {
                    continue;
                }
                else
                {
                    neighbours.Add(vec);
                }
            }
        }
        return ReorderRooms(neighbours, centre);
    }

    private List<Vector3> ReorderRooms(List<Vector3> neighbourPositions, Vector3 centre)
    {
        // north = centre + roomlength
        List<Vector3> orderedNeighbours = new();

        var northPos = centre + new Vector3(0, 0, roomLength);
        var eastPos = centre + new Vector3(roomWidth, 0, 0);
        var southPos = centre + new Vector3(0, 0, -roomLength);
        var westpos = centre + new Vector3(-roomWidth, 0, 0);

        if (neighbourPositions.Contains(northPos))
        {
            orderedNeighbours.Add(northPos);
        }

        if (neighbourPositions.Contains(eastPos))
        {
            orderedNeighbours.Add(eastPos);
        }

        if (neighbourPositions.Contains(southPos))
        {
            orderedNeighbours.Add(southPos);
        }

        if (neighbourPositions.Contains(westpos))
        {
            orderedNeighbours.Add(westpos);
        }

        List<Vector3> temp = new();
        System.Random rnd = new();
        while (temp.Count < orderedNeighbours.Count)
        {
            var i = rnd.Next(0, orderedNeighbours.Count);
            if (!temp.Contains(orderedNeighbours[i]))
            {
                temp.Add(orderedNeighbours[i]);
            }
        }

        orderedNeighbours = temp;

        foreach (var pos in neighbourPositions)
        {
            if (pos != northPos && pos != eastPos && pos != southPos && pos != westpos)
            {
                orderedNeighbours.Add(pos);
            }
        }

        return orderedNeighbours;
    }
}
