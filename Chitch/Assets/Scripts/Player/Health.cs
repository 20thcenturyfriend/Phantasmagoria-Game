using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public PlayerController player;
    public Image fillImage;
    private Slider healthbar;

    void Awake()
    {
        healthbar = GetComponent<Slider>();
    }

    void Start()
    {

    }

    void Update()
    {
        //Show health on slider
        float fillValue = (float)player.currentHp / (float)player.maxHp;
        healthbar.value = fillValue;
        if (fillValue <= healthbar.maxValue / 100)
        {
            fillImage.color = Color.red;
        }
        PlayerPrefs.SetFloat("currentHp", player.currentHp);
    }
}
