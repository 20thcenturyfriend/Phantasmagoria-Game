using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePrev : MonoBehaviour
{
    public Animator transition;

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.tag == "Player")
        {
            StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex - 1)); //Load previous scene in build settings upon collision with player
        }
    }

    IEnumerator LoadLevel(int levelIndex)
    {
        transition.SetTrigger("Start"); //Begin transition animation
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(levelIndex);

    }
}
