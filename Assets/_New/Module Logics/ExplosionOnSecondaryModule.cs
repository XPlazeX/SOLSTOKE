using UnityEngine;

public class ExplosionOnSecondaryModule : Module
{
    [SerializeField] private _ExplosionBullet explosion;

    void OnEnable()
    {
        ModuleEventBus.SecondaryWeaponUsed += OnSecondaryUsed;
    }

    void OnDisable()
    {
        ModuleEventBus.SecondaryWeaponUsed -= OnSecondaryUsed;
    }

    private void OnSecondaryUsed()
    {
        explosion.SpawnExplosion(WeaponRoot.PlayerBarrels[0].position);
    }
}
