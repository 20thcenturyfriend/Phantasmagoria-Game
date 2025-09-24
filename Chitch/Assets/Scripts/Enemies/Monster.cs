using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Monster : MonoBehaviour
{
    private PlayerController player;
    private PlayerStat playerstat;

    public int hp;
    public int defense;
    public int mgdefense;

    private Animator anim;
    public MonsterMovement move;

    public int lootAmount;
    public GameObject[] lootToDrop;
    public Transform SpawnPos;

    public float kbForce;
    public bool kbActive;
    public bool KnockFromRight;

    public GameObject popupPrefab;
    public TMP_Text popupText;
    
    void Start()
    {
        //Get the reference from player and stat manager
        anim = this.GetComponent<Animator>();
        player = GameObject.FindObjectOfType<PlayerController>();
        playerstat = GameObject.FindObjectOfType<PlayerStat>();
        if (player == null)
        {
            Debug.LogError("Player not found");
        }
    }


    public void OnHit()
    {
        //Take in the player's physical and magic damage and add to total damage taken by this object
        int physDamage = PhysDamage(playerstat.attack, defense);
        int mgDamage = MgDamage(playerstat.mgattack, mgdefense);
        int actualDamage = CalcDamage(physDamage, mgDamage);
        TakeDamage(actualDamage);
        //Generate popup text and show the damage taken
        popupText.text = actualDamage.ToString();
        Instantiate(popupPrefab, transform.position, Quaternion.identity);
    }
    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            StartCoroutine(Die());
        }
    }
    private IEnumerator Die()
    {
        StopMoving();
        anim.SetTrigger("isDead");
        //Destroy object after dropping a random loot from the variables array
        yield return new WaitForSeconds(1f);
        int randomNum = UnityEngine.Random.Range(0, lootToDrop.Length);
        Instantiate(lootToDrop[randomNum], SpawnPos.position, Quaternion.identity);
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }

    //Take the player's attack values, and subtract this object's defense stats for actual damage dealt
    public int PhysDamage(int attack, int defense)
    {
        int physDamage = Mathf.Max(0, attack - defense);
        return physDamage;
    }
    public int MgDamage(int mgattack, int mgdefense)
    {
        int mgDamage = Mathf.Max(0, mgattack - mgdefense);
        return mgDamage;
    }
    public int CalcDamage(int physDamage, int mgDamage)
    {
        int actualDamage = Mathf.Max(0, physDamage + mgDamage);
        return actualDamage;
    }

    //Remove the movement script
    private void StopMoving()
    {
        if(move != null)
        {
            move.enabled = false;
        }
    }
}
