using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PointerDownReplay()
    {
        SceneManager.LoadScene("Placeholder"); //Load placeholder scene (the one with player, UI and camera) upon button click
    }
}
