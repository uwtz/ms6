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
}
