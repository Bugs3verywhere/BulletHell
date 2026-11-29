using System.Collections.Generic;

public class AngryAngerState : AngerState
{
    protected override void InitialiseState(AngerStateManager anger, Health enemyHealth)
    {
        projectileSpeed = 7.5f;

        availableAttackPatterns = new List<AttackPattern>()
        {
            new FanAttack(anger.objectPooler, projectileSpeed, 0.25f),
            new DoubleSpiralAttack(anger.objectPooler, projectileSpeed),
            new HealingAttack(anger.objectPooler),
            new TargetedAttack(anger.objectPooler, projectileSpeed, anger.player),
            new RandomAttack(anger.objectPooler, projectileSpeed),
            new RingAttack(anger.objectPooler, projectileSpeed, 0.25f)
        };

        attackDuration = 0.1f;
        teleDuration = 1f;
        restDuration = 1f;
        switchDuration = 2f;

        healthGate = 800;
    }

    public override void SwitchState(AngerStateManager anger)
    {
        anger.SwitchState(anger.desperateState);
    }
}
