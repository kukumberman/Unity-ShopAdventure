using UnityEngine;

[CreateAssetMenu(
    fileName = nameof(InventoryItemScriptableObject),
    menuName = "SO/Inventory/InventoryItem",
    order = 100
)]
public sealed class InventoryItemScriptableObject : ScriptableObject
{
    [SerializeField]
    private string _id;

    [SerializeField]
    private Sprite _sprite;

    [SerializeField]
    private GameObject _prefab;

    [SerializeField]
    private RawShape _shape;

    private RawShape[] _shapesWithRotation;

    public string Id => _id;

    public Sprite Sprite => _sprite;

    public GameObject Prefab => _prefab;

    public int Width => _shape.Width;

    public int Height => _shape.Height;

    public int TotalSize => Width * Height;

    public int OccupiedSize()
    {
        int counter = 0;

        for (int i = 0, length = TotalSize; i < length; i++)
        {
            if (CellAt(i))
            {
                counter += 1;
            }
        }

        return counter;
    }

    public bool CellAt(int index)
    {
        return _shape.CellAt(index);
    }

    public bool CellAt(int x, int y)
    {
        var index = y * Width + x;
        return _shape.CellAt(index);
        //return _shape.CellAt(x, y);
    }

    public RawShape GetRotatedShape(int rotationIndex)
    {
        return _shapesWithRotation[rotationIndex];
    }

    [ContextMenu(nameof(CreatedRotatedShapes))]
    public void CreatedRotatedShapes()
    {
        _shapesWithRotation = new RawShape[4];

        _shapesWithRotation[0] = _shape;

        for (int i = 1; i < _shapesWithRotation.Length; i++)
        {
            _shapesWithRotation[i] = MakeRotatedShapeClockwise90(_shapesWithRotation[i - 1]);
        }
    }

    private static RawShape MakeRotatedShapeClockwise90(RawShape inputShape)
    {
        var shape = new RawShape();

        shape.Resize(inputShape.Height, inputShape.Width);

        for (int y = 0; y < inputShape.Height; y++)
        {
            for (int x = 0; x < inputShape.Width; x++)
            {
                var value = inputShape.CellAt(x, y);

                var yy = inputShape.Height - 1 - y;

                shape.SetCellAt(yy, x, value);
            }
        }

        return shape;
    }
}
