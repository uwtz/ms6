using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public int width = 9;
    public int height = 15;
    [HideInInspector] public InventoryGrid inventoryGrid;
    [HideInInspector] public Action OnInventoryChanged;

    protected virtual void Awake()
    {
        inventoryGrid = new InventoryGrid(width, height);
    }

    // return true if gemData was added to inventory successfully
    public bool TryAddItemData(Item item)
    {
        Debug.Log($"Try add item data of type {item.GetType().Name}");
        if (!inventoryGrid.TryFindFreeSpot(item, out int x, out int y))
        {
            return false;
        }

        inventoryGrid.Place(item, x, y);
        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool TryAddItemData(Item item, int x, int y)
    {
        Debug.Log("not implemented");
        return false;
    }
}
