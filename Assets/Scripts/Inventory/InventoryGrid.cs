using System;
using System.Collections.Generic;
using UnityEngine;

public enum ItemPlacementResult
{
    Failed,
    Placed,
    Swapped,
    Stacked,
    PartiallyStacked
}

/*
 * a 2d grid that stores ItemDatas
 * each ItemData takes up an W x H space on the grid
 * each ItemData is stored in a PlacedItem instance
 *
 * x=0 y=0 is at top left
 *
 * PlacedItem: stores a ItemData and the top left position of the item in the grid
 *
 *
 *
 *
 * !!! (I think) PlacedItem should ONLY be used internally by InventoryGrid
 */

 [Serializable]
public class InventoryGrid
{
    public int width;
    public int height;
    private readonly PlacedItem[,] grid;
    private List<PlacedItem> placedItems = new();

    public InventoryGrid(int width, int height)
    {
        this.width = width;
        this.height = height;
        grid = new PlacedItem[width, height];
    }

    public Item GetItem(int x, int y)
    {
        return grid[x,y].item;
    }

    public bool CanPlace(Item item, int x, int y)
    {
        return TryGetOverlappingItems(item, x, y, out List<PlacedItem> overlappingItems)
            && overlappingItems.Count == 0;
    }

    public bool IsInBounds(Item item, int x, int y)
    {
        return item != null
            && item.baseItem != null
            && x >= 0
            && y >= 0
            && x + item.baseItem.width <= width
            && y + item.baseItem.height <= height;
    }

    public int GetOverlappingItemCount(Item item, int x, int y)
    {
        return TryGetOverlappingItems(item, x, y, out List<PlacedItem> overlappingItems)
            ? overlappingItems.Count
            : -1;
    }

    public ItemPlacementResult TryPlaceItem(Item item, int x, int y, out Item displacedItem)
    {
        displacedItem = null;

        if (!TryGetOverlappingItems(item, x, y, out List<PlacedItem> overlappingItems)
            || overlappingItems.Count > 1)
            return ItemPlacementResult.Failed;

        if (overlappingItems.Count == 0)
        {
            PlaceItem(item, x, y);
            return ItemPlacementResult.Placed;
        }

        PlacedItem overlappingItem = overlappingItems[0];
        if (overlappingItem.item.CanStackWith(item))
        {
            int originalCount = item.Count;
            int remainingCount = overlappingItem.item.AddToStack(originalCount);
            int addedCount = originalCount - remainingCount;

            if (addedCount > 0)
            {
                item.RemoveFromStack(addedCount);
                return item.Count == 0
                    ? ItemPlacementResult.Stacked
                    : ItemPlacementResult.PartiallyStacked;
            }
        }

        displacedItem = overlappingItem.item;
        Remove(overlappingItem);
        PlaceItem(item, x, y);
        return ItemPlacementResult.Swapped;
    }

    private bool TryGetOverlappingItems(
        Item item,
        int x,
        int y,
        out List<PlacedItem> overlappingItems)
    {
        overlappingItems = new List<PlacedItem>();
        if (!IsInBounds(item, x, y))
            return false;

        for (int cellX = x; cellX < x + item.baseItem.width; cellX++)
        for (int cellY = y; cellY < y + item.baseItem.height; cellY++)
        {
            PlacedItem occupant = grid[cellX, cellY];
            if (occupant != null && !overlappingItems.Contains(occupant))
                overlappingItems.Add(occupant);
        }

        return true;
    }

    public ItemPlacementResult TryPlaceItem(Item item, out int x, out int y)
    {
        if (item == null || item.Count <= 0 || item.baseItem == null)
        {
            x = y = -1;
            return ItemPlacementResult.Failed;
        }

        bool mergedIntoStack = false;
        if (item.baseItem.stackable)
        {
            foreach (PlacedItem placedItem in placedItems)
            {
                if (!placedItem.item.CanStackWith(item))
                    continue;

                int originalCount = item.Count;
                int remainingCount = placedItem.item.AddToStack(originalCount);
                int addedCount = originalCount - remainingCount;
                if (addedCount <= 0)
                    continue;

                item.RemoveFromStack(addedCount);
                mergedIntoStack = true;

                if (item.Count == 0)
                {
                    x = y = -1;
                    return ItemPlacementResult.Stacked;
                }
            }
        }

        if (TryFindFreeSpot(item, out x, out y))
        {
            PlaceItem(item, x, y);
            return ItemPlacementResult.Placed;
        }

        x = y = -1;
        return mergedIntoStack
            ? ItemPlacementResult.PartiallyStacked
            : ItemPlacementResult.Failed;
    }

    private void PlaceItem(Item item, int x, int y)
    {
        var placedItem = new PlacedItem(item, x, y);
        FillCells(placedItem);
        placedItems.Add(placedItem);
    }

    private void FillCells(PlacedItem placedItem)
    {
        for (int cellX = placedItem.x; cellX < placedItem.x + placedItem.item.baseItem.width; cellX++)
        for (int cellY = placedItem.y; cellY < placedItem.y + placedItem.item.baseItem.height; cellY++)
            grid[cellX, cellY] = placedItem;
    }

    public void Remove(PlacedItem placedItem)
    {
        for (int i=placedItem.x; i<placedItem.x + placedItem.item.baseItem.width; i++)
            for (int j=placedItem.y; j<placedItem.y + placedItem.item.baseItem.height; j++)
                grid[i,j] = null;

        placedItems.Remove(placedItem);
    }

    public bool TryRemoveItem(Item item, out int x, out int y)
    {
        for (int i = 0; i < placedItems.Count; i++)
        {
            PlacedItem placedItem = placedItems[i];
            if (placedItem.item != item)
                continue;

            x = placedItem.x;
            y = placedItem.y;
            Remove(placedItem);
            return true;
        }

        x = -1;
        y = -1;
        return false;
    }

    private bool TryFindFreeSpot(Item item, out int foundX, out int foundY)
    {
        int w = item.baseItem.width;
        int h = item.baseItem.height;

        for (int j=0; j<height; j++)
            for (int i=0; i<width; i++)
                if (CanPlace(item, i, j))
                {
                    foundX = i;
                    foundY = j;
                    return true;
                }
        
        Debug.Log($"no inv space for item sized {w} x {h}");
        foundX = -1;
        foundY = -1;
        return false;
    }
}

public class PlacedItem
{
    public Item item;
    public int x, y;

    public PlacedItem(Item item, int x, int y)
    {
        this.item = item;
        this.x = x;
        this.y = y;
    }
}
