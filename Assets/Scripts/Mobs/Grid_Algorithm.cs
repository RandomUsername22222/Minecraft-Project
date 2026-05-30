using System;
using System.Collections.Generic;
using UnityEngine;

public class Grid_Algorithm : MonoBehaviour
{
    public GridScale Scale;
    public LayerMask HitLayer;

    List<Vector3> Grids = new List<Vector3>();
    List<Obstacle> Obstacles = new List<Obstacle>();
    private void Start()
    {
        GenerateGrid();
    }
    public void GenerateGrid()
    {
        Vector3 Pos = transform.position;
        Pos.x = (int)Pos.x;
        Pos.y = (int)Pos.y;
        Pos.z = (int)Pos.z;
        Pos.x -= Scale.x;
        Pos.y -= Scale.y;
        Pos.z -= Scale.z;
        for (int y = 0; y < Scale.y * 2; y++)
        {
            for (int z = 0; z < Scale.z * 2; z++)
            {
                for (int x = 0; x < Scale.x * 2; x++)
                {
                    Vector3 GridPos = new Vector3(Pos.x + x, Pos.y + y, Pos.z + z);
                    Grids.Add(GridPos);
                    Obstacle Obstacle = OnObstacle(GridPos);
                    if (Obstacle.IsObstacle)
                    {
                        Obstacles.Add(Obstacle);
                    }
                }
            }
        }
    }
    public Obstacle OnObstacle(Vector3 Pos)
    {
        RaycastHit[] Hits = Physics.BoxCastAll(Pos, (Vector3.one / 2f) - new Vector3(0.01f, 0.01f, 0.01f), Vector3.down,Quaternion.identity,0,HitLayer);
        if (Hits.Length > 0)
        {
            Obstacle Obstacle = new Obstacle();
            Obstacle.IsObstacle = true;
            Obstacle.Pos = Pos;
            Obstacle.Height = Vector3.Distance(Vector3.up * Pos.y, Vector3.up * transform.position.y);

            return Obstacle;
        }
        return new Obstacle();
    }
    private void OnDrawGizmos()
    {
        for (int i = 0; i < Grids.Count; i++)
        {
            Gizmos.color = Color.black;
            Gizmos.DrawWireCube(Grids[i],Vector3.one);
        }
        for (int i = 0; i < Obstacles.Count; i++)
        {
            Gizmos.color = Color.salmon;
            Gizmos.DrawCube(Obstacles[i].Pos, Vector3.one);
        }
    }
    public Vector3[] GeneratePath(Vector3 SeldPos,Vector3 TargetPos)
    {
        List<Vector3> DesirePaths = new List<Vector3>();

        Vector3 Clacker = SeldPos;
        Clacker.x = (int)Clacker.x;
        Clacker.y = (int)Clacker.y - 1;
        Clacker.z = (int)Clacker.z;

        Vector3 CostGround = Vector3.one * Mathf.Infinity;
        for (int i = 0; i < Grids.Count; i++)
        {
            if (Vector3.Distance(Clacker, Grids[i]) < 1.9f)  // Ground First
            {
                for (int j = 0; j < Obstacles.Count; j++)
                {
                    if (Obstacles[j].Pos == Grids[i])
                    {
                        if (Vector3.Distance(Obstacles[j].Pos, Grids[i]) <= CostGround.magnitude)
                        {
                            CostGround = Grids[i];
                        }
                    }
                }
            }
        }

        return DesirePaths.ToArray();
    }
}
[Serializable]
public class Obstacle
{
    public bool IsObstacle = false;
    public Vector3 Pos;
    public float Height;
}
[Serializable]
public class GridScale
{
    public int x;
    public int y;
    public int z;
}