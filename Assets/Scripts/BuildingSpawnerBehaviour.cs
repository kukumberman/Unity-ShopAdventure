using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class BuildingSpawnerBehaviour : MonoBehaviour
{
    [SerializeField]
    private InventoryViewWorldSpace _inventoryView;

    [SerializeField]
    private BuildingInteractionBehaviour _interaction;

    [SerializeField]
    private Transform _parent;

    [SerializeField]
    private float _radius = 10;

    [SerializeField]
    private Phyllotaxis _phyllotaxis;

    [Header("Gizmos")]
    [SerializeField]
    private bool _drawPhyllotaxisGizmos;

    [SerializeField]
    private int _gizmoCount;

    [SerializeField]
    private float _gizmoSphereRadius;

    [SerializeField]
    private Color _gizmoSphereColor;

    [Header("Visual")]
    [SerializeField]
    private Material[] _materials;

    private List<BuildingObjectBehaviour> _buildings = new();

    private void OnDrawGizmosSelected()
    {
        if (_drawPhyllotaxisGizmos)
        {
            DrawPhyllotaxisGizmos();
        }

#if UNITY_EDITOR
        for (int i = 0; i < _buildings.Count; i++)
        {
            var building = _buildings[i];

            var text = building.StaticItem.name;
            UnityEditor.Handles.Label(building.WorldPosition, text, GUI.skin.box);
        }
#endif
    }

    private void DrawPhyllotaxisGizmos()
    {
        var speed = 3;
        var ts = new TimeSpan(DateTime.Now.Ticks);
        var indexOverTime = (int)(ts.TotalSeconds * speed % _gizmoCount);

        Gizmos.color = _gizmoSphereColor;

        for (int i = 0; i < _gizmoCount; i++)
        {
            Gizmos.DrawWireSphere(GetPhyllotaxisPosition(i), _gizmoSphereRadius);
        }

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(GetPhyllotaxisPosition(indexOverTime), _gizmoSphereRadius * 2);
    }

    private Vector3 GetPhyllotaxisPosition(int index)
    {
        var position2d = _phyllotaxis.Calculate(index);
        var position = new Vector3(position2d.x, 0, position2d.y);
        position += transform.position;
        return position;
    }

    public void Clear()
    {
        for (int i = _buildings.Count - 1; i >= 0; i--)
        {
            Destroy(_buildings[i].gameObject);
        }

        _buildings.Clear();
    }

    public void RandomizeBuildings()
    {
        var length = _buildings.Count / 3;

        var inventory = _inventoryView.Inventory;

        for (int i = 0; i < length; i++)
        {
            var building = _buildings[i];

            if (
                inventory.AddItemWithRotation(
                    building.StaticItem,
                    building.RotationIndex,
                    out var addedItem
                )
            )
            {
                var gridX = addedItem.X + building.Pivot.x;
                var gridY = addedItem.Y + building.Pivot.y;

                var gridPosition = new Vector2Int(gridX, gridY);
                var snappedPosition = _interaction.GetSnappedPositionXZ(gridPosition);
                snappedPosition.y = _interaction.GetVerticalPositionY(true);

                building.WorldPosition = snappedPosition;
            }
        }
    }

    public void SpawnFromLevel(LevelScriptableObject level)
    {
        BuildingObjectBehaviour.CellSize = _inventoryView.CellSize;

        if (level.Items.Count == 0)
        {
            Debug.LogWarning($"<b>{level.name}</b> do not contain any item");

            return;
        }

        var j = 0;

        for (int i = 0; i < level.Items.Count; i++)
        {
            var building = CreateBuildingFromStaticItem(level.Items[i]);
            building.RotationIndex = i % 4;
            building.UpdateRotation(false);

            while (true)
            {
                var position = GetPhyllotaxisPosition(j++);
                var gridPosition = _inventoryView.WorldPositionToGrid(position);
                position = _interaction.GetSnappedPositionXZ(gridPosition);
                position.y = _interaction.GetVerticalPositionY(true);
                building.WorldPosition = position;

                if (!_interaction.DoBoxCast(building, true))
                {
                    building.CachePositionAndRotation();
                    break;
                }
            }
        }

        UpdateMaterial();
    }

    public void Spawn(InventoryItemCollectionScriptableObject itemCollection)
    {
        BuildingObjectBehaviour.CellSize = _inventoryView.CellSize;

        var length = itemCollection.Items.Count;

        var angleStep = 360f / length;

        for (int i = 0; i < length; i++)
        {
            var angleRad = i * angleStep * Mathf.Deg2Rad;

            var position = Vector3.zero;
            position.x = Mathf.Cos(angleRad) * _radius;
            position.z = Mathf.Sin(angleRad) * _radius;

            var building = CreateBuildingFromStaticItem(itemCollection.Items[i]);
            building.WorldPosition = position;
            building.CachePositionAndRotation();
        }

        UpdateMaterial();
    }

    private BuildingObjectBehaviour CreateBuildingFromStaticItem(
        InventoryItemScriptableObject staticItem
    )
    {
        var instance = Instantiate(staticItem.Prefab, _parent);

        var building = instance.GetComponent<BuildingObjectBehaviour>();
        building.StaticItem = staticItem;
        building.DynamicItemId = null;
        building.CreatePivots();
        building.CreateColliders();

        _buildings.Add(building);

        return building;
    }

    private void UpdateMaterial()
    {
        if (_materials.Length == 0)
        {
            return;
        }

        for (int i = 0; i < _buildings.Count; i++)
        {
            var j = i % _materials.Length;

            var meshRenderer = _buildings[i].GetComponentInChildren<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.material = _materials[j];
            }
        }
    }
}

[Serializable]
public sealed class Phyllotaxis
{
    public float Angle;
    public float Scale;

    public Vector2 Calculate(int index)
    {
        // https://www.youtube.com/watch?v=YCFt0L5KNWE
        // https://www.youtube.com/watch?v=KWoJgHFYWxY

        var angle = index * Angle * Mathf.Deg2Rad;
        var radius = Scale * Mathf.Sqrt(index);

        var position = Vector2.zero;
        position.x = Mathf.Cos(angle) * radius;
        position.y = Mathf.Sin(angle) * radius;

        return position;
    }
}
