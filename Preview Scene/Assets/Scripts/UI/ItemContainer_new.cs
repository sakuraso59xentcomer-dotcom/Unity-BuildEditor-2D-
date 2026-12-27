// NOT PART OF THIS REPOSITORY'S MAIN SYSTEM (Build Editor and AutoTiling).
// Example item storage (ItemStack and ItemContainer_new).
// Use your own implementation in your project.

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemStack
{
    public ItemData itemData;
    public int count;
}
public class ItemContainer_new : MonoBehaviour
{
    public List<ItemStack> itemStacks;

    public void AdditemUnlimited(ItemData item, int count)
    {
        count = FindExistingStack(item, count);
        if (count > 0) count = FindNewStack(item, count);
    }

    public void RemoveItem(ItemData item, int countRemove)
    {
        for (int i = 0; i < itemStacks.Count; i++)
        {
            if (item == itemStacks[i].itemData)
            {
                int min = Mathf.Min(itemStacks[i].count, countRemove);
                itemStacks[i].count -= min;
                countRemove -= min;
                if (countRemove <= 0) break;
            }
        }
    }
    private int FindExistingStack(ItemData newItemData, int amountItem, int maxStackSize = 0)
    {
        int maxStack = 0;
        if (maxStackSize <= 0) maxStack = int.MaxValue;
        else maxStack = maxStackSize;
        for (var i = 0; i < itemStacks.Count; i++)
            if (itemStacks[i].itemData == newItemData && itemStacks[i].count < maxStack)
            {
                var space = maxStack - itemStacks[i].count;
                var add = Math.Min(space, amountItem);
                itemStacks[i].count += add;
                amountItem -= add;
            }

        return amountItem;
    }

    private int FindNewStack(ItemData newItemData, int amountItem, int maxStackSize = 0)
    {
        int maxStack = 0;
        if (maxStackSize <= 0) maxStack = int.MaxValue;
        else maxStack = maxStackSize;
        for (var i = 0; i < itemStacks.Count; i++)
        {
            if (itemStacks[i].itemData == null)
            {
                itemStacks[i].itemData = newItemData;
                var add = Math.Min(maxStack, amountItem);
                itemStacks[i].count = add;
                amountItem -= add;
            }

            if (amountItem <= 0) break;
        }


        return amountItem;
    }
}