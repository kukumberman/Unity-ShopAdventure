using UnityEngine;

public sealed class BuildingSpawnerBehaviour : MonoBehaviour
{
    public void Spawn(InventoryItemCollectionScriptableObject itemCollection)
    {
        Debug.Log("todo: spawn from level and use phyllotaxis for position");

        var parent = transform;

        var radius = 10;

        var length = itemCollection.Items.Count;

        var angleStep = 360f / length;

        for (int i = 0; i < length; i++)
        {
            var angleRad = i * angleStep * Mathf.Deg2Rad;

            var position = Vector3.zero;
            position.x = Mathf.Cos(angleRad) * radius;
            position.z = Mathf.Sin(angleRad) * radius;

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
