using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = nameof(LevelScriptableObject),
    menuName = "SO/Polyoshapes/Level",
    order = 100
)]
public sealed class LevelScriptableObject : ScriptableObject
{
    [SerializeField]
    private string _id;

    [SerializeField]
    private RawShape _shape;

    [SerializeField]
    private List<InventoryItemScriptableObject> _items;

    [SerializeField]
    private Sprite _sprite;

    public string Id
    {
        get => _id;
        set => _id = value;
    }

    public IShape Shape => _shape;

    public IReadOnlyList<InventoryItemScriptableObject> Items => _items;

    public void CreateFromSprite(Sprite sprite)
    {
        if (_shape == null)
        {
            _shape = new RawShape();
        }

        ShapeUnityUtility.FillShapeFromSprite(sprite, _shape);
    }

    [ContextMenu(nameof(CreateFromSprite))]
    private void CreateFromSprite()
    {
        CreateFromSprite(_sprite);
    }
}
