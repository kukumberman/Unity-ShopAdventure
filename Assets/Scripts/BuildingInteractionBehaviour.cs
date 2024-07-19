using System;
using UnityEngine;

public sealed class BuildingInteractionBehaviour : MonoBehaviour
{
    public event Action OnLevelCompleted;
    public event Action OnSelected;

    [SerializeField]
    private float _verticalOffset = 1;

    [SerializeField]
    private float _lerpFactor = 1;

    [SerializeField]
    private LayerMask _boxCastLayerMask;

    [SerializeField]
    private InventoryViewWorldSpace _inventoryView;

    [SerializeField]
    private MeshCollider _floorMeshCollider;

    [SerializeField]
    private MeshCollider _tileContourMeshCollider;

    private BuildingObjectBehaviour _currentBuilding;
    private BuildingObjectBehaviour _draggedBuilding;

    private Ray _ray;

    private Vector3 _planePosition;
    private Plane _plane;
    private Vector3 _planeRaycastPoint;

    private Vector2Int _mouseGridPosition;
    private Vector2Int _previousMouseGridPosition;

    private Vector2Int _shapeTopLeftGridPosition;

    private Vector3 _targetPosition;

    private ReactiveValue<bool> _isPlacementAllowed = new(false);
    private ReactiveValue<bool> _mouseInsidePolygon = new(false);

    private Collider[] _collidersBuffer = new Collider[5];

    private bool _restartAllowed;

    private AudioManager _audioManager;

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (_draggedBuilding != null)
        {
            var color = _isPlacementAllowed.Value ? Color.green : Color.red;
            Gizmos.color = color;

            DrawBuilding(_draggedBuilding);
        }
    }

    private void DrawBuilding(BuildingObjectBehaviour bulding)
    {
        var origin = bulding.WorldPosition;
        var size = Vector3.one * _inventoryView.CellSize;

        var shape = bulding.StaticItem.GetRotatedShape(bulding.RotationIndex);

        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                if (!shape.CellAt(x, y))
                {
                    continue;
                }

                var position = bulding.GridToLocal(bulding.RotationIndex, x, y);

                Gizmos.DrawWireCube(origin + position, size);
            }
        }
    }
