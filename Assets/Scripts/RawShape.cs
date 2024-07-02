using System;
using UnityEngine;
using Array2DEditor;

[Serializable]
public sealed class RawShape : IShape
{
    [SerializeField]
    private Array2DBool _array;

    public int Width => _array.GridSize.x;

    public int Height => _array.GridSize.y;

    public void Resize(int width, int height)
    {
        _array = new Array2DBool();

        _array.GridSize = new Vector2Int(width, height);

        _array.Reset();
    }

    public bool CellAt(int index)
    {
        var x = index % Width;
        var y = index / Width;
        return _array.GetCell(x, y);
    }

    public bool CellAt(int x, int y)
    {
        return _array.GetCell(x, y);
    }

    public void SetCellAt(int index, bool value)
    {
        var x = index % Width;
        var y = index / Width;

        _array.SetCell(x, y, value);
    }

    public void SetCellAt(int x, int y, bool value)
    {
        _array.SetCell(x, y, value);
    }
}
