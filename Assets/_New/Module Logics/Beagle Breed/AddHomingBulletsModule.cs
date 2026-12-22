using UnityEngine;

public class AddHomingBulletsModule : Module
{
    [SerializeField] private CombatTag attackPatternTag;
    [SerializeField] private CombatTag bulletTag;
    [SerializeField] private float addedHomingPower = 1f;

    public override void Load()
    {
        base.Load();

        if (attackPatternTag == null || bulletTag == null)
        {
            Debug.LogWarning("Assign both combat tags to AddHomingBulletsModule.", this);
            return;
        }

        CombatObjectRegistry.Current.RegisterModifier<Bullet>(
            this, nameof(AddHomingBulletsModule), AddHoming, attackPatternTag, bulletTag);
    }

    private void AddHoming(Bullet bullet)
    {
        _Homing_ homing = bullet.GetComponent<_Homing_>();
        if (homing == null)
            homing = bullet.gameObject.AddComponent<_Homing_>();

        homing.ModParams("Enemy", homing.HomingPower + addedHomingPower);
        homing.enabled = true;
    }
}
