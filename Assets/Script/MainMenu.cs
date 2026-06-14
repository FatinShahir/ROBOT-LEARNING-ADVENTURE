using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // You can change this in the Unity Inspector to match your exact scene name
    public string sceneName = "Level";

    public void instruction()
    {
        SceneManager.LoadScene("i1");
    }

    public void objective()
    {
        SceneManager.LoadScene("i2");
    }

    public void home()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        Application.Quit();
    }

    // Update is called once per frame
    void Update()
    {
        // Check if the 'E' key was pressed down this specific frame
        if (Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}