using UnityEngine;

using DamageSystem;

public class PlayerDamageBody : DamageBody
{
    private PlayerShipState playerShipState;

    protected override void OnEnable()
    {
        base.OnEnable();
        playerShipState = FindObjectOfType<PlayerShipState>();
    }

    public override bool TakeDamage(DamageBundle damageBundle, out bool killed)
    {
        killed = false;
        if (playerShipState == null || damageBundle == null || !damageBundle.Legitime
            || KeyDamage == DamageKey.Unvulnerable
            || (damageBundle.damageKey != KeyDamage && damageBundle.damageKey != DamageKey.Everything))
            return false;

        return playerShipState.TakeDamage(damageBundle, out killed);
        // bool canStun = PlayerShipData.ShieldPoints == 0 && PlayerShipData.DamageBuffers == 0;
        // bool accepted = PlayerShipData.TakeDamage(damageBundle, out killed);
        // DamageBuffers = PlayerShipData.DamageBuffers;
        // if (accepted && !killed && canStun && damageBundle.stunAmount > 0f)
        //     TakeStun(damageBundle.stunAmount * damageBundle.cycles);
        // return accepted;
    }

    public override int DamageBuffers
    {
        get => PlayerShipData.DamageBuffers;
        set
        {
            base.DamageBuffers = Mathf.Max(0, value);
            PlayerShipData.DamageBuffers = Mathf.Max(0, value);
        }
    }

    public override int StructuralDamage
    {
        get => PlayerShipData.StructuralDamage;
        protected set => PlayerShipData.StructuralDamage = value;
    }

    public override int CurrentMaxHitPoints => PlayerShipData.CurrentMaxHP;

    // public override void TakeDamage(int damage)
    // {
    //     PlayerShipData.TakeDamage(damage);
    // }

    public override void GetShield(int shieldPoints)
    {
        PlayerShipData.GetShield(shieldPoints);
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (Hover || other.GetComponent<Hover>() != null)
            return;

        DamageBody damageBody = other.GetComponent<DamageBody>();

        if ((damageBody == null) || (damageBody.KeyDamage == _damageKey) || (damageBody.KeyDamage == DamageSystem.DamageKey.Unvulnerable))
            return;

        int otherHP = damageBody.HitPoints;

        if (damageBody.RamReady && (damageBody.GetType() != typeof(AsteroidBody)))
        {
            PlayerRamsHandler.TryRam();
            damageBody.TakeDamage(new DamageBundle
            {
                damageValue = PlayerRamsHandler.DecadesBlockForRam * 10,
                damageTag = DamageTag.Ram,
                ignoreOneShotProtection = true
            }, out bool killed);
            return;
        }

        if (PlayerShipData.Invulnerable)
            return;

        int damageToEnemy = Mathf.Min(PlayerShipData.HitPoints, RR.GetInt(RuntimeStat.PlayerMaxContactDamage));

        damageBody.TakeDamage(new DamageBundle
        {
            damageValue = damageToEnemy,
            damageTag = DamageTag.Contact
        }, out bool killedE);

        TakeDamage(new DamageBundle
        {
            damageValue = otherHP,
            damageTag = DamageTag.Contact
        }, out bool killedP);
        ModuleEventBus.RaisePlayerCollided();
    }

}
