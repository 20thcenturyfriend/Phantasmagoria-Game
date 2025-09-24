using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
public class EquippedSlot : MonoBehaviour, IPointerClickHandler
{
    //Slot UI
    [SerializeField] private Image slotImage;
    [SerializeField] private TMP_Text slotName;

    //Select item slots
    public GameObject selectPanel;
    public bool selected;

    //Slot data
    [SerializeField] private ItemType itemType = new ItemType();

    private Sprite sprite;
    private string itemName;
    private string itemDes;
    private bool slotInUse;

    [SerializeField] private Sprite empty;


    private InventoryManager inventoryManager;
    private EquipmentObjectLibrary equipmentObjectLibrary;

    void Start()
    {
        inventoryManager = GameObject.Find("Inventory Canvas").GetComponent<InventoryManager>();
        equipmentObjectLibrary = GameObject.Find("Inventory Canvas").GetComponent<EquipmentObjectLibrary>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Unselect slots when clicking on other ones
        if (selected && slotInUse)
        {
            UnequipItem();
        }
        else
        {
            inventoryManager.DeselectSlots();
            selectPanel.SetActive(true);
            selected = true;
        }
    }
    public void EquipItem(Sprite sprite, string itemName, string itemDes)
    {
        //Switches sprite between items in use
        if (slotInUse)
        {
            UnequipItem();
        }

        this.sprite = sprite;
        slotImage.sprite = this.sprite;
        slotName.enabled = false;
        this.itemName = itemName;
        this.itemDes = itemDes;

        //Update stats
        for (int i = 0; i < equipmentObjectLibrary.equipmentObject.Length; i++)
        {
            if (equipmentObjectLibrary.equipmentObject[i].itemName == this.itemName)
            {
                equipmentObjectLibrary.equipmentObject[i].EquipItem();
            }
        }

        slotInUse = true;
    }

    public void UnequipItem()
    {
        inventoryManager.AddItem(itemName, 1, sprite, itemDes, itemType);

        this.sprite = empty;
        slotImage.sprite = this.empty;
        slotName.enabled = true;
        slotInUse = false;

        for (int i = 0; i < equipmentObjectLibrary.equipmentObject.Length; i++)
        {
            if (equipmentObjectLibrary.equipmentObject[i].itemName == this.itemName)
            {
                equipmentObjectLibrary.equipmentObject[i].UnequipItem();
            }
        }
    }
}
