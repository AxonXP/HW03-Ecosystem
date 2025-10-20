using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{

    public List<GameObject> UI = new List<GameObject>();
    public MenuManager menuManager;

    void Start()
    {
        menuManager = FindAnyObjectByType<MenuManager>();
        for (int i = 0; i < UI.Count; i++)
        {
            UI[i].gameObject.active = false;
        }
    }
    public void SettingsOpened()
    {
        for (int i = 0; i < UI.Count; i++)
        {
            UI[i].gameObject.active = true;
        }
        menuManager.DisableAllButtons();
    }

    public void SettingsClosed()
    {
        for (int i = 0; i < UI.Count; i++)
        {
            UI[i].gameObject.active = false;
        }
        GetComponent<Animator>().SetTrigger("Close");
        menuManager.EnableAllButtons();
    }
}
