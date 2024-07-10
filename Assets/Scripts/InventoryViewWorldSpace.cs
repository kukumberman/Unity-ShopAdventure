using UnityEngine;

public sealed class InventoryViewWorldSpace : InventoryViewBase
{
    public const bool kInverseVertically = true;

    [SerializeField]
    private GameObject _cubeCellPrefab;

    [SerializeField]
    private Transform _itemsContentParent;

    [SerializeField]
    private GridPlacement _gridPlacement;

    [SerializeField]
    private FloorCellGeneratorBehaviour _floorCellGenerator;

    [SerializeField]
    private ShapeMeshGeneratorBehaviour _shapeMeshGenerator;

    [SerializeField]
    private TileContourGeneratorBehaviour _tileCountourGenerator;

    private IShape _shape;

    private Transform _origin;

    public float CellSize => _gridPlacement.ChunkSize;

    public Inventory Inventory => _inventory;

    //private System.Random _random;

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (_shape == null)
        {
            return;
        }

        var radius = _gridPlacement.ChunkSize * 0.5f;
        radius *= 0.5f;

        for (int y = 0; y < _shape.Height; y++)
        {
            for (int x = 0; x < _shape.Width; x++)
            {
                var position = GetCellPosition(x, y);

                var solid = _shape.CellAt(x, y);

                Gizmos.color = solid ? Color.green : Color.red;
                Gizmos.DrawWireSphere(position, radius);

                var item = _inventory.ItemAt(x, y);

                if (item != null)
                {
                    var magic = 25;

                    var hashCode = item.Id.GetHashCode();
                    hashCode = Mathf.Abs(hashCode);
                    hashCode %= magic;

                    var hue01 = (float)hashCode / magic;
                    var color = Color.HSVToRGB(hue01, 1, 1);

                    Gizmos.color = color;
                    Gizmos.DrawSphere(position, radius);
                }
            }
        }
    }

    public Vector3 GetCellPosition(int x, int y)
    {
        var gridY = kInverseVertically ? (_gridPlacement.GridSize.y - 1 - y) : y;

        var position2d = _gridPlacement.GetPosition(x, gridY);
        var position = new Vector3(position2d.x, 0, position2d.y);

        position += _origin.position;

        return position;
    }

    public override void Create(IShape shape)
    {
        _shape = shape;

        _gridPlacement.GridSize.x = shape.Width;
        _gridPlacement.GridSize.y = shape.Height;

        if (_floorCellGenerator != null)
        {
            _floorCellGenerator.Init(_gridPlacement);
            _floorCellGenerator.Generate(shape);
            _origin = _floorCellGenerator.transform;
        }
        else if (_shapeMeshGenerator != null)
        {
            _shapeMeshGenerator.Shape = shape;
            _shapeMeshGenerator.GenerateAndApply();
            _origin = _shapeMeshGenerator.transform;
        }

        if (_tileCountourGenerator != null)
        {
            _tileCountourGenerator.FuncGridToWorld = GridPositionToWorld;
            _tileCountourGenerator.Create(shape);
        }
    }

    protected override void Inventory_OnCollectionChanged()
    {
        /*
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
        */
    }

    /*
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
    */

    public Vector2Int WorldPositionToGrid(Vector3 position)
    {
        var cellSize = _gridPlacement.ChunkSize;

        var center2d = _gridPlacement.GetCenter();
        var center = new Vector3(center2d.x, 0, center2d.y);

        var snapPosition = position;
        snapPosition -= center;

        var offset = -cellSize * 0.5f;

        if (_gridPlacement.GridSize.x % 2 == 0)
        {
            snapPosition.x += offset;
        }

        if (_gridPlacement.GridSize.y % 2 == 0)
        {
            snapPosition.z += offset;
        }

        var contentParentWorldPosition = _origin.position;
        snapPosition -= contentParentWorldPosition;

        snapPosition.x = Mathf.Round(snapPosition.x / cellSize) * cellSize;
        snapPosition.y = 0;
        snapPosition.z = Mathf.Round(snapPosition.z / cellSize) * cellSize;

        snapPosition += contentParentWorldPosition;

        var localPosition = _origin.InverseTransformPoint(snapPosition);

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

    public Vector3 GridPositionToWorld(Vector2Int gridPosition)
    {
        var gridY = kInverseVertically ? _inventory.Height - 1 - gridPosition.y : gridPosition.y;

        var position2d = _gridPlacement.GetPosition(gridPosition.x, gridY);
        var position = new Vector3(position2d.x, 0, position2d.y);

        var cellHalfSize = _gridPlacement.ChunkSize * 0.5f;

        position.x -= cellHalfSize;
        position.z += cellHalfSize;

        position += _origin.position;

        return position;
    }
}
