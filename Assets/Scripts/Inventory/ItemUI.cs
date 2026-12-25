using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ItemUI : MonoBehaviour
{
    [System.NonSerialized] public Item item;
    [HideInInspector] public RectTransform rectTransform;
    public RectTransform frameTransform;
    public Image image;
    [SerializeField] private TextMeshProUGUI countText;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Init(Item item)
    {
        if (this.item != null)
            this.item.CountChanged -= UpdateCountText;

        this.item = item;
        this.item.CountChanged += UpdateCountText;
        image.sprite = item.baseItem.sprite;
        UpdateCountText(item.Count);
        
        frameTransform.sizeDelta =
            new Vector2(item.baseItem.width, item.baseItem.height) * 
            GameManager.Instance.inventoryManager.inventoryUI.glg.cellSize;
    }

    private void UpdateCountText(int count)
    {
        countText.text = count > 1 ? count.ToString() : string.Empty;
    }

    void OnDestroy()
    {
        if (item != null)
            item.CountChanged -= UpdateCountText;
    }

    public void SetPos(RectTransform cell)
    {
        rectTransform.position = cell.position;

        // shift up left bc frame pivot is 0,1
        Vector2 size = GameManager.Instance.inventoryManager.inventoryUI.glg.cellSize;
        rectTransform.anchoredPosition += new Vector2(-size.x/2, size.y/2);
    }
}
