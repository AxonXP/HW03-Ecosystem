using UnityEngine;
using UnityEngine.UI;

public class HoverButtonAffects : MonoBehaviour
{
    public int buttonNum = 0;
    public MenuManager menuManager = null;
    public Button button = null;
    private void Start()
    {
        button = GetComponent<Button>();
        menuManager = FindAnyObjectByType<MenuManager>();
    }

    public void callToManager()
    {
        menuManager.ButtonHover(buttonNum);
    }
}
