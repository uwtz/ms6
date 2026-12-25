using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LootTable", menuName = "Items/Loot Table")]
public class LootTable : ScriptableObject
{
    [SerializeField] private List<LootTableEntry> entries = new();

    public bool TryRollBaseItem(out BaseItem baseItem)
    {
        return TryRollBaseItem(out baseItem, out _);
    }

    public bool TryRollBaseItem(out BaseItem baseItem, out int count)
    {
        float totalWeight = 0f;
        foreach (LootTableEntry entry in entries)
        {
            if (entry.baseItem != null && entry.weight > 0f)
                totalWeight += entry.weight;
        }

        if (totalWeight <= 0f)
        {
            baseItem = null;
            count = 0;
            return false;
        }

        float roll = UnityEngine.Random.value * totalWeight;
        LootTableEntry lastEligibleEntry = null;

        foreach (LootTableEntry entry in entries)
        {
            if (entry.baseItem == null || entry.weight <= 0f)
                continue;

            lastEligibleEntry = entry;
            roll -= entry.weight;
            if (roll < 0f)
            {
                baseItem = entry.baseItem;
                count = entry.RollCount();
                return true;
            }
        }

        baseItem = lastEligibleEntry != null ? lastEligibleEntry.baseItem : null;
        count = lastEligibleEntry != null ? lastEligibleEntry.RollCount() : 0;
        return baseItem != null;
    }
}

[Serializable]
public class LootTableEntry
{
    public BaseItem baseItem;
    [Min(0f)] public float weight = 1f;
    [Min(1)] public int minCount = 1;
    [Min(1)] public int maxCount = 1;

    public int RollCount()
    {
        if (baseItem == null || !baseItem.stackable)
            return 1;

        int stackLimit = Mathf.Max(1, baseItem.maxStackSize);
        int minimum = Mathf.Clamp(minCount, 1, stackLimit);
        int maximum = Mathf.Clamp(maxCount, minimum, stackLimit);
        return UnityEngine.Random.Range(minimum, maximum + 1);
    }
}