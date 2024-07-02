using UnityEngine;

public sealed class InventoryViewWorldSpace : InventoryViewBase
{
    private const bool kInverseVertically = true;

    [SerializeField]
    private GameObject _floorCellPrefab;

    [SerializeField]
    private Transform _floorCellContentParent;

    [SerializeField]
    private GameObject _cubeCellPrefab;

    [SerializeField]
    private Transform _itemsContentParent;

    [SerializeField]
    private GridPlacement _gridPlacement;

    private Vector2Int _cellPosition;

    private System.Random _random;

    private void Update()
    {
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        var plane = new Plane(Vector3.up, Vector3.zero);

        if (plane.Raycast(ray, out var distance))
        {
            var point = ray.GetPoint(distance);

            _cellPosition = WorldPositionToGrid(point);

            // test
            //if (_itemsContentParent.childCount > 0)
            //{
            //    var child = _itemsContentParent.GetChild(0);
            //    child.transform.position = GridPositionToWorld(_cellPosition);
            //}
        }
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            var position = _floorCellContentParent.position;

            var center2d = _gridPlacement.GetCenter();
            var offset = new Vector3(center2d.x, 0, center2d.y);

            var totalSize2d = _gridPlacement.GetTotalSize();
            var size = new Vector3(totalSize2d.x, 0, totalSize2d.y);

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(position + offset, size);
        }
    }

    public override void Create(IShape shape)
    {
        _gridPlacement.GridSize.x = shape.Width;
        _gridPlacement.GridSize.y = shape.Height;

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

    protected override void Inventory_OnCollectionChanged()
    {
        for (int i = _itemsContentParent.childCount - 1; i >= 0; i--)
        {
            var child = _itemsContentParent.GetChild(i);
            Destroy(child.gameObject);
        }

        _random = new System.Random(0);

        for (int i = 0; i < _inventory.Items.Count; i++)
        {
            var dynamicItem = _inventory.Items[i];

            var item = CreateItem(dynamicItem);
            item.transform.SetParent(_itemsContentParent);
        }
    }

    private GameObject CreateFloorCell(int x, int y)
    {
        var gridY = kInverseVertically ? (_gridPlacement.GridSize.y - 1 - y) : y;

        var position2d = _gridPlacement.GetPosition(x, gridY);
        var position = new Vector3(position2d.x, 0, position2d.y);

        var cell = Instantiate(_floorCellPrefab, position, Quaternion.identity);
        cell.name = $"{x}:{y}";

        return cell;
    }

    private GameObject CreateItem(InventoryItem dynamicItem)
    {
        var container = new GameObject();

        var position = GridPositionToWorld(new Vector2Int(dynamicItem.X, dynamicItem.Y));

        container.transform.position = position;

        var shape = dynamicItem.StaticItem.GetRotatedShape(dynamicItem.Rotation);
        AttachCubes(shape, container);

        container.name = $"{dynamicItem.X}:{dynamicItem.Y} - {dynamicItem.StaticItem.Id}";

        return container;
    }

    private void AttachCubes(IShape shape, GameObject container)
    {
        var gridPlacement = new GridPlacement();
        gridPlacement.Pivot = new Vector2(0, 1);
        gridPlacement.ChunkSize = _gridPlacement.ChunkSize;
        gridPlacement.Spacing = _gridPlacement.Spacing;
        gridPlacement.GridSize.x = shape.Width;
        gridPlacement.GridSize.y = shape.Height;

        var hue01 = (float)_random.NextDouble();

        var color = Color.HSVToRGB(hue01, 1, 1);

        var material = new Material(
            _cubeCellPrefab.GetComponentInChildren<MeshRenderer>().sharedMaterial
        );

        material.color = color;

        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                if (!shape.CellAt(x, y))
                {
                    continue;
                }

                var gridY = kInverseVertically ? shape.Height - 1 - y : y;

                var position2d = gridPlacement.GetPosition(x, gridY);
                var position = new Vector3(position2d.x, 0, position2d.y);

                var cube = Instantiate(_cubeCellPrefab, position, Quaternion.identity);
                cube.name = $"{y}:{x}";

                cube.transform.SetParent(container.transform, false);

                cube.GetComponentInChildren<MeshRenderer>().sharedMaterial = material;
            }
        }
    }

    private Vector2Int WorldPositionToGrid(Vector3 position)
    {
        var cellSize = _gridPlacement.ChunkSize;

        var center2d = _gridPlacement.GetCenter();
        var center = new Vector3(center2d.x, 0, center2d.y);

        var snapPosition = position;
        snapPosition -= center;

        var contentParentWorldPosition = _floorCellContentParent.position;
        snapPosition -= contentParentWorldPosition;

        snapPosition.x = Mathf.Round(snapPosition.x / cellSize) * cellSize;
        snapPosition.y = 0;
        snapPosition.z = Mathf.Round(snapPosition.z / cellSize) * cellSize;

        snapPosition += contentParentWorldPosition;

        var localPosition = _floorCellContentParent.InverseTransformPoint(snapPosition);

        var gridPosition = Vector2Int.zero;
        gridPosition.x = Mathf.FloorToInt(localPosition.x / cellSize);
        gridPosition.y = Mathf.FloorToInt(localPosition.z / cellSize);

        var shapeHalfSize = _gridPlacement.GridSize / 2;

        gridPosition.x += shapeHalfSize.x;
        gridPosition.y += shapeHalfSize.y;

        if (kInverseVertically)
        {
            gridPosition.y = _gridPlacement.GridSize.y - 1 - gridPosition.y;
        }

        return gridPosition;
    }

    private Vector3 GridPositionToWorld(Vector2Int gridPosition)
    {
        var gridY = kInverseVertically ? _inventory.Height - 1 - gridPosition.y : gridPosition.y;

        var position2d = _gridPlacement.GetPosition(gridPosition.x, gridY);
        var position = new Vector3(position2d.x, 0, position2d.y);

        var cellHalfSize = _gridPlacement.ChunkSize * 0.5f;

        position.x -= cellHalfSize;
        position.z += cellHalfSize;

        position += _floorCellContentParent.transform.position;

        return position;
    }
}
