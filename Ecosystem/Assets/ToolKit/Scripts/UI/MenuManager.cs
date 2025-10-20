using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public List<Button> buttons = new List<Button>(); 

    public string playScene;

    public bool SEPERATE_SETTINGS_SCREEN = false;
    public string settingsScene;

    public Animator card;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && SceneManager.GetActiveScene().name == "End")
        {
            SceneManager.LoadScene("Start");
        }
        if (Input.GetKeyDown(KeyCode.Space) && SceneManager.GetActiveScene().name == "Start")
        {
            SceneManager.LoadScene("2D Fighting Platformer");
        }
    }

    public void ButtonHover(int num)
    {
        if(num == 1)
        {
            card.SetTrigger("Rock");
        }
        else if(num == 2)
        {
            card.SetTrigger("Paper");
        }
        else
        {
            card.SetTrigger("Scissors");
        }
    }

    public void DisableAllButtons()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].interactable = false;
        }
    }

    public void EnableAllButtons()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].interactable = true;
        }
    }

    public void ClickPlay()
    {
        SceneManager.LoadScene(playScene);
    }

    public void ClickSettings()
    {
        if (SEPERATE_SETTINGS_SCREEN)
        {
            SceneManager.LoadScene(settingsScene);
        }
        else
        {
            card.SetTrigger("Open");
        }
    }

    public void ClickQuit()
    {
        Application.Quit();
    }

    
}
