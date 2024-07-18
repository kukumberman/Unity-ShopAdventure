using UnityEngine;
using PrimeTween;

public sealed class BuildingObjectBehaviour : MonoBehaviour
{
    public static int ColliderLayer = 4;
    public static int LayerScreenSpaceOutline = 7;

    public static float CellSize;

    [SerializeField]
    private Vector2Int _pivot;

    private int _rotationIndex;

    private Vector2Int[] _pivots = new Vector2Int[4];

    private GridPlacement _gridPlacement = new GridPlacement();

    private Transform _origin;

    private Tween _tweenRotate;
    private Tween _tweenPosition;

    private int _cachedRotationIndex;
    private Vector3 _cachedPosition;

    private MeshRenderer _meshRenderer;
    private MaterialPropertyBlock _materialPropertyBlock;

    public Vector3 WorldPosition
    {
        get => _origin.position;
        set => _origin.position = value;
    }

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
        _meshRenderer = GetComponentInChildren<MeshRenderer>();
        _materialPropertyBlock = new MaterialPropertyBlock();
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

    public void CreateColliders()
    {
        var shape = StaticItem.GetRotatedShape(0);

        _gridPlacement.Pivot = new Vector2(0f, 0f);
        _gridPlacement.ChunkSize = CellSize;
        _gridPlacement.Spacing = 0;

        var size = new Vector3(CellSize, CellSize, CellSize);

        var container = new GameObject();
        container.layer = ColliderLayer;

        var count = 0;

        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                if (!shape.CellAt(x, y))
                {
                    continue;
                }

                var collider = container.AddComponent<BoxCollider>();
                collider.center = GridToLocal(0, x, y);
                collider.size = size;

                count += 1;
            }
        }

        container.name = $"Colliders ({count})";

        container.transform.SetParent(_origin, false);
    }

    public void UpdateRotation(bool useTween)
    {
        var angle = _rotationIndex * 90f;
        var quat = Quaternion.AngleAxis(angle, Vector3.up);

        if (!useTween)
        {
            _origin.rotation = quat;

            return;
        }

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

    public Vector3 GridToLocal(int rotationIndex, int x, int y)
    {
        var shape = StaticItem.GetRotatedShape(rotationIndex);
        var pivot = _pivots[rotationIndex];

        _gridPlacement.GridSize = new Vector2Int(shape.Width, shape.Height);
        _gridPlacement.Pivot = new Vector2(0f, 0f);
        _gridPlacement.ChunkSize = CellSize;
        _gridPlacement.Spacing = 0;

        var halfCellSize = CellSize * 0.5f;

        var gridY = y;
        gridY = shape.Height - 1 - gridY;

        var position2d = _gridPlacement.GetPosition(x, gridY);
        var position = new Vector3(position2d.x, 0f + halfCellSize, position2d.y);

        var pivotY = shape.Height - 1 - pivot.y;

        position.x -= halfCellSize + CellSize * pivot.x;
        position.z -= halfCellSize + CellSize * pivotY;

        return position;
    }

    public void CachePositionAndRotation()
    {
        _cachedRotationIndex = RotationIndex;
        _cachedPosition = WorldPosition;
    }

    public void RestorePositionAndPotation()
    {
        if (RotationIndex != _cachedRotationIndex)
        {
            RotationIndex = _cachedRotationIndex;
            UpdateRotation(true);
        }

        if (WorldPosition != _cachedPosition)
        {
            TweenSnapPosition(_cachedPosition);
        }
    }

    public void HighlightBody(bool active)
    {
        _materialPropertyBlock.SetColor("_TintColor", active ? Color.red : Color.white);
        _meshRenderer.SetPropertyBlock(_materialPropertyBlock);
    }

    public void HighlightOutline(bool active)
    {
        _meshRenderer.gameObject.layer = active ? LayerScreenSpaceOutline : 0;
    }
}
