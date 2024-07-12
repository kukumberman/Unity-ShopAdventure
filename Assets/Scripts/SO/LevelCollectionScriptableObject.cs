using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = nameof(LevelCollectionScriptableObject),
    menuName = "SO/Polyoshapes/LevelCollection",
    order = 50
)]
public sealed class LevelCollectionScriptableObject : ScriptableObject
{
    public List<LevelScriptableObject> Items;
}
