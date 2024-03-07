using UnityEngine;

[CreateAssetMenu(
    fileName = nameof(ShapeScriptableObject),
    menuName = "SO/Inventory/Shape",
    order = 0
)]
public sealed class ShapeScriptableObject : ScriptableObject, IShape
{
    [SerializeField]
    private RawShape _shape;

    public int Width => _shape.Width;

    public int Height => _shape.Height;

    public bool CellAt(int index)
    {
        return _shape.CellAt(index);
    }

    public bool CellAt(int x, int y)
    {
        return _shape.CellAt(x, y);
    }
}
