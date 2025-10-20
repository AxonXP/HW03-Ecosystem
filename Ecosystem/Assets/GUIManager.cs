using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GUIManager : MonoBehaviour
{
    [SerializeField] GameObject pauseObject;
    [SerializeField] GameObject itemPickupObject;
    [SerializeField] GameObject GUIMainObject;


    public void PauseGame()
    {
        if (pauseObject != null)
            pauseObject.SetActive(true);

        Time.timeScale = 0f;
        MainGUIInteration(false);
        //SetGUIInteractable(false);
    }

    public void ResumeGame()
    {
        if (pauseObject != null)
            pauseObject.SetActive(false);

        Time.timeScale = 1f;
        MainGUIInteration(true);

        //SetGUIInteractable(true);
    }

    public void ItemPickupStart(ItemPickUp item)
    {
        if (itemPickupObject != null)
            itemPickupObject.SetActive(true);

        itemPickupObject.transform.Find("DragItem").transform.Find("Visual").GetComponent<Image>().sprite = item.Image1;

        itemPickupObject.transform.Find("DragItem").GetComponent<UIDragItem>().itemPicked = item;

        Time.timeScale = 0f;
        MainGUIInteration(false);

        //SetGUIInteractable(false);
    }

    public void ItemPickupFinish()
    {
        if (itemPickupObject != null)
            itemPickupObject.SetActive(false);

        Time.timeScale = 1f;
        MainGUIInteration(true);

        //SetGUIInteractable(true);
    }

    public void MainGUIInteration(bool active)
    {
        DynamicJoystick[] joysticks = FindObjectsByType<DynamicJoystick>(FindObjectsSortMode.None);
        foreach (DynamicJoystick joystick in joysticks)
        {
            if (joystick.type == "move" || joystick.type == "primary" || joystick.type == "secondary")
            {
                joystick.enabled = active;
            }
        }
        GameObject.Find("Interact").GetComponent<Button>().gameObject.SetActive(active);
    }
}
