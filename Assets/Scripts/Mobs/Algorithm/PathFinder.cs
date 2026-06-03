using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
    public static PathFinder Instance;

    void Awake() => Instance = this;

    public List<Node> FindPath(Vector3 StartPos,Vector3 TargetPos)
    {
        Node StartNode = GridManger.Instance.GetNode(StartPos);
        Node TargetNode = GridManger.Instance.GetNode(TargetPos);

        List<Node> OpenList = new List<Node>();
        HashSet<Node> ClosedList = new HashSet<Node>();
        OpenList.Add(StartNode);

        while (OpenList.Count > 0)
        {
            Node Current = GetLowesstF(OpenList);

            if (Current == TargetNode)
                return RetracePath(StartNode, TargetNode);
            OpenList.Remove(Current);
            ClosedList.Add(Current);
            foreach (Node neighbor in GridManger.Instance.GetNeighbors(Current))
            {
                if (!neighbor.IsWalkable || ClosedList.Contains(neighbor)) continue;

                int newG = Current.g + 1;

                if (newG < neighbor.g || !OpenList.Contains(neighbor))
                {
                    neighbor.g = newG;
                    neighbor.h = ManhattanDist(neighbor, TargetNode);
                    neighbor.Parent = Current;
                    if (!OpenList.Contains(neighbor))
                        OpenList.Add(neighbor);
                }
           }
        }
        return null;
    }

    Node GetLowesstF(List<Node> Openlist)
    {
        Node Lowest = Openlist[0];
        foreach (Node node in Openlist)
            if (node.f < Lowest.f) Lowest = node;
        return Lowest;
    }
    int ManhattanDist(Node a, Node b)
    {
        return Mathf.Abs(a.Coord.x - b.Coord.x) + Mathf.Abs(a.Coord.y - b.Coord.y) + Mathf.Abs(a.Coord.z - b.Coord.z);
    }

    List<Node> RetracePath(Node Start,Node End)
    {
        List<Node> Path = new List<Node>();
        Node Current = End;

        while (Current != Start)
        {
            Path.Add(Current);
            Current = Current.Parent;
        }
        Path.Reverse();
        return Path;
    }
}
