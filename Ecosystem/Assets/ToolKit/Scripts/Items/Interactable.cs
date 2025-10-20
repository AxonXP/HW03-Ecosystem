using UnityEngine;

public class Interactable : MonoBehaviour
{
    public Sprite Image;
    public bool CanInteract;
    public bool Hovered;

    public enum type
    {
        Weapon,
    }

    public string interactionType = "Interact";

    public virtual void Interact(InteractionManager playerManager)
    {
        print("Interacted");
    }

    public virtual void HoverChange(bool set)
    {

    }
}
