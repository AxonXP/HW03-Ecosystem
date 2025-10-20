using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponItemSO : ScriptableObject
{
    public string itemID = "test_weapon_id";
    public string itemName = "Test Weapon Name";
    public string itemDescription = "Test Weapon Description";

    public Sprite itemAppearance;
}
