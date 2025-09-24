using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterMagic : MonoBehaviour
{
    //Damage inflicted by this script is magic damage
    public int damage;
    private PlayerController player;
    private PlayerStat playerstat;

    void Start()
    {
        //Get the reference from player and stat manager
        player = GameObject.FindObjectOfType<PlayerController>();
        playerstat = GameObject.FindObjectOfType<PlayerStat>();
        if (player == null)
        {
            Debug.LogError("Player not found");
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        //When colliding with the player, activate the knockback in the player's script. Knockback based on player's positions
        if (col.gameObject.tag == "Player")
        {
            player.kbActive = true;
            if (col.transform.position.x <= transform.position.x)
            {
                player.KnockFromRight = true;
            }
            if (col.transform.position.x > transform.position.x)
            {
                player.KnockFromRight = false;
            }
            int actualDamage = CalcDamage(damage, playerstat.mgdefense);
            player.TakeDamage(actualDamage);
        }
    }

    public int CalcDamage(int damage, int mgdefense)
    {
        //Calculate damage by taking player's attack stat and subtracting this object's defense stat
        int actualDamage = Mathf.Max(1, damage - mgdefense);
        return actualDamage;
    }
}
