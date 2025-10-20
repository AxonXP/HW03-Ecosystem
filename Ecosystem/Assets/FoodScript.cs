using UnityEngine;

public class FoodScript : Entity
{
    public float amountEatsStored = 5;

    public float foodGivenPerEat;
    public float waterGivenPerEat;

    public void Consume(ref float food, ref float water) // depreciated
    {
        amountEatsStored -= 1;
        food += foodGivenPerEat;
        water += waterGivenPerEat;
    }

    public override void Interact(Platformer2DEnemyComplexAI ai)
    {
        amountEatsStored -= 1;
        ai.S.foodVal += foodGivenPerEat;
        ai.S.waterVal += waterGivenPerEat;
        if(amountEatsStored <= 0)
        {
            Destroy(this.gameObject);
        }
    }
}
