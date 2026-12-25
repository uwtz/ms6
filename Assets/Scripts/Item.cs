using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// instance of an item
/// </summary>
public class Item
{
    public BaseItem baseItem;
    public List<Varying> varyings;
    public int Count { get; private set; } = 1;
    public event Action<int> CountChanged;

    // init with random varying values
    public void Init(BaseItem baseItem, int count = 1)
    {
        this.baseItem = baseItem;
        Count = baseItem.stackable
            ? Mathf.Clamp(count, 1, Mathf.Max(1, baseItem.maxStackSize))
            : 1;
        varyings = new List<Varying>();

        if (baseItem.baseVaryings == null)
        {
            CountChanged?.Invoke(Count);
            return;
        }

        foreach (BaseVarying baseVarying in baseItem.baseVaryings)
        {
            Varying v = new();
            v.name = baseVarying.name;
            v.value = UnityEngine.Random.Range(baseVarying.valueRange.x, baseVarying.valueRange.y);
            varyings.Add(v);
        }

        CountChanged?.Invoke(Count);
    }

    public bool CanStackWith(Item other)
    {
        return other != null
            && baseItem != null
            && other.baseItem == baseItem
            && baseItem.stackable;
    }

    // Returns the amount that did not fit in this stack.
    public int AddToStack(int amount)
    {
        if (amount <= 0 || baseItem == null || !baseItem.stackable)
            return amount;

        int maxStackSize = Mathf.Max(1, baseItem.maxStackSize);
        int addedAmount = Mathf.Min(amount, maxStackSize - Count);
        if (addedAmount > 0)
            SetCount(Count + addedAmount);

        return amount - addedAmount;
    }

    public int RemoveFromStack(int amount)
    {
        int removedAmount = Mathf.Clamp(amount, 0, Count);
        if (removedAmount > 0)
            SetCount(Count - removedAmount);

        return removedAmount;
    }

    private void SetCount(int count)
    {
        Count = count;
        CountChanged?.Invoke(Count);
    }
}

public struct Varying
{
    public string name;
    public float value;
}