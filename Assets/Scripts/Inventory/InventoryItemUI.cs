using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryItemUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Item item;

    public void Set(Item item)
    {
        this.item = item;
    }
    public void SetEmpty()
    {
        item = null;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("begin drag");
    }
    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("drag");
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("end drag");
    }
}
