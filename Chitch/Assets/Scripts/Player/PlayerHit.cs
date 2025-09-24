using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //When hitting objects with these tags, play these functions
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Monster>().OnHit();
        }
        if (collision.CompareTag("Breakable"))
        {
            collision.GetComponent<Breakable>().OnHit();
        }
    }
}
