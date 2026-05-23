using System;
using System.Collections.Generic;
using UnityEngine;

public class GridGeneratePath : MonoBehaviour
{
    public GridSize Scale;
    List<Vector3> Paths = new List<Vector3>();
    List<Vector3> Obstacles = new List<Vector3>();
    public LayerMask HitLayer;
    private void Start()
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
            for (int i = 0; i < Scale.z * 2; i++)
            {
                for (int j = 0; j < Scale.x * 2; j++)
                {
                    Paths.Add(new Vector3(Pos.x + j, Pos.y + y, Pos.z + i));
                    if (IsObstacle(new Vector3(Pos.x + j, Pos.y + y, Pos.z + i)))
                    {
                        Obstacles.Add(new Vector3(Pos.x + j, Pos.y + y, Pos.z + i));
                    }
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        for (int i = 0; i < Paths.Count; i++)
        {
            if (!IsObstacle(Paths[i]))
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireCube(Paths[i], Vector3.one);
            }
            else
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawCube(Paths[i], Vector3.one);
            }
        }
    }

    public Vector3[] GeneratePath(Vector3 SelfPos,Vector3 Target)
    {
        SelfPos.x = (int)SelfPos.x;
        SelfPos.y = (int)SelfPos.y;
        SelfPos.z = (int)SelfPos.z;

        Target.x = (int)Target.x;
        Target.y = (int)Target.y;
        Target.z = (int)Target.z;

        //float Rated = Mathf.Infinity;



        return new Vector3[0];
    }

    bool IsObstacle(Vector3 Pos)
    {
        RaycastHit[] Hits = Physics.BoxCastAll(Pos, (Vector3.one / 2f) - new Vector3(0.01f, 0.01f, 0.01f), Vector3.down, Quaternion.identity, 0f,HitLayer);
        if (Hits.Length > 0)
            return true;
        return false;
    }
}
[Serializable]
public class GridSize
{
    public int x;
    public int y;
    public int z;
}