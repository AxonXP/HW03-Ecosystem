using UnityEngine;

public class HumanBehaviour : MonoBehaviour
{
    float health;
    float energy;

    float hunger; // higher = does need food
    float thirst;

    enum goalState
    {
        findFood,
        findWater,

    }
}
