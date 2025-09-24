using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    //Array item slots, equipment slots and equipped items slots reference
    public ItemSlot[] itemSlot; 
    public EquipSlot[] equipSlot;
    public EquippedSlot[] equippedSlot;
    public ItemObject[] itemObjs;

    void Start()
    {
        Instance = this;
    }

    public void UseItem(string itemName)
    {
        for (int i = 0; i < itemObjs.Length; i++)
        {
            if (itemObjs[i].itemName == itemName)
            {
                itemObjs[i].UseItem();
            }
        }
    }

    public int AddItem(string itemName, int itemCount, Sprite sprite, string itemDes, ItemType itemType)
    {
        //Check if item matches type, sort items into Inventory and Equipment slots based on type
        if(itemType == ItemType.food || itemType == ItemType.collectible)
        {
            for (int i = 0; i < itemSlot.Length; i++)
            {
                if (itemSlot[i].isFull == false && itemSlot[i].itemName == itemName || itemSlot[i].itemCount == 0)
                {
                    int leftOverItems = itemSlot[i].AddItem(itemName, itemCount, sprite, itemDes, itemType); //Loop add item to slot until it reaches limit, then return leftover amount
                    if (leftOverItems > 0)
                        leftOverItems = AddItem(itemName, leftOverItems, sprite, itemDes, itemType);
                    return leftOverItems;
                }
            }
            return itemCount;
        }
        else
        {
            for (int i = 0; i < equipSlot.Length; i++)
            {
                if (equipSlot[i].isFull == false && equipSlot[i].itemName == itemName || equipSlot[i].itemCount == 0)
                {
                    int leftOverItems = equipSlot[i].AddItem(itemName, itemCount, sprite, itemDes, itemType); //Loop add item to slot until it reaches limit, then return leftover amount
                    if (leftOverItems > 0)
                        leftOverItems = AddItem(itemName, leftOverItems, sprite, itemDes, itemType);
                    return leftOverItems;
                }
            }
            return itemCount;
        }
    }

    public bool CheckItem(string itemName) //For scripts that require items in inventory to match a specific item name
    {
        for (int a = 0; a < itemSlot.Length; a++)
        {
            if (itemSlot[a].itemName == itemName)
            {
                return true;
            }
        }
        return false;
    }

    public void DeselectSlots()
    {
        for(int i = 0;i < itemSlot.Length;i++)
        {
            itemSlot[i].selectPanel.SetActive(false);
            itemSlot[i].selected = false;
        }
        for (int i = 0; i < equipSlot.Length; i++)
        {
            equipSlot[i].selectPanel.SetActive(false);
            equipSlot[i].selected = false;
        }
        for (int i = 0; i < equippedSlot.Length; i++)
        {
            equippedSlot[i].selectPanel.SetActive(false);
            equippedSlot[i].selected = false;
        }
    }
}

public enum ItemType
{
    food,
    collectible,
    head,
    body,
    weapon,
    shield,
    gear,
    extra,
    none,
};
