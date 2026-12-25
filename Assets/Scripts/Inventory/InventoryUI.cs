using System;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private RectTransform cellsParent;
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private RectTransform itemUIParent;
    [SerializeField] private GameObject itemUIPrefab;

    [HideInInspector] public GridLayoutGroup glg;

    [NonSerialized] public RectTransform[,] gridUI;

    private Image[,] gridUI2;

    void Awake()
    {
        //TODO: set inventory background dimension based on inventory size?
        // or set inventory size based on initial ui setup

        if (!cellsParent.TryGetComponent(out glg))
            {Debug.Log("No glg???"); return;}
        
        // clear cellsParent just in case
        for (int i=cellsParent.childCount-1; i>=0; i--)
            Destroy(cellsParent.GetChild(i).gameObject);

        // create cells
        glg.constraintCount = inventory.width;
        gridUI = new RectTransform[inventory.width, inventory.height];
        gridUI2 = new Image[inventory.width, inventory.height];

        for (int y=0; y<inventory.height; y++)
            for (int x=0; x<inventory.width; x++)
            {
                GameObject cell = Instantiate(cellPrefab, cellsParent);
                cell.name = $"{cellPrefab.name} ({x}, {y})";

                gridUI[x,y] = cell.GetComponent<RectTransform>();
                gridUI2[x,y] = cell.GetComponentInChildren<Image>();
            }

        //inventory.OnInventoryChanged += UpdateGridUI;
    }


    // for debugging
    public void UpdateGridUIHighlight(
        int x, int y, int itemWidth, int itemHeight, bool canPlace, bool canSwap)
    {
        for (int cellX = 0; cellX < inventory.width; cellX++)
        for (int cellY = 0; cellY < inventory.height; cellY++)
            gridUI2[cellX, cellY].color = Color.white;

        if (x < 0 || y < 0)
            return;

        Color highlightColor = canPlace || canSwap ? Color.green : Color.red;
        int endX = Mathf.Min(x + itemWidth, inventory.width);
        int endY = Mathf.Min(y + itemHeight, inventory.height);

        for (int cellX = Mathf.Max(x, 0); cellX < endX; cellX++)
        for (int cellY = Mathf.Max(y, 0); cellY < endY; cellY++)
            gridUI2[cellX, cellY].color = highlightColor;
    }

    public ItemUI CreateItemUI(Item item)
    {
        ItemUI itemUI = Instantiate(itemUIPrefab,itemUIParent).GetComponent<ItemUI>();
        itemUI.Init(item);
        return itemUI;
    }

    public bool TryGetTopLeftCell(ItemUI itemUI, out int x, out int y)
    {
        x = y = -1;

        var corners = new Vector3[4];
        itemUI.frameTransform.GetWorldCorners(corners);

        Canvas canvas = GetComponentInParent<Canvas>();
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        Vector2 topLeft = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[1]);

        for (int cellX = 0; cellX < inventory.width; cellX++)
        for (int cellY = 0; cellY < inventory.height; cellY++)
        {
            RectTransform cell = gridUI[cellX, cellY];

            if (!RectTransformUtility.RectangleContainsScreenPoint(cell, topLeft, uiCamera))
                continue;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                cell, topLeft, uiCamera, out Vector2 localPoint);

            float horizontalPosition =
                (localPoint.x - cell.rect.xMin) / cell.rect.width;
            float verticalPosition =
                (cell.rect.yMax - localPoint.y) / cell.rect.height;

            x = cellX + (horizontalPosition >= 0.5f ? 1 : 0);
            y = cellY + (verticalPosition >= 0.5f ? 1 : 0);

            return true;
        }

        return false; // The point is outside cells, including in gaps.
    }


}
