using UnityEngine;

public sealed class InventoryBehaviourDemo : MonoBehaviour
{
    [SerializeField]
    private InventoryItemCollectionScriptableObject _itemCollection;

    [SerializeField]
    private InventoryViewBase _view;

    [SerializeField]
    private BuildingSpawnerBehaviour _buildingSpawner;

    [SerializeField]
    private bool _createOnStart;

    [Header("Shape Priority")]
    [SerializeField]
    private LevelScriptableObject _level;

    [AssetPreview]
    [SerializeField]
    private Sprite _shapeSprite;

    [SerializeField]
    private ShapeScriptableObject _shape;

    [Header("Debug")]
    [SerializeField]
    [Range(0, 3)]
    private int _rotationIndex;

    [SerializeField]
    private bool _drawGui;

    private IShape _runtimeShape;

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
        if (_createOnStart)
        {
            Create();
        }
    }

    public void Create()
    {
        if (_level != null)
        {
            _runtimeShape = _level.Shape;
        }
        else
        {
            if (_shapeSprite != null)
            {
                var shape = ScriptableObject.CreateInstance<ShapeScriptableObject>();
                shape.CreateFromSprite(_shapeSprite);

                _runtimeShape = shape;
            }
            else
            {
                _runtimeShape = _shape;
            }
        }

        _itemCollection.Create();

        _inventory = new Inventory();
        _inventory.Setup(_runtimeShape);

        _view.Bind(_inventory);

        _view.Create(_runtimeShape);

        _buildingSpawner.Clear();

        if (_level != null)
        {
            _buildingSpawner.SpawnFromLevel(_level);
        }
        else
        {
            _buildingSpawner.Spawn(_itemCollection);
        }
    }

    public void Clear()
    {
        _buildingSpawner.Clear();
    }

    public void RandomizeInventory()
    {
        _buildingSpawner.RandomizeBuildings();
    }

    public void SetLevel(LevelScriptableObject level)
    {
        _level = level;
    }

#if UNITY_EDITOR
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
                        _rotationIndex,
                        out var _
                    );
                    Debug.Log(result);
                }
            }
        }
    }

    private GUILayoutOption[] _buttonOptions = new GUILayoutOption[]
    {
        GUILayout.Width(100),
        GUILayout.Height(50),
    };

    private void OnGUI()
    {
        if (!_drawGui)
        {
            return;
        }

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
                _inventory.AddItemWithRotation(item, _rotationIndex, out var _);
            }
        }
    }
#endif
}
