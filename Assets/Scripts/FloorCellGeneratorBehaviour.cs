using UnityEngine;

public sealed class FloorCellGeneratorBehaviour : MonoBehaviour
{
    [SerializeField]
    private GameObject _floorCellPrefab;

    [SerializeField]
    private Transform _floorCellContentParent;

    private GridPlacement _gridPlacement;

    private void OnDrawGizmos()
    {
        if (_gridPlacement == null)
        {
            return;
        }

        if (!Application.isPlaying)
        {
            return;
        }

        var position = _floorCellContentParent.position;

        var center2d = _gridPlacement.GetCenter();
        var offset = new Vector3(center2d.x, 0, center2d.y);

        var totalSize2d = _gridPlacement.GetTotalSize();
        var size = new Vector3(totalSize2d.x, 0, totalSize2d.y);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(position + offset, size);
    }

    public void Init(GridPlacement gridPlacement)
    {
        _gridPlacement = gridPlacement;
    }

    public void Generate(IShape shape)
    {
        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                if (shape.CellAt(x, y))
                {
                    var cell = CreateFloorCell(x, y);

                    cell.transform.SetParent(_floorCellContentParent, false);
                }
            }
        }
    }

    private GameObject CreateFloorCell(int x, int y)
    {
        var gridY = InventoryViewWorldSpace.kInverseVertically
            ? (_gridPlacement.GridSize.y - 1 - y)
            : y;

        var index = y * _gridPlacement.GridSize.x + x;

        var position2d = _gridPlacement.GetPosition(x, gridY);
        var position = new Vector3(position2d.x, 0, position2d.y);

        var cell = Instantiate(_floorCellPrefab, position, Quaternion.identity);
        cell.name = $"{index}: ({x}; {y})";

        return cell;
    }
}
