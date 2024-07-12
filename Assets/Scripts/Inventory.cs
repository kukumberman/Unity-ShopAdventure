using System;
using System.Collections.Generic;

public sealed class Inventory
{
    public event Action OnCollectionChanged;
    public event Action OnItemAdded;

    private IShape _shape;
    private Grid2D _grid;

    private List<InventoryItem> _items;
    private InventoryItem[] _cells;
    private Dictionary<InventoryItem, int[]> _cellsMap;

    public int Width => _shape.Width;

    public int Height => _shape.Height;

    public List<InventoryItem> Items => _items;

    public void Setup(IShape shape)
    {
        _shape = shape;
        _grid = new Grid2D(Width, Height);

        ClearInternal();
    }

    public void Clear()
    {
        ClearInternal();

        OnCollectionChanged?.Invoke();
    }

    public InventoryItem ItemAt(int x, int y)
    {
        var index = _grid.GridToIndex(x, y);

        if (index >= 0 && index < _cells.Length)
        {
            return _cells[index];
        }

        return null;
    }

    public bool AddItem(InventoryItemScriptableObject staticItem)
    {
        for (int i = 0; i < 4; i++)
        {
            if (AddItemWithRotation(staticItem, i, out var _))
            {
                return true;
            }
        }

        return false;
    }

    public bool AddItemWithRotation(
        InventoryItemScriptableObject staticItem,
        int rotation,
        out InventoryItem addedItem
    )
    {
        addedItem = null;

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (AddItemAt(staticItem, x, y, rotation, out addedItem))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool AddItemAt(
        InventoryItemScriptableObject staticItem,
        int x,
        int y,
        int rotation,
        out InventoryItem addedItem
    )
    {
        addedItem = null;

        rotation = RotationSafeIndex(rotation);

        if (CanPlaceAt(staticItem, x, y, rotation))
        {
            var dynamicItem = new InventoryItem
            {
                Id = Guid.NewGuid().ToString(),
                StaticItem = staticItem,
                X = x,
                Y = y,
                Rotation = rotation,
            };

            _items.Add(dynamicItem);

            var indexes = new int[staticItem.TotalSize];
            PopulateIndexes(dynamicItem, indexes);

            for (int i = 0; i < indexes.Length; i++)
            {
                var index = indexes[i];
                if (index != -1)
                {
                    _cells[index] = dynamicItem;
                }
            }

            _cellsMap.Add(dynamicItem, indexes);

            OnItemAdded?.Invoke();

            OnCollectionChanged?.Invoke();

            addedItem = dynamicItem;

            return true;
        }

        return false;
    }

    public bool CanPlaceAt(InventoryItemScriptableObject staticItem, int x, int y, int rotation)
    {
        rotation = RotationSafeIndex(rotation);

        var shape = staticItem.GetRotatedShape(rotation);

        int count = 0;

        for (int i = 0; i < shape.Height; i++)
        {
            for (int j = 0; j < shape.Width; j++)
            {
                var xx = x + j;
                var yy = y + i;

                if (!_grid.IsInside(xx, yy))
                {
                    continue;
                }

                var index = _grid.GridToIndex(xx, yy);

                if (_cells[index] != null)
                {
                    continue;
                }

                var flag1 = _shape.CellAt(index) == true;
                var flag2 = _shape.CellAt(index) == shape.CellAt(j, i);

                if (flag1 && flag2)
                {
                    count += 1;
                }
            }
        }

        if (count == staticItem.OccupiedSize())
        {
            return true;
        }

        return false;
    }

    public bool RemoveItemById(string id)
    {
        var indexOfDynamicItem = _items.FindIndex(item => item.Id == id);

        if (indexOfDynamicItem == -1)
        {
            return false;
        }

        var dynamicItem = _items[indexOfDynamicItem];

        if (!_cellsMap.Remove(dynamicItem, out var indexes))
        {
            return false;
        }

        for (int i = 0; i < indexes.Length; i++)
        {
            var index = indexes[i];

            if (index != -1)
            {
                _cells[index] = null;
            }
        }

        _items.RemoveAt(indexOfDynamicItem);

        return true;
    }

    private void PopulateIndexes(InventoryItem dynamicItem, int[] array)
    {
        var staticItem = dynamicItem.StaticItem;

        if (staticItem.TotalSize != array.Length)
        {
            throw new ArgumentException();
        }

        var shape = staticItem.GetRotatedShape(dynamicItem.Rotation);

        var counter = 0;

        for (int i = 0; i < shape.Height; i++)
        {
            for (int j = 0; j < shape.Width; j++)
            {
                var xx = dynamicItem.X + j;
                var yy = dynamicItem.Y + i;

                var index = _grid.GridToIndex(xx, yy);

                var flag1 = _shape.CellAt(index) == true;
                var flag2 = _shape.CellAt(index) == shape.CellAt(j, i);

                array[counter++] = flag1 && flag2 ? index : -1;
            }
        }
    }

    private void ClearInternal()
    {
        _items = new List<InventoryItem>();
        _cells = new InventoryItem[Width * Height];
        _cellsMap = new Dictionary<InventoryItem, int[]>();
    }

    public bool IsFull()
    {
        for (int y = 0; y < _shape.Height; y++)
        {
            for (int x = 0; x < _shape.Width; x++)
            {
                if (_shape.CellAt(x, y) && ItemAt(x, y) == null)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public static int RotationSafeIndex(int index)
    {
        const int length = 4;

        index %= length;

        if (index < 0)
        {
            index += length;
        }

        return index;
    }
}
