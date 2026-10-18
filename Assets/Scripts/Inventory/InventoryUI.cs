using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private RectTransform cellsParent;
    [SerializeField] private GameObject cellPrefab;
    private Image[,] gridUI;

    void Awake()
    {
        //TODO: set inventory background dimension based on inventory size?
        // or set inventory size based on initial ui setup

        if (!cellsParent.TryGetComponent<GridLayoutGroup>(out GridLayoutGroup glg))
            {Debug.Log("No glg???"); return;}
        
        for (int i=cellsParent.childCount-1; i>=0; i--)
            Destroy(cellsParent.GetChild(i).gameObject);

        glg.constraintCount = inventory.width;

        gridUI = new Image[inventory.width, inventory.height];

        for (int y=0; y<inventory.height; y++)
            for (int x=0; x<inventory.width; x++)
            {
                GameObject cell = Instantiate(cellPrefab, cellsParent);
                cell.name = $"{cellPrefab.name} ({x}, {y})";
                gridUI[x,y] = cell.GetComponent<Image>();
            }

        inventory.OnInventoryChanged += UpdateGridUI;
    }

    void UpdateGridUI()
    {
        for (int x=0; x<inventory.width; x++)
            for (int y=0; y<inventory.height; y++)
            {
                PlacedItem placedItem = inventory.inventoryGrid.GetItem(x,y);
                gridUI[x,y].sprite = placedItem?.item.sprite;

                if (placedItem != null && placedItem.x == x && placedItem.y == y)
                    CreateItemUI(placedItem);
            }
    }

    void CreateItemUI(PlacedItem placedItem)
    {
         
    }
}
