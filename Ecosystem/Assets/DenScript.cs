using UnityEngine;

public class DenScript : Entity
{
    public override void Interact(Platformer2DEnemyComplexAI ai)
    {
        ai.S.action = Platformer2DEnemyComplexAI.Action.Resting;
        ai.S.plan = Platformer2DEnemyComplexAI.Plan.Think;
    }
}
