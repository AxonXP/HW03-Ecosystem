using UnityEngine;
using SaintsField;
using SaintsField.Playa;

public class GeneratorCell : Cell
{
    [LayoutEnd]
    [LayoutStart("Generator Specific", ELayout.FoldoutBox)]

    public float secondsBetweenFoodSpawn;
    private float secondsBetweenFoodSpawnTimer;
    public GameObject foodPrefab;
    public float foodBurstForce;

    void Update()
    {
        secondsBetweenFoodSpawnTimer -= Time.deltaTime; // timer
        if (secondsBetweenFoodSpawnTimer < 0) // when it should spawn food
        {
            secondsBetweenFoodSpawnTimer = secondsBetweenFoodSpawn; // reset timer
            GameObject newFood = Instantiate(foodPrefab, transform.position, Quaternion.identity); // instantiate
            Vector2 randomVectorDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)); // make random vector2
            newFood.GetComponent<Rigidbody2D>().AddForce(foodBurstForce * randomVectorDirection, ForceMode2D.Impulse); // shoot the food in rand dir
        }
        MetabolicUpdate();
    }

    void FixedUpdate()
    {
        Vector2 randomVectorDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)); // make random vector2
        R.rb.AddForce(randomVectorDirection * M.moveSpeed, ForceMode2D.Force);
    }
}
