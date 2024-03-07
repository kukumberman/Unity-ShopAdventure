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
    private RawShape _shape;

    public string Id => _id;

    public Sprite Sprite => _sprite;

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
}
