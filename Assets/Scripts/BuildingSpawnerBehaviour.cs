using UnityEngine;

public sealed class BuildingSpawnerBehaviour : MonoBehaviour
{
    [SerializeField]
    private InventoryViewWorldSpace _inventoryView;

    [SerializeField]
    private float _radius = 10;

    public void Spawn(InventoryItemCollectionScriptableObject itemCollection)
    {
        Debug.Log("todo: spawn from level and use phyllotaxis for position");

        BuildingObjectBehaviour.CellSize = _inventoryView.CellSize;

        var parent = transform;

        var length = itemCollection.Items.Count;

        var angleStep = 360f / length;

        for (int i = 0; i < length; i++)
        {
            var angleRad = i * angleStep * Mathf.Deg2Rad;

            var position = Vector3.zero;
            position.x = Mathf.Cos(angleRad) * _radius;
            position.z = Mathf.Sin(angleRad) * _radius;

            var staticItem = itemCollection.Items[i];

            var instance = Instantiate(staticItem.Prefab, parent);

            instance.transform.position = position;

            var building = instance.GetComponent<BuildingObjectBehaviour>();
            building.StaticItem = itemCollection.Items[i];
            building.DynamicItemId = null;
            building.CreatePivots();
        }
    }
}
