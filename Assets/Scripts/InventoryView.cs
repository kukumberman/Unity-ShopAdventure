using UnityEngine;
using UnityEngine.UIElements;

public sealed class InventoryView : MonoBehaviour
{
    [SerializeField]
    private UIDocument _document;

    [SerializeField]
    private int _cellSize;

    [SerializeField]
    private Sprite _cellSprite;

    private Inventory _inventory;

    private VisualElement _cellContentParent;
    private VisualElement _itemsContentParent;

    public void Create(IShape shape)
    {
        var root = new VisualElement();
        root.style.width = new StyleLength(new Length(shape.Width * _cellSize, LengthUnit.Pixel));
        root.style.height = new StyleLength(new Length(shape.Height * _cellSize, LengthUnit.Pixel));

        var styleLengthFull = new StyleLength(new Length(100, LengthUnit.Percent));

        _cellContentParent = new VisualElement();
        _cellContentParent.style.position = Position.Absolute;
        _cellContentParent.style.width = styleLengthFull;
        _cellContentParent.style.height = styleLengthFull;

        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                if (shape.CellAt(x, y))
                {
                    var cell = CreateCell(x, y);
                    _cellContentParent.Add(cell);
                }
            }
        }

        _itemsContentParent = new VisualElement();
        _itemsContentParent.style.position = Position.Absolute;
        _itemsContentParent.style.width = styleLengthFull;
        _itemsContentParent.style.height = styleLengthFull;

        root.Add(_cellContentParent);
        root.Add(_itemsContentParent);
        _document.rootVisualElement.Add(root);
    }

    public void Bind(Inventory inventory)
    {
        Unbind();

        _inventory = inventory;
        _inventory.OnCollectionChanged += Inventory_OnCollectionChanged;
    }

    public void Unbind()
    {
        if (_inventory != null)
        {
            _inventory.OnCollectionChanged -= Inventory_OnCollectionChanged;
            _inventory = null;
        }
    }

    private void Inventory_OnCollectionChanged()
    {
        _itemsContentParent.Clear();

        for (int i = 0; i < _inventory.Items.Count; i++)
        {
            var dynamicItem = _inventory.Items[i];

            var ve = CreateItem(dynamicItem);
            _itemsContentParent.Add(ve);
        }
    }

    private VisualElement CreateCell(int x, int y)
    {
        var ve = new Image();

        ve.style.position = Position.Absolute;
        ve.style.left = x * _cellSize;
        ve.style.top = y * _cellSize;
        ve.style.width = new StyleLength(new Length(_cellSize, LengthUnit.Pixel));
        ve.style.height = new StyleLength(new Length(_cellSize, LengthUnit.Pixel));

        ve.style.backgroundColor = new StyleColor(Color.clear);
        ve.style.backgroundImage = new StyleBackground(_cellSprite);

        return ve;
    }

    private VisualElement CreateItem(InventoryItem dynamicItem)
    {
        var staticItem = dynamicItem.StaticItem;

        var ve = new Image();

        ve.style.position = Position.Absolute;

        var angle = dynamicItem.Rotation * 90f;
        ve.style.rotate = new StyleRotate(new Rotate(new Angle(angle, AngleUnit.Degree)));

        float left = dynamicItem.X * _cellSize;
        float top = dynamicItem.Y * _cellSize;

        var isRotated = dynamicItem.Rotation % 2 == 1;
        var differentSize = staticItem.Width != staticItem.Height;

        var requiredOffset = isRotated && differentSize;

        if (requiredOffset)
        {
            var halfCellSize = _cellSize * 0.5f;

            left -= halfCellSize;
            top += halfCellSize;
        }

        ve.style.left = left;
        ve.style.top = top;

        ve.style.width = new StyleLength(
            new Length(staticItem.Width * _cellSize, LengthUnit.Pixel)
        );
        ve.style.height = new StyleLength(
            new Length(staticItem.Height * _cellSize, LengthUnit.Pixel)
        );

        ve.style.backgroundColor = new StyleColor(Color.clear);
        ve.style.backgroundImage = new StyleBackground(staticItem.Sprite);

        return ve;
    }
}
