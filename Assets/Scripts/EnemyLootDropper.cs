using UnityEngine;

public class EnemyLootDropper : MonoBehaviour
{
    [SerializeField] private LootTable lootTable;
    [SerializeField] private DroppedItem droppedItemPrefab;

    public void SetLootTable(LootTable lootTable)
    {
        this.lootTable = lootTable;
    }

    public bool DropLoot(Vector3 position)
    {
        if (lootTable == null || droppedItemPrefab == null
            || !lootTable.TryRollBaseItem(out BaseItem baseItem, out int count))
            return false;

        Item item = ItemFactory.CreateItem(baseItem, count);
        DroppedItem droppedItem = Instantiate(droppedItemPrefab, position, Quaternion.identity);
        droppedItem.Init(item);
        return true;
    }
}