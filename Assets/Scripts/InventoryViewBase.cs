using UnityEngine;

public abstract class InventoryViewBase : MonoBehaviour
{
    protected Inventory _inventory;

    public abstract void Create(IShape shape);

    protected abstract void Inventory_OnCollectionChanged();

    public void Bind(Inventory inventory)
    {
        Unbind();

        _inventory = inventory;
        _inventory.OnCollectionChanged += Inventory_OnCollectionChanged;
    }

    public void Unbind()
    {
        if (_inventory != null)
        {
            _inventory.OnCollectionChanged -= Inventory_OnCollectionChanged;
            _inventory = null;
        }
    }
}
