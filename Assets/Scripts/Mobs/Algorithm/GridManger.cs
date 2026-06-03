using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GridManger : MonoBehaviour
{
    public static GridManger Instance;
    [SerializeField] Vector3Int _gridSize;
    [SerializeField] LayerMask ObstacleLayer;

    Node[,,] _grid;

    public Vector3Int Gridize => _gridSize;

    private void Awake()
    {
        Instance = this;
        BuildGrid();
    }
    void BuildGrid()
    {
        _grid = new Node[_gridSize.x, _gridSize.y, _gridSize.z];
        for (int x = 0; x < _gridSize.x; x++) for (int y = 0; y < _gridSize.y; y++) for (int z = 0; z < _gridSize.z; z++)
        {
            Vector3 WorldPos = new Vector3(
                (x * 1 - _gridSize.x * 1 * 0.5f) + transform.position.x,
                y * 1 - _gridSize.y * 1 * 0.5f + transform.position.y,
                z * 1 - _gridSize.z * 1 * 0.5f + transform.position.z
                );
            bool IsWalkable = !Physics.CheckBox(WorldPos,(Vector3.one / 2) - new Vector3(0.01f, 0.01f, 0.01f),Quaternion.identity,ObstacleLayer);
            _grid[x, y, z] = new Node(new Vector3Int(x, y, z), IsWalkable, WorldPos);
        }
    }

    public Node GetNode(Vector3 WorldPos)
    {
        int x = Mathf.RoundToInt(WorldPos.x / 1 + _gridSize.x * 0.5f);
        int y = Mathf.RoundToInt(WorldPos.y / 1 + _gridSize.y * 0.5f);
        int z = Mathf.RoundToInt(WorldPos.z / 1 + _gridSize.z * 0.5f);

        x = Mathf.Clamp(x,0,_gridSize.x - 1);
        y = Mathf.Clamp(y, 0, _gridSize.y - 1);
        z = Mathf.Clamp(z, 0, _gridSize.z - 1);
        return _grid[x, y, z];
    }

    public Node[] GetNeighbors(Node node)
    {
        var neighbors = new List<Node>();

        int[] dx = { -1, 1, 0, 0, 0, 0 };
        int[] dy = { 0, 0, -1, 1, 0, 0 };
        int[] dz = { 0, 0, 0, 0, -1, 1 };
        for (int i = 0; i < 6; i++)
        {
            int nx = node.Coord.x + dx[i];
            int ny = node.Coord.y + dy[i];
            int nz = node.Coord.z + dz[i];
            if (nx >= 0 && nx < _gridSize.x && ny >= 0 && ny < _gridSize.y && nz >= 0 && nz < _gridSize.z)
                neighbors.Add(_grid[nx, ny, nz]);
        }
        return neighbors.ToArray();
    }

    private void OnDrawGizmos()
    {
        if (_grid == null) return;

        foreach (var node in _grid)
        {
            Gizmos.color = node.IsWalkable ? Color.white : Color.yellow;
            Gizmos.DrawWireCube(node.WorldPos, Vector3.one * 0.9f);
        }
    }
}
