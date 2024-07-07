using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = nameof(InventoryItemCollectionScriptableObject),
    menuName = "SO/Inventory/InventoryItemCollection",
    order = 50
)]
public sealed class InventoryItemCollectionScriptableObject : ScriptableObject
{
    public List<InventoryItemScriptableObject> Items;

    public void Create()
    {
        for (int i = 0; i < Items.Count; i++)
        {
            var item = Items[i];
            item.CreatedRotatedShapes();
        }
    }

    [ContextMenu(nameof(EditorOnlyAddMeshCollider))]
    private void EditorOnlyAddMeshCollider()
    {
        for (int i = 0; i < Items.Count; i++)
        {
            var item = Items[i];

            if (item.Prefab == null)
            {
                continue;
            }

            var meshFilter = item.Prefab.GetComponentInChildren<MeshFilter>();

            var hasMeshCollider = meshFilter.gameObject.TryGetComponent<MeshCollider>(
                out var meshCollider
            );

            if (!hasMeshCollider)
            {
                meshCollider = meshFilter.gameObject.AddComponent<MeshCollider>();
            }

            meshCollider.convex = false;
            meshCollider.sharedMesh = meshFilter.sharedMesh;
        }
    }

    [ContextMenu(nameof(EditorOnlyDestroyMeshColliders))]
    private void EditorOnlyDestroyMeshColliders()
    {
        for (int i = 0; i < Items.Count; i++)
        {
            var item = Items[i];

            if (item.Prefab == null)
            {
                continue;
            }

            var meshFilter = item.Prefab.GetComponentInChildren<MeshFilter>();

            var colliders = meshFilter.gameObject.GetComponents<MeshCollider>();

            foreach (var collider in colliders)
            {
                DestroyImmediate(collider, true);
            }
        }
    }
}
