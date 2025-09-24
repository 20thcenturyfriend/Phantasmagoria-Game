using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Reflection;
using UnityEngine.EventSystems;
using System.ComponentModel.Design.Serialization;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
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
    [SerializeField]
    private int maxNumberOfItems;
    public ItemType itemType;
    // Select item slots
    public GameObject selectPanel;
    public bool selected;

    // Item description
    public Image itemDesImage;
    public TMP_Text itemNameText;
    public TMP_Text itemDesText;

    private InventoryManager inventoryManager;
   
    void Start()
    {
        inventoryManager = GameObject.Find("Inventory Canvas").GetComponent<InventoryManager>();
    }

    public int AddItem(string itemName, int itemCount, Sprite sprite, string itemDes, ItemType itemType)
    {
        //Check slot see if full
        if(isFull)
        {
            return itemCount;
        }
        //Update data
        this.itemType = itemType;
        this.itemName = itemName;
        this.sprite = sprite;
        itemImage.sprite = sprite;
        this.itemDes = itemDes;
        this.itemCount += itemCount;
        if (this.itemCount >= maxNumberOfItems)
        {
            quantityText.text = maxNumberOfItems.ToString();
            quantityText.enabled = true;
            isFull = true;
            //Return leftovers
            int extraItems = this.itemCount - maxNumberOfItems;
            this.itemCount = maxNumberOfItems;
            return extraItems;
        }
        //Update quantity text
        quantityText.text = this.itemCount.ToString();
        quantityText.enabled = true;
        return 0;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Click first time to select, click again to use item. Reducing item count and showing empty in slots
        if (selected && itemCount > 0)
        {
            ReduceItem(itemName);
        }
        else
        {
            inventoryManager.DeselectSlots();
            selectPanel.SetActive(true);
            selected = true;
            itemNameText.text = itemName;
            itemDesText.text = itemDes;
            itemDesImage.sprite = sprite;
            if (itemDesImage.sprite == null)
            {
                itemDesImage.sprite = emptySprite;
            }
        }
    }

    public void ReduceItem(string itemName) //Lower item count until it reaches 0, then show empty slot
    {
        inventoryManager.UseItem(itemName);
        this.itemCount -= 1;
        quantityText.text = this.itemCount.ToString();
        if (this.itemCount <= 0)
        {
            EmptySlot();
        }
    }

    private void EmptySlot()
    {
        quantityText.enabled = false;
        itemNameText.text = "";
        itemDesText.text = "";
        itemDesImage.sprite = emptySprite;
        itemImage.sprite = emptySprite;
        sprite = emptySprite;
    }
}
