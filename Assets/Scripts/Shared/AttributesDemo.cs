using UnityEngine;

public class AttributesDemo : MonoBehaviour
{
    [SerializeField]
    [AssetPreview]
    private Sprite _previewField;

    [SerializeField]
    [SpritePreview]
    private Sprite _spriteValue;

    [SerializeField]
    [SpritePreview]
    private Texture _textureValue;

    [SerializeField]
    [SpritePreview]
    private int _intValue;

    [SerializeField]
    [SpritePreview]
    private GameObject _gameObjectValue;
}
