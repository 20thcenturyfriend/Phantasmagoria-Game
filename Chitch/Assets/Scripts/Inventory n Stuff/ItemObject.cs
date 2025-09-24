using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ItemObject : ScriptableObject
{
    public string itemName;
    public StatToChange statToChange = new StatToChange();
    public int statChangeAmount;


    public void UseItem() //Use items to alter certain stats
    {
        if(statToChange == StatToChange.health)
        {
            GameObject.Find("Player").GetComponent<PlayerController>().AddHp(statChangeAmount);
        }
        if(statToChange == StatToChange.hunger)
        {
            GameObject.Find("Player").GetComponent<PlayerController>().AddHunger(statChangeAmount);
        }
        if (statToChange == StatToChange.speed)
        {
            GameObject.Find("Player").GetComponent<PlayerController>().AddSpeed(statChangeAmount);
        }
        if (statToChange == StatToChange.attack)
        {
            GameObject.Find("Stats Manager").GetComponent<PlayerStat>().AttackBuff(statChangeAmount);
        }
        if (statToChange == StatToChange.defense)
        {
            GameObject.Find("Stats Manager").GetComponent<PlayerStat>().DefenseBuff(statChangeAmount);
        }
        if (statToChange == StatToChange.mgattack)
        {
            GameObject.Find("Stats Manager").GetComponent<PlayerStat>().MagicAttackBuff(statChangeAmount);
        }
        if (statToChange == StatToChange.mgdefense)
        {
            GameObject.Find("Stats Manager").GetComponent<PlayerStat>().MagicDefenseBuff(statChangeAmount);
        }
    }
    public enum StatToChange
    {
        none,
        health,
        hunger,
        speed,
        attack,
        defense,
        mgattack,
        mgdefense,
    };
}
