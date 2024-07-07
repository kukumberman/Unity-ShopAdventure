using UnityEngine;

public sealed class TileDebugBehaviour : MonoBehaviour
{
    public const int IndexTopLeft = 0;
    public const int IndexTopRight = 1;
    public const int IndexBottomLeft = 2;
    public const int IndexBottomRight = 3;

    private static GridPlacement _gridPlacement = new GridPlacement
    {
        ChunkSize = 0.5f,
        GridSize = new Vector2Int(2, 2),
        Pivot = new Vector2(0.5f, 0.5f),
        Spacing = 0,
    };

    private void OnDrawGizmos()
    {
        var myName = gameObject.name;

        if (myName.Length != 4)
        {
            return;
        }

        DrawColoredBox(myName, IndexTopLeft, 0, 1);
        DrawColoredBox(myName, IndexTopRight, 1, 1);
        DrawColoredBox(myName, IndexBottomLeft, 0, 0);
        DrawColoredBox(myName, IndexBottomRight, 1, 0);
    }

    private void DrawColoredBox(string name, int index, int x, int y)
    {
        var solid = name[index] == '1';
        var color = solid ? Color.green : Color.red;

        Gizmos.color = color;
        DrawCubeAt(x, y);
    }

    private void DrawCubeAt(int x, int y)
    {
        var position2d = _gridPlacement.GetPosition(x, y);
        var position = new Vector3(position2d.x, 0, position2d.y);

        position += transform.position;
        position += _gridPlacement.ChunkSize * 0.5f * Vector3.up;

        var size = Vector3.one * _gridPlacement.ChunkSize;
        Gizmos.DrawWireCube(position, size);
    }
}
