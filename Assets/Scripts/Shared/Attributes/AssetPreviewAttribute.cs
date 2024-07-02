using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public sealed class AssetPreviewAttribute : PropertyAttribute
{
    public const int DefaultHeight = 64;

    public readonly int Height;

    public AssetPreviewAttribute()
    {
        Height = DefaultHeight;
    }

    public AssetPreviewAttribute(int height)
    {
        Height = height;
    }
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(AssetPreviewAttribute))]
public sealed class AssetPreviewPropertyDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var baseHeight = base.GetPropertyHeight(property, label);

        if (property.propertyType == SerializedPropertyType.ObjectReference)
        {
            var previewTexture = GetAssetPreview(property);

            if (previewTexture != null)
            {
                return baseHeight + GetAssetPreviewSize(property).y;
            }
        }

        return baseHeight;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.ObjectReference)
        {
            EditorGUI.PropertyField(position, property, label);

            return;
        }

        var propertyRect = new Rect()
        {
            x = position.x,
            y = position.y,
            width = position.width,
            height = EditorGUIUtility.singleLineHeight,
        };

        EditorGUI.PropertyField(propertyRect, property, label);

        var previewTexture = GetAssetPreview(property);

        if (previewTexture != null)
        {
            var prefixOffset = EditorGUIUtility.labelWidth + 2f;

            var previewSize = GetAssetPreviewSize(property);

            var previewRect = new Rect()
            {
                x = position.x + prefixOffset,
                y = position.y + EditorGUIUtility.singleLineHeight,
                width = previewSize.x,
                height = previewSize.y,
            };

            GUI.DrawTexture(previewRect, previewTexture);
        }
    }

    private Texture2D GetAssetPreview(SerializedProperty property)
    {
        if (property.propertyType != SerializedPropertyType.ObjectReference)
        {
            return null;
        }

        if (property.objectReferenceValue == null)
        {
            return null;
        }

        var previewTexture = AssetPreview.GetAssetPreview(property.objectReferenceValue);
        return previewTexture;
    }

    private Vector2 GetAssetPreviewSize(SerializedProperty property)
    {
        var previewTexture = GetAssetPreview(property);

        if (previewTexture == null)
        {
            return Vector2.zero;
        }

        int height = (attribute as AssetPreviewAttribute).Height;

        var aspect = (float)previewTexture.width / previewTexture.height;

        var width = aspect * height;

        return new Vector2(width, height);
    }
}
#endif
