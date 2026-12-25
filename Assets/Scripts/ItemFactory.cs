using System;

public static class ItemFactory
{
    public static Item CreateItem(BaseItem baseItem, int count = 1)
    {
        if (baseItem == null)
            throw new ArgumentNullException(nameof(baseItem));

        var item = new Item();
        item.Init(baseItem, count);
        return item;
    }
}
