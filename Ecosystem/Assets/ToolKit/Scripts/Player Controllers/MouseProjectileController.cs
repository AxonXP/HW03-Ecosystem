using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseProjectileController : MonoBehaviour
{
    [HideInInspector] private ProjectileLauncher projectileLauncher; // Reference to the ProjectileLauncher
    [SerializeField] private bool FROMSPAWNPOSITION;

    [HideInInspector] private Camera mainCamera; // Reference to the main camera for screen-to-world conversion
    private void Start()
    {
        projectileLauncher = GetComponent<ProjectileLauncher>();
        if (mainCamera == null)
        {
            mainCamera = Camera.main; // Automatically find the main camera if not assigned
        }
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        // Check if the input action is performed
        if (context.performed)
        {
            Vector3 mousePosition = Mouse.current.position.ReadValue(); // Get the mouse position
            Vector3 worldPosition = mainCamera.ScreenToWorldPoint(mousePosition); // Convert to world position
            worldPosition.z = 0; // Ensure z-position is 0 for 2D

            // Calculate direction from player to the click position
            Vector2 direction = (worldPosition - projectileLauncher.transform.position).normalized;
            if (FROMSPAWNPOSITION)
                direction = (worldPosition - projectileLauncher.m_spawnPosition.transform.position).normalized;

            // Launch the projectile using the launcher
            projectileLauncher.CreateProjectile(direction.x, direction.y);
        }
    }
}
