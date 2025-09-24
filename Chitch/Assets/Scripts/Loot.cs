using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;

public enum LootState
{
    Locked, Unclaimed, Claimed
}
public class Loot : MonoBehaviour, IPointerClickHandler
{
    public int lootAmount;
    public LootState state;
    public LootType lootType;
    public GameObject[] lootToDrop;
    public Transform SpawnPos;

    private InventoryManager inventoryManager;
    public string itemName;

    void Start()
    {
        inventoryManager = GameObject.Find("Inventory Canvas").GetComponent<InventoryManager>();
    }

    public void OnPointerClick(PointerEventData eventData)
    //Drop loot, check for key
    {
        if(state  == LootState.Locked)
        {
            if (InventoryManager.Instance.CheckItem(itemName))
            {
                state = LootState.Unclaimed;
            }
        }
        if (state == LootState.Unclaimed)
        {
            int randomNum = UnityEngine.Random.Range(0, lootToDrop.Length);
            Instantiate(lootToDrop[randomNum], SpawnPos.position, Quaternion.identity);
            state = LootState.Claimed;
        }
        if (state == LootState.Claimed)
        {
            return;
        }
    }
}
public enum LootType
{
    Food,
    Weapon,
    Armor,
    Gear,
    Scrolls,
};
