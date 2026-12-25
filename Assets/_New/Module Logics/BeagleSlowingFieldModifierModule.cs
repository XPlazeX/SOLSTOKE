using DamageSystem;
using UnityEngine;

public class BeagleSlowingFieldModifierModule : Module
{
    [SerializeField] private CombatTag moduleTag;
    [SerializeField] private float slowingMultiplier;
    [SerializeField] private float scaleMultiplier;
    [SerializeField] private bool addAuraDamage;
    [SerializeField] private DamageBundle initialDamageBundle;
    [SerializeField] private int additiveDamage = 0;

    public override void Load()
    {
        base.Load();

        if (moduleTag == null)
        {
            Debug.LogWarning("Assign both combat tags to AddHomingBulletsModule.", this);
            return;
        }

        CombatObjectRegistry.Current.RegisterModifier<Module>(
            this, nameof(BeagleSlowingFieldModifierModule), Modify, moduleTag);
    }

    private void Modify(Module module)
    {
        if (!(module is EnemySlowFieldModule))
        {
            Debug.LogError($"Wrong modifying module type: {module.GetType()}");
            return;
        }
        EnemySlowFieldModule esfm = (EnemySlowFieldModule)module;

        esfm.MultiplyScale(scaleMultiplier);
        esfm.MultiplySlowingMultiplier(slowingMultiplier);

        if (!addAuraDamage) return;

        StaticBullet staticBullet = esfm.GetComponent<StaticBullet>();
        if (staticBullet == null)
        {
            staticBullet = esfm.gameObject.AddComponent<StaticBullet>();
            staticBullet.ModDamageBundle(initialDamageBundle);
            staticBullet.IsAura = true;
        }

        if (esfm.TryGetComponent(out BeagleSlowingFieldVisualAdapter visualAdapter))
            visualAdapter.Bind(staticBullet);

        if (additiveDamage == 0) return;
        DamageBundle auraDmgBundle = staticBullet.DMGBundle;
        auraDmgBundle.damageValue += additiveDamage;
        staticBullet.ModDamageBundle(auraDmgBundle);
    }

}
