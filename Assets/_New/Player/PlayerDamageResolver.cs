using DamageSystem;
using UnityEngine;

public class PlayerDamageResolver : MonoBehaviour
{
    public float TakingDamageMultiplier => RR.Get(RuntimeStat.TakingDamageMultiplier);
    public int CriticalHealthCap => RR.GetInt(RuntimeStat.CriticalHealthCap);
    public int BlockArmor => RR.GetInt(RuntimeStat.BlockArmor);
    public float UnvulnerableTimeAfterDamage => RR.Get(RuntimeStat.UnvulnerableTimeAfterDamage);
    public int MaxDamageTaken => RR.GetInt(RuntimeStat.MaxDamageTaken);

    private float _unvulnerableTimer;

    void Update()
    {
        _unvulnerableTimer -= Time.deltaTime;
    }

    public Result TakeDamage(ShipContext shipContext, DamageBundle damageBundle)
    {
        if (damageBundle == null || !damageBundle.Legitime || !Player.Alive
            || _unvulnerableTimer > 0f
            || (damageBundle.damageKey != DamageKey.Player && damageBundle.damageKey != DamageKey.Everything))
            return Result.Unlegitime;

        int hp = shipContext.currentHp;
        int sp = shipContext.shieldPoints;
        bool killed = false;
        bool shielded = sp > 0;
        bool overcritical = hp > CriticalHealthCap;

        for (int i = 0; i < damageBundle.cycles; i++)
        {
            int dmg = damageBundle.damageValue;

            if (shielded)
            {
                dmg = Mathf.RoundToInt(damageBundle.shieldDamageMultiplier * dmg);
                sp -= dmg;
                if (sp <= 0) {sp = 0; shielded = false;}
                continue;
            }

            dmg = Mathf.RoundToInt(TakingDamageMultiplier * (dmg - Mathf.Max(0, BlockArmor - damageBundle.armorPenetration)));
            dmg = Mathf.Clamp(dmg, 1, MaxDamageTaken);

            hp = hp - dmg + damageBundle.regeneratingValue;
            if (overcritical && hp < CriticalHealthCap)
            {
                hp = CriticalHealthCap;
                overcritical = false;
                continue;
            }

            hp = Mathf.Clamp(hp, 0, shipContext.maxHP);
            if (hp <= 0 && !shipContext.isDead)
            {
                killed = true;
                break;
            }
        }

        if (hp < shipContext.currentHp)
        {
            _unvulnerableTimer = UnvulnerableTimeAfterDamage;
        }

        return new Result(true, hp, sp, killed);
    }

    public struct ShipContext
    {
        public int maxHP;
        public int currentHp;
        public int shieldPoints;
        public bool isDead;
    }

    public struct Result
    {
        public bool legitime;
        public int settingHealthPoints;
        public int settingShieldPoints;
        public bool killed;

        public Result(int hp, int sp)
        {
            legitime = true;
            settingHealthPoints = hp;
            settingShieldPoints = sp;
            killed = false;
        }

        public Result(bool leg, int hp, int sp, bool killed)
        {
            legitime = leg;
            settingHealthPoints = hp;
            settingShieldPoints = sp;
            this.killed = killed;
        }

        public static Result Unlegitime => new Result(false, -1, -1, false);
    }
}