#endif

    private void OnEnable()
    {
        _isPlacementAllowed.OnChanged += IsPlacementAllowed_OnChanged;
        _mouseInsidePolygon.OnChanged += MouseInsidePolygon_OnChanged;
    }

    private void OnDisable()
    {
        _isPlacementAllowed.OnChanged -= IsPlacementAllowed_OnChanged;
        _mouseInsidePolygon.OnChanged -= MouseInsidePolygon_OnChanged;

        _draggedBuilding = null;
    }

    private void Start()
    {
        _audioManager = FindObjectOfType<AudioManager>();
        _planePosition = new Vector3(0, 0, 0);
        _plane = new Plane(Vector3.up, _planePosition);
    }

    private void Update()
    {
        _ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (_plane.Raycast(_ray, out var distance))
        {
            _planeRaycastPoint = _ray.GetPoint(distance);
        }

        if (_draggedBuilding == null)
        {
            HandleInteraction();
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Mouse1))
            {
                _draggedBuilding.RotationIndex += 1;
                _draggedBuilding.UpdateRotation(true);
                PlaySound("building-object-rotated");
            }

            HandleMouseMovement();

            _draggedBuilding.WorldPosition = Vector3.Lerp(
                _draggedBuilding.WorldPosition,
                _targetPosition,
                _lerpFactor * 50 * Time.deltaTime
            );
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            HandleMouseClick();
        }
    }

    private void IsPlacementAllowed_OnChanged(bool value)
    {
        //Debug.Log($"todo: change highlight color of building for state ({value})");
        _draggedBuilding.HighlightBody(!value);
    }

    private void MouseInsidePolygon_OnChanged(bool value)
    {
        if (value)
        {
            var position = GetSnappedPositionXZ(_mouseGridPosition);
            position.y = GetVerticalPositionY(false);
            _targetPosition = position;
        }
    }

    private void HandleInteraction()
    {
        if (Physics.Raycast(_ray, out var hit))
        {
            var building = hit.collider.gameObject.GetComponentInParent<BuildingObjectBehaviour>();

            if (building != null)
            {
                SetCurrentInteraction(building);
            }
            else
            {
                SetCurrentInteraction(null);
            }
        }
        else
        {
            SetCurrentInteraction(null);
        }
    }

    private void HandleMouseClick()
    {
        if (_draggedBuilding == null && _currentBuilding != null)
        {
            _draggedBuilding = _currentBuilding;

            if (_draggedBuilding.DynamicItemId != null)
            {
                var removed = _inventoryView.Inventory.RemoveItemById(
                    _draggedBuilding.DynamicItemId
                );

                Debug.Assert(removed, "Failed to remove item (this should never happen)");

                _draggedBuilding.DynamicItemId = null;
            }

            OnSelect(_draggedBuilding);

            //Debug.Log("selected");

            _restartAllowed = true;
            OnSelected.SafeInvoke();
        }
        else if (_draggedBuilding != null)
        {
            if (_isPlacementAllowed.Value)
            {
                var added = _inventoryView.Inventory.AddItemAt(
                    _draggedBuilding.StaticItem,
                    _shapeTopLeftGridPosition.x,
                    _shapeTopLeftGridPosition.y,
                    _draggedBuilding.RotationIndex,
                    out var addedItem
                );

                if (added)
                {
                    _draggedBuilding.DynamicItemId = addedItem.Id;
                }

                var tempBuilding = _draggedBuilding;

                OnDeselect(_draggedBuilding, added);
                _draggedBuilding = null;
                //Debug.Log("deselected");

                if (IsLevelCompleted())
                {
                    tempBuilding.HighlightOutline(false);
                    OnLevelCompleted.SafeInvoke();
                }
            }
        }
    }

    private void HandleMouseMovement()
    {
        var positionChanged = false;

        var position = Vector3.zero;
        position.x = _planeRaycastPoint.x;
        position.z = _planeRaycastPoint.z;

        _mouseGridPosition = _inventoryView.WorldPositionToGrid(position);

        if (_mouseGridPosition != _previousMouseGridPosition)
        {
            _previousMouseGridPosition = _mouseGridPosition;
            positionChanged = true;
        }

        _mouseInsidePolygon.Value = _floorMeshCollider.Raycast(_ray, out var _, 777f);

        if (positionChanged && _mouseInsidePolygon.Value)
        {
            var snappedPosition = GetSnappedPositionXZ(_mouseGridPosition);
            snappedPosition.y = GetVerticalPositionY(false);
            _targetPosition = snappedPosition;
        }
        else if (!_mouseInsidePolygon.Value)
        {
            var worldPosition = position;
            worldPosition.y = GetVerticalPositionY(false);

            _targetPosition = worldPosition;
        }

        _shapeTopLeftGridPosition = _mouseGridPosition - _draggedBuilding.Pivot;

        var canPlace = _inventoryView.Inventory.CanPlaceAt(
            _draggedBuilding.StaticItem,
            _shapeTopLeftGridPosition.x,
            _shapeTopLeftGridPosition.y,
            _draggedBuilding.RotationIndex
        );

        if (_mouseInsidePolygon.Value)
        {
            _isPlacementAllowed.Value = canPlace;
        }
        else
        {
            _isPlacementAllowed.Value = !DoBoxCast(_draggedBuilding, false);
        }
    }

    public Vector3 GetSnappedPositionXZ(Vector2Int gridPosition)
    {
        var cellSize = _inventoryView.CellSize;
        var cellHalfSize = cellSize * 0.5f;

        var snappedPosition = _inventoryView.GridPositionToWorld(gridPosition);

        snappedPosition.x += cellHalfSize;
        snappedPosition.z -= cellHalfSize;

        return snappedPosition;
    }

    public float GetVerticalPositionY(bool grounded)
    {
        if (grounded)
        {
            return _planePosition.y;
        }

        return _planePosition.y + _verticalOffset;
    }

    private void SetCurrentInteraction(BuildingObjectBehaviour building)
    {
        if (_currentBuilding == null && building != null)
        {
            _currentBuilding = building;
            OnEnter(_currentBuilding);
        }
        else if (_currentBuilding != null && building == null)
        {
            OnExit(_currentBuilding);
            _currentBuilding = null;
        }
        else if (_currentBuilding != null && building != null && _currentBuilding != building)
        {
            OnExit(_currentBuilding);
            _currentBuilding = building;
            OnEnter(_currentBuilding);
        }
    }

    private void OnEnter(BuildingObjectBehaviour building)
    {
        building.HighlightOutline(true);
        //Debug.Log($"Enter: {building.name}");
    }

    private void OnExit(BuildingObjectBehaviour building)
    {
        building.HighlightOutline(false);
        //Debug.Log($"Exit: {building.name}");
    }

    private void OnSelect(BuildingObjectBehaviour building)
    {
        var gridPosition = _inventoryView.WorldPositionToGrid(building.WorldPosition);

        _mouseGridPosition = gridPosition;
        _previousMouseGridPosition = gridPosition;

        var snappedPosition = GetSnappedPositionXZ(_mouseGridPosition);
        snappedPosition.y = GetVerticalPositionY(false);

        _targetPosition = snappedPosition;

        PlaySound("building-object-selected");
    }

    private void OnDeselect(BuildingObjectBehaviour building, bool insideInventory)
    {
        var position = insideInventory
            ? GetSnappedPositionXZ(_mouseGridPosition)
            : _planeRaycastPoint;

        position.y = GetVerticalPositionY(true);

        building.TweenSnapPosition(position);

        _mouseGridPosition = Vector2Int.zero;
        _previousMouseGridPosition = Vector2Int.zero;

        _mouseInsidePolygon.SetValueWithoutNotify(false);

        PlaySound("building-object-deselected");
    }

    private bool BoxCastObstacleIntersection(
        Vector3 position,
        BuildingObjectBehaviour buildingToIgnore,
        bool includeFloor
    )
    {
        var halfExtents = _inventoryView.CellSize * 0.5f * Vector3.one;

        //var mask = ~(1 << BuildingObjectBehaviour.ColliderLayer);
        var amount = Physics.OverlapBoxNonAlloc(
            position,
            halfExtents,
            _collidersBuffer,
            Quaternion.identity,
            _boxCastLayerMask
        );

        for (int i = 0; i < amount; i++)
        {
            var collider = _collidersBuffer[i];

            var building = collider.GetComponentInParent<BuildingObjectBehaviour>();

            if (building == buildingToIgnore)
            {
                continue;
            }
            else if (building != null)
            {
                return true;
            }

            if (collider == _tileContourMeshCollider)
            {
                return true;
            }
            else if (collider == _floorMeshCollider && includeFloor)
            {
                return true;
            }
        }

        return false;
    }

    public bool DoBoxCast(BuildingObjectBehaviour building, bool includeFloor)
    {
        for (int i = 0; i < _collidersBuffer.Length; i++)
        {
            _collidersBuffer[i] = null;
        }

        var origin = building.WorldPosition;

        var shape = building.StaticItem.GetRotatedShape(building.RotationIndex);

        for (int y = 0; y < shape.Height; y++)
        {
            for (int x = 0; x < shape.Width; x++)
            {
                if (!shape.CellAt(x, y))
                {
                    continue;
                }

                var position = building.GridToLocal(building.RotationIndex, x, y);

                var hasBoxCast = BoxCastObstacleIntersection(
                    origin + position,
                    building,
                    includeFloor
                );

                if (hasBoxCast)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool Restart()
    {
        Debug.Assert(_draggedBuilding == null);

        if (!_restartAllowed)
        {
            return false;
        }

        _restartAllowed = false;

        _inventoryView.Inventory.Clear();

        // todo: Dima is lazy to fix
        var buildings = FindObjectsOfType<BuildingObjectBehaviour>();

        foreach (var building in buildings)
        {
            building.RestorePositionAndPotation();
            building.DynamicItemId = null;
        }

        return true;
    }

    public bool IsLevelCompleted()
    {
        // todo: Dima is lazy to fix
        var buildings = FindObjectsOfType<BuildingObjectBehaviour>();

        foreach (var building in buildings)
        {
            if (building.DynamicItemId == null)
            {
                return false;
            }
        }

        if (!_inventoryView.Inventory.IsFull())
        {
            return false;
        }

        return true;
    }

    private void PlaySound(string id)
    {
        if (_audioManager != null)
        {
            _audioManager.PlaySoundAudioClipById(id);
        }
    }
}
