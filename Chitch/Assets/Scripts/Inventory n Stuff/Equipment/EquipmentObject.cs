using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class EquipmentObject : ScriptableObject
{
    public string itemName;
    public int attack, defense, mgattack, mgdefense;
    
    public void EquipItem()
    {
        //Find stats manager reference, update stats when equiping and unequiping items
        PlayerStat playerstat = GameObject.Find("Stats Manager").GetComponent<PlayerStat>();
        playerstat.attack += attack;
        playerstat.defense += defense;
        playerstat.mgattack += mgattack;
        playerstat.mgdefense += mgdefense;

        playerstat.UpdateEquipmentStats();
    }

    public void UnequipItem()
    {
        PlayerStat playerstat = GameObject.Find("Stats Manager").GetComponent<PlayerStat>();
        playerstat.attack -= attack;
        playerstat.defense -= defense;
        playerstat.mgattack -= mgattack;
        playerstat.mgdefense -= mgdefense;

        playerstat.UpdateEquipmentStats();
    }
}
