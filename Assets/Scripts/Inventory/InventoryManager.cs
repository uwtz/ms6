using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    [HideInInspector] public Inventory inventory;
    public InventoryUI inventoryUI;
    [SerializeField] private DroppedItem droppedItemPrefab;
    private ItemUI heldItemUI;
    private readonly Dictionary<Item, ItemUI> itemUIByItem = new();

    void Awake()
    {
        inventory = GetComponent<Inventory>();
    }

    void Update()
    {
        int cellX = -1;
        int cellY = -1;
        bool isOnCell = false;
        bool canPlace = false;
        bool canSwap = false;

        if (heldItemUI != null)
        {
            heldItemUI.rectTransform.anchoredPosition = MousePos()
                - heldItemUI.frameTransform.sizeDelta / 2 * new Vector2(1, -1);

            isOnCell = inventoryUI.TryGetTopLeftCell(heldItemUI, out cellX, out cellY);
            bool inBounds = isOnCell && inventory.inventoryGrid.IsInBounds(heldItemUI.item, cellX, cellY);
            int overlapCount = inBounds
                ? inventory.inventoryGrid.GetOverlappingItemCount(heldItemUI.item, cellX, cellY)
                : -1;
            canPlace = overlapCount == 0;
            canSwap = overlapCount == 1;

            if (!inBounds)
                cellX = cellY = -1;

            inventoryUI.UpdateGridUIHighlight(
                cellX,
                cellY,
                heldItemUI.item.baseItem.width,
                heldItemUI.item.baseItem.height,
                canPlace,
                canSwap);
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        // Mouse was pressed this frame, either... ----------------------------------------

        ItemUI itemUI = GetItemUIUnderMouse(out bool pointerOverOtherUI);

        // ... grab item from inventory UI
        if (heldItemUI == null && itemUI != null
            && inventory.inventoryGrid.TryRemoveItem(itemUI.item, out _, out _))
        {
            heldItemUI = itemUI;
            return;
        }

        // ... or grab item from ground
        if (heldItemUI == null)
        {
            if (!TryGetDroppedItemAtMouse(out DroppedItem worldItem))
                return;

            Item item = worldItem.item;
            itemUI = CreateTrackedItemUI(item);

            if (IsShiftPressed())
            {
                ItemPlacementResult result = TryPlaceItemUI(itemUI, null, out _);
                if (result == ItemPlacementResult.Placed)
                {
                    Destroy(worldItem.gameObject);
                    return;
                }

                if (result == ItemPlacementResult.Stacked)
                {
                    Destroy(worldItem.gameObject);
                    DestroyTrackedItemUI(itemUI);
                    return;
                }

                if (result == ItemPlacementResult.PartiallyStacked)
                {
                    DestroyTrackedItemUI(itemUI);
                    return;
                }
            }

            Destroy(worldItem.gameObject);
            heldItemUI = itemUI;
            return;
        }

        // ... or place held item into inventory
        ItemPlacementResult placementResult = ItemPlacementResult.Failed;
        Item displacedItem = null;
        if (isOnCell && (canPlace || canSwap))
        {
            placementResult = TryPlaceItemUI(
                heldItemUI,
                new Vector2Int(cellX, cellY),
                out displacedItem);
        }

        if (placementResult == ItemPlacementResult.Placed)
        {
            heldItemUI = null;
            ClearGridHighlight();
            return;
        }

        if (placementResult == ItemPlacementResult.Swapped)
        {
            heldItemUI = itemUIByItem.TryGetValue(displacedItem, out ItemUI displacedItemUI)
                ? displacedItemUI
                : null;
            ClearGridHighlight();
            return;
        }

        if (placementResult == ItemPlacementResult.Stacked)
        {
            DestroyTrackedItemUI(heldItemUI);
            heldItemUI = null;
            ClearGridHighlight();
            return;
        }

        if (placementResult == ItemPlacementResult.PartiallyStacked)
            return;

        if (!pointerOverOtherUI)
            DropHeldItemAtMouse();
    }

    private ItemPlacementResult TryPlaceItemUI(ItemUI itemUI, Vector2Int? targetCell, out Item displacedItem)
    {
        int cellX;
        int cellY;
        ItemPlacementResult result;

        if (targetCell.HasValue)
        {
            cellX = targetCell.Value.x;
            cellY = targetCell.Value.y;
            result = inventory.inventoryGrid.TryPlaceItem(itemUI.item, cellX, cellY, out displacedItem);
        }
        else
        {
            displacedItem = null;
            result = inventory.inventoryGrid.TryPlaceItem(itemUI.item, out cellX, out cellY);
        }

        if (result == ItemPlacementResult.Placed || result == ItemPlacementResult.Swapped)
            itemUI.SetPos(inventoryUI.gridUI[cellX, cellY]);

        return result;
    }

    private ItemUI CreateTrackedItemUI(Item item)
    {
        ItemUI itemUI = inventoryUI.CreateItemUI(item);
        itemUIByItem[item] = itemUI;
        return itemUI;
    }

    private void DestroyTrackedItemUI(ItemUI itemUI)
    {
        itemUIByItem.Remove(itemUI.item);
        Destroy(itemUI.gameObject);
    }

    private static bool IsShiftPressed()
    {
        return Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
    }

    private void ClearGridHighlight()
    {
        inventoryUI.UpdateGridUIHighlight(-1, -1, 0, 0, false, false);
    }

    private void DropHeldItemAtMouse()
    {
        if (droppedItemPrefab == null)
        {
            Debug.LogError("Dropped Item Prefab is not assigned.");
            return;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
            return;

        Ray mouseRay = mainCamera.ScreenPointToRay(Mouse.current.position.value);
        Plane worldPlane = new Plane(Vector3.forward, Vector3.zero);
        if (!worldPlane.Raycast(mouseRay, out float distance))
            return;

        Item item = heldItemUI.item;
        Vector3 worldPosition = mouseRay.GetPoint(distance);
        DroppedItem droppedItem = Instantiate(droppedItemPrefab, worldPosition, Quaternion.identity);
        droppedItem.Init(item);

        itemUIByItem.Remove(item);
        Destroy(heldItemUI.gameObject);
        heldItemUI = null;
        ClearGridHighlight();
    }

    private ItemUI GetItemUIUnderMouse(out bool pointerOverOtherUI)
    {
        pointerOverOtherUI = false;
        if (EventSystem.current == null)
            return null;

        var pointer = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.value
        };
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);

        ItemUI itemUI = null;
        foreach (RaycastResult hit in hits)
        {
            ItemUI hitItemUI = hit.gameObject.GetComponentInParent<ItemUI>();
            if (hitItemUI != heldItemUI)
                pointerOverOtherUI = true;
            if (itemUI == null && hitItemUI != heldItemUI)
                itemUI = hitItemUI;
        }

        return itemUI;
    }

    private Vector2 MousePos()
    {
        RectTransform parent = heldItemUI.transform.parent as RectTransform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent,
            Mouse.current.position.value,
            null,
            out Vector2 localPoint);
        return localPoint;
    }

    public bool TryGetDroppedItemAtMouse(out DroppedItem droppedItem)
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        int droppedItemLayerMask = LayerMask.GetMask("DroppedItemLayer");
        Collider2D hit = Physics2D.OverlapPoint(mousePos, droppedItemLayerMask);

        if (hit != null && hit.TryGetComponent(out DroppedItem foundItem))
        {
            droppedItem = foundItem;
            return true;
        }

        droppedItem = null;
        return false;
    }
}