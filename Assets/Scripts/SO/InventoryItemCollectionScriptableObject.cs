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
}
