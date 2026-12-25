using UnityEngine;
using System;
using TMPro;

public class DroppedItem : MonoBehaviour
{
    [NonSerialized] public Item item;

    [SerializeField] private BaseItem baseItem;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private TextMeshProUGUI countText;

    void Awake()
    {
        if (item == null && baseItem != null)
            item = ItemFactory.CreateItem(baseItem);
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (item != null)
            Init(item);
    }

    public void Init(Item item)
    {
        if (this.item != null)
            this.item.CountChanged -= UpdateCountText;

        this.item = item;
        this.item.CountChanged += UpdateCountText;
        UpdateSprite();
        UpdateCountText(this.item.Count);
    }

    private void UpdateSprite()
    {
        if (spriteRenderer != null && item != null && item.baseItem != null)
            spriteRenderer.sprite = item.baseItem.sprite;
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
}
