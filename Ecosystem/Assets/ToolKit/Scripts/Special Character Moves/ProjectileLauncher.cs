using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private GameObject gm_projectile; // The projectile prefab
    [SerializeField] public Transform m_spawnPosition; // The spawn position of the projectile
    [SerializeField] private float m_launchForce = 10f; // Force with which the projectile is launched

    // Finds the X and Y components of the given angle
    Vector2 CalculateAngleComponents(float angle)
    {
        float t_y = Mathf.Sin(Mathf.Deg2Rad * angle);
        float t_x = Mathf.Cos(Mathf.Deg2Rad * angle);
        return new Vector2(t_x, t_y);
    }

    // Launches a projectile with specified force and direction components
    public void CreateProjectile(float p_xDir, float p_yDir)
    {
        // Calculate direction
        Vector2 direction = new Vector2(p_xDir, p_yDir).normalized;

        // Instantiate projectile
        GameObject projectile = Instantiate(gm_projectile, m_spawnPosition.position, Quaternion.identity);

        // Adjust rotation to match direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.Euler(0, 0, angle);

        // Assign direction and force to the projectile script
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.m_direction = direction;
        }
        Rigidbody2D projectileRB = projectile.GetComponent<Rigidbody2D>();
        if (projectileRB != null)
        {
            projectileRB.AddForce(direction * m_launchForce, ForceMode2D.Impulse);
        }
    }

    // Launches a projectile with specified force and angle
    public void CreateProjectile(float p_angle)
    {
        Vector2 direction = CalculateAngleComponents(p_angle);
        CreateProjectile(direction.x, direction.y);
    }
}
