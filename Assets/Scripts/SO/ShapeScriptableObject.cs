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

    public void SetCellAt(int index, bool value)
    {
        _shape.SetCellAt(index, value);
    }

    public void SetCellAt(int x, int y, bool value)
    {
        _shape.SetCellAt(x, y, value);
    }

    public void Resize(int width, int height)
    {
        _shape.Resize(width, height);
    }

    public void CreateFromSprite(Sprite sprite)
    {
        ShapeUnityUtility.FillShapeFromSprite(sprite, _shape);
    }

    public void SetShape(RawShape shape)
    {
        _shape = shape;
    }
}
