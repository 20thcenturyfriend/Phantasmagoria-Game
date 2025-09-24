using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hunger : MonoBehaviour
{
    public PlayerController player;
    public Image fillImage;
    private Slider foodbar;

    void Awake()
    {
        foodbar = GetComponent<Slider>();
    }

    void Start()
    {

    }

    void Update()
    {
        //Show hunger value on slider
        float fillValue = (float)player.currentHunger / (float)player.maxHunger;
        foodbar.value = fillValue;
        if (fillValue <= foodbar.maxValue / 100)
        {
            fillImage.color = Color.red;
        }
    }
}
