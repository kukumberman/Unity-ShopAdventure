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
}
