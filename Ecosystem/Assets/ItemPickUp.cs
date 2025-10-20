using UnityEngine;

[CreateAssetMenu(fileName = "ItemPickUp", menuName = "Scriptable Objects/ItemPickUp")]
public class ItemPickUp : ScriptableObject
{
    public Sprite Image1;
    public Sprite Image2;

    public GameObject prefabFloorItem;
    public GameObject prefabUsingItem;
}
