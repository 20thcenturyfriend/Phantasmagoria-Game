using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    #region variables
    public float speed;

    public bool isAlive;
    private bool moveLeft;
    private bool moveRight;
    private float horizontalMove;

    private bool moveUp;
    private bool moveDown;
    private float verticalMove;

    private Rigidbody2D rb;

    public int maxHp = 100;
    public int currentHp;

    public int maxHunger = 100;
    public int currentHunger;

    public float currentHungerTime = 0;
    public float hungerDrainInterval = 5f;
    public int hungerDrainAmount = 1;

    public float currentHpTime = 0;
    public float hpDrainInterval = 1.5f;
    public int hpDrainAmount = 20;

    Animator anim;

    public bool faceU;
    public bool faceD;
    public bool faceL;
    public bool faceR;

    public float kbForce;
    public bool kbActive;
    public bool KnockFromRight;

    public GameObject footsteps;
    public AudioClip swish;
    public GameObject persist;
    #endregion

    void Start()
    {
        anim = this.GetComponent<Animator>();

        rb = GetComponent<Rigidbody2D>();

        isAlive = true;
        moveLeft = false;
        moveRight = false;

        moveUp = false;
        moveDown = false;

        faceU = false;
        faceD = true;
        faceL = false;
        faceR = false;

        currentHp = maxHp;
        currentHunger = maxHunger;

        footsteps.SetActive(false);
    }

    #region inputs
    //Play animation based on player's positions, play footsteps sounds when walking
    public void PointerDownLeft()
    {
        anim.SetFloat("Horizontal", -1f);
        anim.SetFloat("Vertical", 0f);
        anim.SetBool("isMoving", true);
        moveLeft = true;

        faceU = false;
        faceD = false;
        faceL = true;
        faceR = false;

        Footsteps();
    }
    public void PointerUpLeft()
    {
        anim.SetFloat("Horizontal", -1f);
        anim.SetFloat("Vertical", 0f);
        anim.SetBool("isMoving", false);
        moveLeft = false;

        StopFootsteps();
    }

    public void PointerDownRight()
    {
        anim.SetFloat("Horizontal", 1f);
        anim.SetFloat("Vertical", 0f);
        anim.SetBool("isMoving", true);
        moveRight = true;

        faceU = false;
        faceD = false;
        faceL = false;
        faceR = true;

        Footsteps();
    }
    public void PointerUpRight()
    {
        anim.SetFloat("Horizontal", 1f);
        anim.SetFloat("Vertical", 0f);
        anim.SetBool("isMoving", false);
        moveRight = false;

        StopFootsteps();
    }

    public void PointerDownUp()
    {
        anim.SetFloat("Horizontal", 0f);
        anim.SetFloat("Vertical", 1f);
        anim.SetBool("isMoving", true);
        moveUp = true;

        faceU = true;
        faceD = false;
        faceL = false;
        faceR = false;

        Footsteps();
    }
    public void PointerUpUp()
    {
        anim.SetFloat("Horizontal", 0f);
        anim.SetFloat("Vertical", 1f);
        anim.SetBool("isMoving", false);
        moveUp = false;

        StopFootsteps();
    }

    public void PointerDownDown()
    {
        anim.SetFloat("Horizontal", 0f);
        anim.SetFloat("Vertical", -1f);
        anim.SetBool("isMoving", true);
        moveDown = true;

        faceU = false;
        faceD = true;
        faceL = false;
        faceR = false;

        Footsteps();
    }
    public void PointerUpDown()
    {
        anim.SetFloat("Horizontal", 0f);
        anim.SetFloat("Vertical", -1f);
        anim.SetBool("isMoving", false);
        moveDown = false;

        StopFootsteps();
    }
    #endregion

    #region attacks
    public void PointerDownAttack()
    {
        //Attack animation
        AudioSource.PlayClipAtPoint(swish, this.transform.position);
        anim.SetBool("isAttacking", true);
        if (faceU == true)
        {
            anim.SetBool("attackU", true);
            anim.SetBool("attackD", false);
            anim.SetBool("attackL", false);
            anim.SetBool("attackR", false);
        }
        else if (faceD == true)
        {
            anim.SetBool("attackU", false);
            anim.SetBool("attackD", true);
            anim.SetBool("attackL", false);
            anim.SetBool("attackR", false);
        }
        else if (faceL == true)
        {
            anim.SetBool("attackU", false);
            anim.SetBool("attackD", false);
            anim.SetBool("attackL", true);
            anim.SetBool("attackR", false);
        }
        else if (faceR == true)
        {
            anim.SetBool("attackU", false);
            anim.SetBool("attackD", false);
            anim.SetBool("attackL", false);
            anim.SetBool("attackR", true);
        }
    }
    public void PointerUpAttack()
    {
        anim.SetBool("isAttacking", false);
        anim.SetBool("attackU", false);
        anim.SetBool("attackD", false);
        anim.SetBool("attackL", false);
        anim.SetBool("attackR", false);
    }
    #endregion

    void Update()
    {
        MovePlayer();
        if (currentHunger > 0)
        {
            //Reduce hunger overtime
            //Everytime hunger time reaches 0, reduce hunger value
            currentHungerTime -= Time.deltaTime;
            if (currentHungerTime > 0)
            {
                return;
            }
            AddHunger(-hungerDrainAmount);
            if (currentHunger > 0)
            {
                currentHungerTime = hungerDrainInterval;
            }
        }
        else
        {
            //When hunger reaches 0, begin subtracting player health
            currentHpTime -= Time.deltaTime;
            if (currentHpTime > 0)
            {
                return;
            }
            AddHp(-hpDrainAmount); 
            if (currentHp <= 0) //Kill player
            {
                Die();
            }
            else
            {
                currentHpTime = hpDrainInterval;
            }
        }
    }

    private void MovePlayer()
    {
        if (isAlive)
        {
            if (moveLeft)
            {
                horizontalMove = -speed;
            }
            else if (moveRight)
            {
                horizontalMove = speed;
            }
            else if (moveUp)
            {
                verticalMove = speed;
            }
            else if (moveDown)
            {
                verticalMove = -speed;
            }
            else
            {
                horizontalMove = 0;
                verticalMove = 0;
            }
        }
    }

    private void FixedUpdate()
    {
        if(kbActive == false)
        {
            rb.velocity = new Vector2(horizontalMove, verticalMove);
        }
        else
        {
            //Kockback when player takes damage from enemies, triggered in other scripts
            if(KnockFromRight == true)
            {
                rb.velocity = new Vector2(-kbForce, 0);
            }
            if(KnockFromRight == false)
            {
                rb.velocity = new Vector2(kbForce, 0);
            }
            kbActive = false;
        }
    }

    public void TakeDamage(int damage)
    {
        //Take in damage values
        currentHp -= damage;
        if (currentHp <= 0)
        {
            Die();
        }
    }

    //Stat updates
    public void AddHp(int hpAmount)
    {
        currentHp += hpAmount;
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);
    }

    public void AddHunger(int hungerAmount)
    {
        currentHunger += hungerAmount;
        currentHunger = Mathf.Clamp(currentHunger, 0, maxHunger);
    }

    public void AddSpeed(int speedAmount)
    {
        speed += speedAmount;
    }
    void Die()
    {
        SceneManager.LoadScene("GameOver");
        Destroy(persist); //Destroy DontDestroyOnLoad components so there wouldn't be duplicate issues
    }

    //Footsteps sound
    void Footsteps()
    {
        footsteps.SetActive(true);
    }

    void StopFootsteps()
    {
        footsteps.SetActive(false);
    }
}
