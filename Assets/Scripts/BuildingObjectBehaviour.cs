using UnityEngine;
using PrimeTween;

public sealed class BuildingObjectBehaviour : MonoBehaviour
{
    [SerializeField]
    private Vector2Int _pivot;

    private int _rotationIndex;

    private Vector2Int[] _pivots = new Vector2Int[4];

    private Transform _origin;

    private Tween _tweenRotate;
    private Tween _tweenPosition;

    public Vector3 WorldPosition => _origin.position;

    public int RotationIndex
    {
        get => _rotationIndex;
        set => _rotationIndex = Inventory.RotationSafeIndex(value);
    }

    public Vector2Int Pivot => _pivots[_rotationIndex];

    public InventoryItemScriptableObject StaticItem { get; set; }

    public string DynamicItemId { get; set; }

    private void Awake()
    {
        _origin = transform;
    }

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

    public void TweenRotate()
    {
        var angle = _rotationIndex * 90f;
        var quat = Quaternion.AngleAxis(angle, Vector3.up);

        if (_tweenRotate.isAlive)
        {
            _tweenRotate.Stop();
        }

        _tweenRotate = Tween.Rotation(
            _origin,
            quat,
            TweenConfigurationBehaviour.Singleton.TweenRotationAngle
        );
    }

    public void TweenSnapPosition(Vector3 worldPosition)
    {
        if (_tweenPosition.isAlive)
        {
            _tweenPosition.Stop();
        }

        _tweenPosition = Tween.Position(
            _origin,
            worldPosition,
            TweenConfigurationBehaviour.Singleton.TweenPositionSnap
        );
    }
}
