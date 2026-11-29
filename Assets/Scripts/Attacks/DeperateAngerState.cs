using System.Collections.Generic;

public class DesperateAngerState : AngerState
{
    protected override void InitialiseState(AngerStateManager anger, Health enemyHealth)
    {
        projectileSpeed = 10f;

        availableAttackPatterns = new List<AttackPattern>()
        {
            new FanAttack(anger.objectPooler, projectileSpeed, 0.125f),
            new SpiralAttack(anger.objectPooler, projectileSpeed),
            new DoubleSpiralAttack(anger.objectPooler, projectileSpeed),
            new TargetedAttack(anger.objectPooler, projectileSpeed, anger.player),
            new RandomAttack(anger.objectPooler, projectileSpeed),
            new RingAttack(anger.objectPooler, projectileSpeed, 0.125f)
        };

        attackDuration = 0.05f;
        teleDuration = 0.5f;
        restDuration = 0.5f;
        switchDuration = 0;
    }

    public override void SwitchState(AngerStateManager anger)
    {
        //potentially switch to new scene since game over?
    }
}
