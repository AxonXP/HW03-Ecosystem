using UnityEngine;
using UnityEngine.VFX;

public class WeaponItem : Interactable
{
    GameObject inHandItem;

    [SerializeField] public ItemPickUp item;

    [SerializeField] public SpriteRenderer visual;
    [SerializeField] public SpriteRenderer hover;
    [SerializeField] public SpriteMask shadow;

    private void Start()
    {
        CanInteract = true;
        Image = item.Image1;
        visual.sprite = item.Image1;
        hover.sprite = item.Image2;
        shadow.sprite = item.Image1;
    }

    public void ChangeItem(ItemPickUp item)
    {
        Image = item.Image1;
        this.item = item;
    }

    public override void Interact(InteractionManager playerManager)
    {
        GUIManager gui = GameObject.Find("GUIManager")?.GetComponent<GUIManager>();
        if (gui != null)
        {
            gui.ItemPickupStart(item);
            Destroy(gameObject);
        }
    }

    public override void HoverChange(bool set)
    {
        hover.gameObject.SetActive(set);
    }
}
