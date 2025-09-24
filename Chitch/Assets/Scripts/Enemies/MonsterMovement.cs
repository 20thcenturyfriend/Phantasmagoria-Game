using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MonsterMovement : MonoBehaviour
{
    public float speed;
    public Transform target;
    public float chaseDistance;
    public float attackDistance;
    public bool isChasing = false;
    public bool isAttacking = false;

    private Animator anim;
    public GameObject roar;

    void Start()
    {
        //Get the reference from player and stat manager
        anim = this.GetComponent<Animator>();
        target = GameObject.FindObjectOfType<PlayerController>().GetComponent<Transform>();
        if (target == null)
        {
            Debug.LogError("Player not found");
        }
        roar.SetActive(false);
    }

    void Update()
    {
        //Flip sprite based on player's position
        if (transform.position.x > target.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        if (isChasing == true)
        {
            roar.SetActive(true);
            anim.SetTrigger("isRunning");
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed*Time.deltaTime); //Follow the player
            if(Vector2.Distance(transform.position, target.position) > chaseDistance) //Stop following once player exits the chase range
            {
                isChasing = false;
                roar.SetActive(false);
            }
            if(Vector2.Distance(transform.position, target.position) <= attackDistance) //Start attacking once the player enters sufficient range
            {
                isAttacking = true;
                roar.SetActive(false);
            }
        }
        if (isChasing == false && isAttacking == false) //Set idle
        {
            anim.SetTrigger("isIdle");
            if (Vector2.Distance(transform.position, target.position) < chaseDistance) //Chase player once player enters within range
            {
                isChasing = true;
            }
        }

        if (isAttacking == true)
        {
            //Initiate attack
            Attack();
            isChasing = false;
            if (Vector2.Distance(transform.position, target.position) > attackDistance) //Stop attacking
            {
                isChasing = true;
                isAttacking = false;
            }
        }
    }

    void Attack()
    {
        anim.SetTrigger("isAttacking");
    }
}
