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

    public void CreateFromSprite(Sprite sprite)
    {
        var rect = sprite.rect;

        var x = (int)rect.x;
        var y = (int)rect.y;
        var width = (int)rect.width;
        var height = (int)rect.height;

        var pixels = sprite.texture.GetPixels(x, y, width, height);

        _shape = new RawShape();
        _shape.Resize(width, height);

        for (int i = 0; i < pixels.Length; i++)
        {
            var xx = i % width;
            var yy = i / width;

            yy = height - 1 - yy;

            var solid = pixels[i] == Color.white;
            _shape.SetCellAt(xx, yy, solid);
        }
    }

    public void SetShape(RawShape shape)
    {
        _shape = shape;
    }
}
