using UnityEngine;

public sealed class BuildingObjectBehaviour : MonoBehaviour
{
    [SerializeField]
    private Vector2Int _pivot;

    private int _rotationIndex;

    private Vector2Int[] _pivots = new Vector2Int[4];

    public int RotationIndex
    {
        get => _rotationIndex;
        set => _rotationIndex = Inventory.RotationSafeIndex(value);
    }

    public Vector2Int Pivot => _pivots[_rotationIndex];

    public InventoryItemScriptableObject StaticItem { get; set; }

    public string DynamicItemId { get; set; }

    [ContextMenu(nameof(CreatePivots))]
    public void CreatePivots()
    {
        _pivots[0] = _pivot;

        for (int i = 1; i < _pivots.Length; i++)
        {
            var shape = StaticItem.GetRotatedShape(i);

            var inputPivot = _pivots[i - 1];

            var pivot = new Vector2Int(inputPivot.y, inputPivot.x);

            pivot.x = shape.Width - 1 - pivot.x;

            _pivots[i] = pivot;
        }
    }
}
