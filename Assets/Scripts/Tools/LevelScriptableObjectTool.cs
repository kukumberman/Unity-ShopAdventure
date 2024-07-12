#if UNITY_EDITOR
using System.IO;
using UnityEngine;
using UnityEditor;

public sealed class LevelScriptableObjectTool : MonoBehaviour
{
    [SerializeField]
    private Object _folder;

    [SerializeField]
    private Sprite[] _sprites;

    [ContextMenu(nameof(Log))]
    private void Log()
    {
        // UnityEditor.DefaultAsset
        var folderRelativePath = AssetDatabase.GetAssetPath(_folder);

        foreach (var sprite in _sprites)
        {
            var level = ScriptableObject.CreateInstance<LevelScriptableObject>();
            level.Id = sprite.name;
            level.CreateFromSprite(sprite);

            level.name = string.Format("[LevelScriptableObject] {0}.asset", level.Id);
            var path = Path.Combine(folderRelativePath, level.name);

            AssetDatabase.CreateAsset(level, path);
        }
    }
}
#endif
