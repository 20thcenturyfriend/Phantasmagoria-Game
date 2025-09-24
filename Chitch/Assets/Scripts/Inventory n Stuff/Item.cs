using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.EventSystems;

public class Item : MonoBehaviour, IPointerClickHandler
{
    //Item data
    [SerializeField] private string itemName;
    [SerializeField] private int itemCount;
    [SerializeField] private Sprite sprite;
    [TextArea]
    [SerializeField] private string itemDes;
    public float destructTime = 5f;
    private float timer;

    private InventoryManager inventoryManager;

    public ItemType itemType;

    void Start()
    {
        inventoryManager = GameObject.Find("Inventory Canvas").GetComponent<InventoryManager>();
        timer = destructTime;
    }

    public void OnPointerClick(PointerEventData eventData) //Pick up item in overworld
    {
        int leftOverItems = inventoryManager.AddItem(itemName, itemCount, sprite, itemDes, itemType);
        if (leftOverItems <= 0)
            Destroy(gameObject);
        else
            itemCount = leftOverItems;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            StartCoroutine("Expire");
        }
    }

    IEnumerator Expire() //Delete items not picked up after expiry
    {
        for (int i = 0; i < 3; i++)
        {
            GetComponent<SpriteRenderer>().color = new Color(1, 0, 0);
            yield return new WaitForSeconds(0.08f);
            GetComponent<SpriteRenderer>().color = new Color(1, 1, 1);
            yield return new WaitForSeconds(0.08f);
        }
        Destroy(gameObject);
    }
}
