using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    private GameObject persist;

    void Start()
    {
        persist = GameObject.FindWithTag("Persist");
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.tag == "Player")
        {
            StartCoroutine(Win());
        }
    }

    IEnumerator Win()
    {
        //Send to win scene, and destroy DontDestroyOnLoad components so there wouldn't be duplicate issues
        Destroy(persist);
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene("Win");
    }
}
