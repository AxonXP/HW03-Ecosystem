using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractionManager : MonoBehaviour
{
    public bool canInteract;
    [SerializeField] private GameObject closestItem;

    // Components
    private CircleCollider2D c_cc;
    private GameObject buttonObj;
    private Image itemVisual;
    private Button interactButton;
    private TextMeshProUGUI interactButtonText;

    private void Start()
    {
        c_cc = GetComponent<CircleCollider2D>();

        // Find button in scene by name
        buttonObj = GameObject.Find("Interact");
        if (buttonObj != null)
        {
            interactButton = buttonObj.GetComponent<Button>();
            interactButtonText = interactButton.GetComponentInChildren<TextMeshProUGUI>();
            itemVisual = buttonObj.transform.Find("HandleFront").GetComponent<Image>();
        }
        else
        {
            Debug.LogWarning("No button named 'Interact' found in the scene.");
        }

        HideButton();
    }

    private void Update()
    {
        // Update button visibility and text each frame
        if (canInteract && closestItem != null)
        {
            Interactable interactable = closestItem.GetComponent<Interactable>();
            if (interactable != null && interactable.CanInteract && canInteract)
            {
                interactable.HoverChange(true);
                interactButton.animator.SetTrigger(interactButton.animationTriggers.normalTrigger);
                ShowButton(interactable.interactionType,interactable.Image);
            }
            else
            {
                HideButton();
                interactable.HoverChange(false);

            }
        }
        else
        {
            HideButton();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        Interactable interactable = collision.GetComponent<Interactable>();
        if (interactable != null)
        {
            if (!canInteract || closestItem == null ||
                Vector2.Distance(transform.position, collision.transform.position) <
                Vector2.Distance(transform.position, closestItem.transform.position))
            {
                canInteract = true;
                if (closestItem != collision.gameObject && closestItem != null)
                {
                    closestItem.GetComponent<Interactable>().HoverChange(false);
                }
                closestItem = collision.gameObject;
                
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == closestItem)
        {
            Interactable interactable = closestItem.GetComponent<Interactable>();
            interactable.HoverChange(false);
            canInteract = false;
            closestItem = null;
        }
    }

    public void TryInteract() // from button call
    {
        if (canInteract && closestItem != null)
        {
            Interactable interactable = closestItem.GetComponent<Interactable>();
            if (interactable != null)
            {
                interactable.Interact(this);
                // Optional: hide the button after interaction
                HideButton();
            }
        }
    }

    private void ShowButton(string label, Sprite visual)
    {
        if (interactButton != null)
        {
            interactButton.gameObject.SetActive(true);
            if (interactButtonText != null)
            {
                itemVisual.sprite = visual;
                interactButtonText.text = label;
            }
        }
    }

    private void HideButton()
    {
        if (interactButton != null)
        {
            interactButton.gameObject.SetActive(false);
        }
    }
}
