using UnityEngine;

public sealed class InventoryBehaviourDemo : MonoBehaviour
{
    [SerializeField]
    private InventoryItemCollectionScriptableObject _itemCollection;

    [SerializeField]
    private InventoryView _view;

    [SerializeField]
    private ShapeScriptableObject _shape;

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
        _view.Create(_shape);

        _inventory = new Inventory();
        _inventory.Setup(_shape);

        _view.Bind(_inventory);
    }

    private void Update()
    {
        for (int i = 0; i < _keys.Length; i++)
        {
            if (Input.GetKeyDown(_keys[i]))
            {
                if (i < _itemCollection.Items.Count)
                {
                    var result = _inventory.AddItem(_itemCollection.Items[i]);
                    Debug.Log(result);
                }
            }
        }
    }
}
