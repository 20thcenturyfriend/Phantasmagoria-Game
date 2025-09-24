using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Reflection;
using UnityEngine.EventSystems;
using System.ComponentModel.Design.Serialization;


public class EquipSlot : MonoBehaviour, IPointerClickHandler
{

    //Item data
    public string itemName;
    public int itemCount;
    public Sprite sprite;
    public bool isFull;
    public string itemDes;
    public Sprite emptySprite;

    //Item slot
    [SerializeField]
    private TMP_Text quantityText;
    [SerializeField]
    private Image itemImage;
    public ItemType itemType;

    //Equipment slots
    [SerializeField] private EquippedSlot headSlot, bodySlot, weaponSlot, shieldSlot, gearSlot, extraSlot;

    //Select item slots
    public GameObject selectPanel;
    public bool selected;

    //Item description
    public TMP_Text itemNameText;
    public TMP_Text itemDesText;

    private InventoryManager inventoryManager;

    void Start()
    {
        inventoryManager = GameObject.Find("Inventory Canvas").GetComponent<InventoryManager>();
    }

    public int AddItem(string itemName, int itemCount, Sprite sprite, string itemDes, ItemType itemType)
    {
        //Check slot to see if full
        if (isFull)
        {
            return itemCount;
        }
        //Update data
        this.itemType = itemType;
        this.itemName = itemName;
        this.sprite = sprite;
        itemImage.sprite = sprite;
        this.itemDes = itemDes;
        this.itemCount = 1;
        isFull = true;
        return 0;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Click first time to select, click again to use item
        if (selected && itemCount > 0)
        {
            EquipItem();
        }
        else
        {
            inventoryManager.DeselectSlots();
            selectPanel.SetActive(true);
            selected = true;
            itemNameText.text = itemName;
            itemDesText.text = itemDes;
        }
    }

    private void EquipItem()
        //Equip items and send sprite to respective slots based on equipment type
    {
        if(itemType == ItemType.head)
        {
            headSlot.EquipItem(sprite, itemName, itemDes);
        }
        if (itemType == ItemType.body)
        {
            bodySlot.EquipItem(sprite, itemName, itemDes);
        }
        if (itemType == ItemType.weapon)
        {
            weaponSlot.EquipItem(sprite, itemName, itemDes);
        }
        if (itemType == ItemType.shield)
        {
            shieldSlot.EquipItem(sprite, itemName, itemDes);
        }
        if (itemType == ItemType.gear)
        {
            gearSlot.EquipItem(sprite, itemName, itemDes);
        }
        if (itemType == ItemType.extra)
        {
            extraSlot.EquipItem(sprite, itemName, itemDes);
        }
        EmptySlot();
    }

    private void EmptySlot()
    {
        itemNameText.text = "";
        itemDesText.text = "";
        itemImage.sprite = emptySprite;
        sprite = emptySprite;
        this.itemCount = 0;
        isFull = false;
    }
}
