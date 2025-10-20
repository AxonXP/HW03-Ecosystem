using UnityEngine;

public class UIDropZone : MonoBehaviour
{
    public enum ZoneType { Primary, Secondary, Trash, Drop, Store }
    public ZoneType zoneType;
    private Animator animator;

    GameObject player;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    public void SetHover(bool isHovering)
    {
        if (animator != null)
            animator.SetBool("hover", isHovering);
    }

    public void OnItemDropped(UIDragItem item, ItemPickUp pickupobj)
    {
        switch (zoneType)
        {
            case ZoneType.Primary:
                EquipPrimary(item.objectID, pickupobj);
                break;
            case ZoneType.Secondary:
                EquipSecondary(item.objectID, pickupobj);
                break;
            case ZoneType.Trash:
                DeleteItem(item.objectID, pickupobj);
                break;
            case ZoneType.Drop:
                DropItem(item.objectID, pickupobj);
                break;
            case ZoneType.Store:
                StoreItem(item.objectID, pickupobj);
                break;
        }
        // Finish item pickup UI
        GUIManager gui = GameObject.Find("GUIManager")?.GetComponent<GUIManager>();
        if (gui != null)
        {
            gui.ItemPickupFinish();
        }
    }

    void EquipPrimary(string id, ItemPickUp pickupobj) 
    {
        Debug.Log($"Equipped {id} as primary.");
        player.GetComponent<ScriptBasedAttacking>().ChangeWeapon(pickupobj.prefabUsingItem, "primary");
    }
    void EquipSecondary(string id, ItemPickUp pickupobj) 
    {
        Debug.Log($"Equipped {id} as secondary.");
        player.GetComponent<ScriptBasedAttacking>().ChangeWeapon(pickupobj.prefabUsingItem, "secondary");

    }
    void DeleteItem(string id, ItemPickUp pickupobj) { Debug.Log($"Deleted {id}"); }
    void DropItem(string id, ItemPickUp pickupobj) { Debug.Log($"Dropped {id}"); }
    void StoreItem(string id , ItemPickUp pickupobj) { Debug.Log($"Stored {id}"); }
}
