using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerStat : MonoBehaviour
{
    public int attack, defense, mgattack, mgdefense;
    public TMP_Text attackText, defenseText, mgattackText, mgdefenseText;

    void Start()
    {
        UpdateEquipmentStats();
    }

    void Update()
    {
        //Set text with stat value
        PlayerPrefs.SetInt("attack", attack);
        PlayerPrefs.SetInt("defense", defense);
        PlayerPrefs.SetInt("mgattack", mgattack);
        PlayerPrefs.SetInt("mgdefense", mgdefense);
    }

    public void UpdateEquipmentStats()
    {
        //Update stat texts with equipment stats
        attackText.text = attack.ToString();
        defenseText.text = defense.ToString();
        mgattackText.text = mgattack.ToString();
        mgdefenseText.text = mgdefense.ToString();
    }

    //Increase stats
    public void AttackBuff(int amount)
    {
        attack += amount;
        UpdateEquipmentStats();
    }

    public void DefenseBuff(int amount)
    {
        defense += amount;
        UpdateEquipmentStats();
    }

    public void MagicAttackBuff(int amount)
    {
        mgattack += amount;
        UpdateEquipmentStats();
    }

    public void MagicDefenseBuff(int amount)
    {
        mgdefense += amount;
        UpdateEquipmentStats();
    }
}
