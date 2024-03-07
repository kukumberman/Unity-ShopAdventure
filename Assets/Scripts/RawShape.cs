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
}
