using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static Unity.Cinemachine.CinemachineOrbitalTransposer;

public class ScriptBasedAttacking : MonoBehaviour
{
    DynamicJoystick js_move;
    DynamicJoystick js_primary;
    DynamicJoystick js_secondary;

    [SerializeField] Sprite movementHandle;
    [SerializeField] Sprite movementHandleHold;

    [Header("Weapon Setup")]
    [SerializeField] private GameObject weaponParent;
    [SerializeField] private JoystickWeapon primary;
    [SerializeField] private JoystickWeapon secondary;

    [Header("Attack Settings")]
    [SerializeField] private bool ON_BUTTON_RELEASE;

    public void JoystickRef(DynamicJoystick m, DynamicJoystick p, DynamicJoystick s)
    {
        js_move = m;
        js_primary = p;
        js_secondary = s;
    }

    private void Awake()
    {
        // Auto-assign any existing weapon children by name
        AutoAssignWeapons();
    }

    private void Start()
    {
        UpdateJoystickVisuals();
    }

    void UpdateJoystickVisuals()
    {
        //move.joystick = js_move;
        primary.joystick = js_primary;
        secondary.joystick = js_secondary;

        js_move.UpdateVisuals(movementHandle, movementHandleHold);
        js_primary.UpdateVisuals(primary.itemScriptableObj.Image1, primary.itemScriptableObj.Image2);
        js_secondary.UpdateVisuals(secondary.itemScriptableObj.Image1, secondary.itemScriptableObj.Image2);
    }

    /// <summary>
    /// Loops through all children under weaponParent and assigns the primary/secondary fields based on their names.
    /// Expects child.name to be exactly "primary" or "secondary" (case-insensitive).
    /// </summary>
    private void AutoAssignWeapons()
    {
        if (weaponParent == null)
        {
            Debug.LogWarning("Weapon Parent is not assigned in the inspector.");
            return;
        }

        foreach (Transform child in weaponParent.transform)
        {
            JoystickWeapon jw = child.GetComponent<JoystickWeapon>();
            if (jw == null)
                continue;

            string key = child.name.ToLower();
            if (key == "primary")
            {
                primary = jw;
            }
            else if (key == "secondary")
            {
                secondary = jw;
            }
        }
    }

    /// <summary>
    /// Processes attack input for the given slot.
    /// </summary>
    public void WeaponProcessing(bool holding, Vector2 direction, string weaponTypeName, ref JoyStickAttacking.state state)
    {
        switch (weaponTypeName.ToLower())
        {
            case "primary":
                if (primary != null)
                    primary.AttackProcessing(holding, direction, ref state);
                break;
            case "secondary":
                if (secondary != null)
                    secondary.AttackProcessing(holding, direction, ref state);
                break;
            default:
                Debug.LogWarning($"Unknown weapon type: {weaponTypeName}");
                break;
        }
    }

    public void WeaponPassiveProcessing()
    {
        primary.PassiveProcessing();
        secondary.PassiveProcessing();
    }

    /// <summary>
    /// Replaces an existing weapon in the given slot with a new prefab.
    /// Automatically renames and reassigns the slot field.
    /// </summary>
    public void ChangeWeapon(GameObject newWeaponPrefab, string weaponTypeName)
    {
        switch (weaponTypeName.ToLower())
        {
            case "primary":
                SwapWeapon(ref primary, newWeaponPrefab, "primary");
                break;
            case "secondary":
                SwapWeapon(ref secondary, newWeaponPrefab, "secondary");
                break;
            default:
                Debug.LogWarning($"Unknown weapon type: {weaponTypeName}");
                break;
        }
        UpdateJoystickVisuals();
    }

    /// <summary>
    /// Helper: destroys old child named slotName, instantiates new prefab under weaponParent, renames it, and assigns the slot.
    /// </summary>
    private void SwapWeapon(ref JoystickWeapon slot, GameObject prefab, string slotName)
    {
        if (weaponParent == null)
        {
            Debug.LogError("Weapon Parent is not assigned.");
            return;
        }

        // Destroy existing slot child
        Transform existing = weaponParent.transform.Find(slotName);
        if (existing != null)
        {
            Destroy(existing.gameObject);
        }

        // Instantiate new weapon under parent
        GameObject newObj = Instantiate(prefab, weaponParent.transform);
        newObj.name = slotName;

        // Assign the slot variable to the new JoystickWeapon component
        slot = newObj.GetComponent<JoystickWeapon>();
        if (slot == null)
        {
            Debug.LogError($"The instantiated weapon prefab '{prefab.name}' does not have a JoystickWeapon component.");
        }
    }

    public void WeaponVisibility(string weaponType, bool show)
    {
        switch (weaponType.ToLower())
        {
            case "primary":
                if (primary != null)
                    primary.ChangeVisibility(show);
                break;
            case "secondary":
                if (secondary != null)
                    secondary.ChangeVisibility(show);
                break;
            default:
                Debug.LogWarning($"Unknown weapon type: {weaponType}");
                break;
        }
    }
}
