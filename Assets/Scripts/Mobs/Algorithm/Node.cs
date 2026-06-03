using UnityEngine;

public class Node
{
    public Vector3Int Coord;
    public bool IsWalkable;

    public int g;
    public int h;
    public int f => g + h;

    public Node Parent;

    public Vector3 WorldPos;

    public Node(Vector3Int Coord,bool IsWalkable, Vector3 WorldPos)
    {
        this.Coord = Coord;
        this.IsWalkable = IsWalkable;
        this.WorldPos = WorldPos;
    }
}
