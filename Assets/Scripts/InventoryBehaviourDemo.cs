using UnityEngine;

public sealed class InventoryBehaviourDemo : MonoBehaviour
{
    [SerializeField]
    private InventoryItemCollectionScriptableObject _itemCollection;

    [SerializeField]
    private InventoryViewBase _view;

    [SerializeField]
    private ShapeScriptableObject _shape;

    [AssetPreview]
    [SerializeField]
    private Sprite _shapeSprite;

    [SerializeField]
    private BuildingSpawnerBehaviour _buildingSpawner;

    [SerializeField]
    [Range(0, 3)]
    private int _rotationIndex;

    private Inventory _inventory;

    private KeyCode[] _keys = new KeyCode[]
    {
        KeyCode.Alpha1,
        KeyCode.Alpha2,
        KeyCode.Alpha3,
        KeyCode.Alpha4
    };

    private void Start()
    {
        if (_shapeSprite != null)
        {
            _shape = ScriptableObject.CreateInstance<ShapeScriptableObject>();
            _shape.CreateFromSprite(_shapeSprite);
        }

        _itemCollection.Create();

        _inventory = new Inventory();
        _inventory.Setup(_shape);

        _view.Bind(_inventory);

        _view.Create(_shape);

        _buildingSpawner.Spawn(_itemCollection);
    }

    private void Update()
    {
        for (int i = 0; i < _keys.Length; i++)
        {
            if (Input.GetKeyDown(_keys[i]))
            {
                if (i < _itemCollection.Items.Count)
                {
                    var result = _inventory.AddItemWithRotation(
                        _itemCollection.Items[i],
                        _rotationIndex
                    );
                    Debug.Log(result);
                }
            }
        }
    }

#if UNITY_EDITOR
    private GUILayoutOption[] _buttonOptions = new GUILayoutOption[]
    {
        GUILayout.Width(100),
        GUILayout.Height(50),
    };

    private void OnGUI()
    {
        _rotationIndex = UnityEditor.EditorGUILayout.IntSlider(_rotationIndex, 0, 3);

        if (GUILayout.Button("Clear", _buttonOptions))
        {
            _inventory.Clear();
        }

        for (int i = 0; i < _itemCollection.Items.Count; i++)
        {
            var item = _itemCollection.Items[i];

            if (GUILayout.Button($"{i}", _buttonOptions))
            {
                _inventory.AddItemWithRotation(item, _rotationIndex);
            }
        }
    }
#endif
}
