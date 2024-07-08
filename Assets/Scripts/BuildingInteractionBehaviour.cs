using UnityEngine;

public sealed class BuildingInteractionBehaviour : MonoBehaviour
{
    [SerializeField]
    private float _verticalOffset = 1;

    [SerializeField]
    private InventoryViewWorldSpace _inventoryView;

    private BuildingObjectBehaviour _currentBuilding;
    private BuildingObjectBehaviour _draggedBuilding;

    private Vector3 _planePosition;
    private Plane _plane;
    private Vector3 _planeRaycastPoint;

    private Vector2Int _mouseGridPosition;
    private Vector2Int _previousMouseGridPosition;

    private Vector2Int _shapeTopLeftGridPosition;

    private bool _canPlace;

    private void Start()
    {
        _planePosition = new Vector3(0, 0, 0);
        _plane = new Plane(Vector3.up, _planePosition);
    }

    private void Update()
    {
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (_plane.Raycast(ray, out var distance))
        {
            _planeRaycastPoint = ray.GetPoint(distance);
        }

        if (_draggedBuilding == null)
        {
            HandleInteraction(ray);
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Mouse1))
            {
                _draggedBuilding.RotationIndex += 1;
                _draggedBuilding.TweenRotate();
            }

            HandleMouseMovement();
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            HandleMouseClick();
        }
    }

    private void HandleInteraction(Ray ray)
    {
        if (Physics.Raycast(ray, out var hit))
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

            Debug.Log("selected");
        }
        else if (_draggedBuilding != null)
        {
            if (_canPlace)
            {
                var placed = _inventoryView.Inventory.AddItemAt(
                    _draggedBuilding.StaticItem,
                    _shapeTopLeftGridPosition.x,
                    _shapeTopLeftGridPosition.y,
                    _draggedBuilding.RotationIndex,
                    out var addedItem
                );

                Debug.Assert(placed, "Failed to place item (this should never happen)");

                _draggedBuilding.DynamicItemId = addedItem.Id;

                OnDeselect(_draggedBuilding);

                _draggedBuilding = null;

                Debug.Log("deselected");
            }
            else
            {
                Debug.Log(
                    "todo: deselect when outside of floor polygon or cannot place over existing building"
                );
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

        if (positionChanged)
        {
            var snappedPosition = GetSnappedPositionXZ(_mouseGridPosition);
            snappedPosition.y = _planePosition.y + _verticalOffset;
            _draggedBuilding.TweenSnapPosition(snappedPosition);
        }

        _shapeTopLeftGridPosition = _mouseGridPosition - _draggedBuilding.Pivot;

        _canPlace = _inventoryView.Inventory.CanPlaceAt(
            _draggedBuilding.StaticItem,
            _shapeTopLeftGridPosition.x,
            _shapeTopLeftGridPosition.y,
            _draggedBuilding.RotationIndex
        );
    }

    private Vector3 GetSnappedPositionXZ(Vector2Int gridPosition)
    {
        var cellSize = _inventoryView.CellSize;
        var cellHalfSize = cellSize * 0.5f;

        var snappedPosition = _inventoryView.GridPositionToWorld(gridPosition);

        snappedPosition.x += cellHalfSize;
        snappedPosition.z -= cellHalfSize;

        return snappedPosition;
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
        Debug.Log($"Enter: {building.name}");
    }

    private void OnExit(BuildingObjectBehaviour building)
    {
        Debug.Log($"Exit: {building.name}");
    }

    private void OnSelect(BuildingObjectBehaviour building)
    {
        var gridPosition = _inventoryView.WorldPositionToGrid(building.WorldPosition);

        _mouseGridPosition = gridPosition;
        _previousMouseGridPosition = gridPosition;

        var snappedPosition = GetSnappedPositionXZ(_mouseGridPosition);
        snappedPosition.y = _planePosition.y + _verticalOffset;

        building.TweenSnapPosition(snappedPosition);
    }

    private void OnDeselect(BuildingObjectBehaviour building)
    {
        var snappedPosition = GetSnappedPositionXZ(_mouseGridPosition);
        snappedPosition.y = _planePosition.y;

        building.TweenSnapPosition(snappedPosition);

        _mouseGridPosition = Vector2Int.zero;
        _previousMouseGridPosition = Vector2Int.zero;
    }
}
