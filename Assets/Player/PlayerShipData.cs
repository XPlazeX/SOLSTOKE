using UnityEngine;
using DamageSystem;

public class PlayerShipData : MonoBehaviour
{
    public delegate void playerAction();

    public static event playerAction PlayerDeath;
    public static event healthOperation TakeArmorDamage;
    public static event healthOperation TakeHealthDamage;
    public static event healthOperation TakeAnyDamage;
    public static event healthOperation ChangeHealth;
    public static event healthOperation ChangeArmor;

    public static int HitPoints 
    {
        get {return _hitPoints;} 
        
        private set 
        {
            _hitPoints = value;
            CheckState();
            // _playerUI.ChangeHP(_hitPoints, (float)_hitPoints / _hpCap);
            ChangeHealth?.Invoke(value);
        }
    }
    // public static int ArmorPoints
    // {
    //     get {return _armorPoints;} 
        
    //     private set 
    //     {
    //         if (!Armoring && value >= _armorPoints)
    //             return;

    //         _armorPoints = value;
    //         CheckState();
    //         // _playerUI.ChangeARM(_armorPoints, (float)_armorPoints / _hpCap);
    //         ChangeArmor?.Invoke(value);
    //     }
    // }
    public static int ShieldPoints
    {
        get {return _shieldPoints;}
        set {
            if (value == 0 && _shieldPoints > 0)
                BreakShield();

            _shieldPoints = value;
        }
    }
    public static bool Invulnerable {get; private set;} = false;
    // public static bool Hover {get; set;} = false;
    public static bool Active {get; private set;} = false;
    // public static bool Armoring {get; private set;} = true;
    public static bool CriticalState {get; private set;} = false;
    public static int CriticalStateBorder => RR.GetInt(RuntimeStat.CriticalHealthCap);
    public static int MaxHP => _hpCap;
    public static bool OneShotProtection {get; private set;} = true;
    public static float GameTimerBuffer {get; private set;} = 0f;
    public static int DamageBuffers {get; set;}
    public static int StructuralDamage {get; internal set;}
    public static int CurrentMaxHP => Mathf.Max(0, _hpCap - StructuralDamage);

    private static int _hitPoints;
    // private static int _criticalStateBorder = 15;
    private static int _armorPoints;
    private static int _shieldPoints;
    private static int _hpCap;
    private static int _armorCap;
    // private static PlayerUI _playerUI;
    private static ShieldComponent _shield;
    private static bool _initialized;

    public void Initialize(int hp, int arm, int shipID)
    {
        // _playerUI = SceneStatics.UICore.GetComponent<PlayerUI>();
        // _playerUI.ToggleShield(false);
        // ArmorPoints = 0;

        // Armoring = true;
        Invulnerable = false;
        Active = true;
        // Hover = false;
        // _criticalStateBorder = 15;
        OneShotProtection = true;
        GameTimerBuffer = 0f;
        DamageBuffers = 0;
        StructuralDamage = 0;

        GameSessionSave save = GameSessionInfoHandler.GetSessionSave();
        
        _hpCap = hp;
        _armorCap = arm;

        // CheckOtherShip(hp, arm, shipID);

        // _playerUI.MaxHP = _hpCap;

        // ArmorPoints = arm;
        VictoryHandler.LevelVictored += WriteSaveData;

        _initialized = true;
    }
    private void OnDisable() {
        if (!_initialized) return;

        VictoryHandler.LevelVictored -= WriteSaveData;
        _initialized = false;
    }

    // private void CheckOtherShip(int startHP, int startArm, int shipID)
    // {
    //     GameSessionSave save = GameSessionInfoHandler.GetSessionSave();

    //     if (save.SessionInitialized && save.ShipModel != shipID)
    //     {
    //         _hpCap = startHP;
    //         HitPoints = _hpCap;
    //         WriteSaveData();
    //         return;
    //     }

    //     if (save.SessionInitialized)
    //     {
    //         _hpCap = save.MaxHealth;
    //         HitPoints = save.HealthPoints;
    //     } 
    //     else 
    //     {
    //         HitPoints = _hpCap;
    //         WriteSaveData();
    //     }
    // }

    // public static void LoadHealth()
    // {
    //     GameSessionSave save = GameSessionInfoHandler.GetSessionSave();
    //     HitPoints = save.HealthPoints;
    // }

    // public static void TakeDamage(int damage)
    // {
    //     if ((damage <= 0) || (Invulnerable) || (SceneStatics.GameTimer - GameTimerBuffer < ShipStats.GetValue("UnvulnerableTimeAfterDamage")))
    //         return;

    //     TakeDamageCycle(damage, null);
    // }

    public static bool TakeDamage(DamageBundle damageBundle, out bool killed)
    {
        killed = false;
        if (damageBundle == null || !damageBundle.Legitime || !Active || Invulnerable
            || (damageBundle.damageKey != DamageKey.Player && damageBundle.damageKey != DamageKey.Everything))
            return false;

        if (damageBundle.damageValue > 0 && SceneStatics.GameTimer - GameTimerBuffer < ShipStats.GetValue("UnvulnerableTimeAfterDamage"))
            return false;

        for (int i = 0; i < damageBundle.cycles; i++)
        {
            if (damageBundle.damageValue > 0)
            {
                if (DamageBuffers > 0)
                {
                    DamageBuffers--;
                    continue;
                }
                bool shielded = ShieldPoints > 0;
                TakeDamageCycle(damageBundle.damageValue, damageBundle);
                if (!Active)
                {
                    killed = true;
                    return true;
                }
                if (shielded)
                    continue;
            }

            StructuralDamage = Mathf.Clamp(StructuralDamage + damageBundle.structuralDamage, 0, _hpCap);
            if (damageBundle.regeneratingValue > 0)
            {
                if (HitPoints >= CurrentMaxHP && StructuralDamage > 0)
                    StructuralDamage = Mathf.Max(0, StructuralDamage - Mathf.Min(5, damageBundle.regeneratingValue));
                else
                    RegenerateHP(damageBundle.regeneratingValue);
            }
        }
        return true;
    }

    private static void TakeDamageCycle(int damage, DamageSystem.DamageBundle damageBundle)
    {

        if (GameSessionInfoHandler.GetSessionSave().NoDamage)
        {
            GameSessionSave save = GameSessionInfoHandler.GetSessionSave();
            save.NoDamage = false;
            GameSessionInfoHandler.RewriteSessionSave(save);
        }

        damage = Mathf.CeilToInt(RR.Get(RuntimeStat.TakingDamageMultiplier) * damage);
        if (damage > RR.GetInt(RuntimeStat.MaxDamageTaken))
        {
            damage = RR.GetInt(RuntimeStat.MaxDamageTaken);
        }

        GameTimerBuffer = SceneStatics.GameTimer;

        int penetration = damageBundle == null ? 0 : damageBundle.armorPenetration;
        int tempDmg = damage - Mathf.Max(0, ShipStats.GetIntValue("BlockArmor") - penetration);

        if (tempDmg < 1)
            tempDmg = 1;
        else if (tempDmg >= 100)
        {
            Unlocks.NewUnlock(923);
        }

        TakeAnyDamage?.Invoke(tempDmg);

        if (ShieldPoints != 0)
        {
            if (damageBundle != null)
            {
                ShieldPoints = Mathf.Max(0, ShieldPoints - Mathf.CeilToInt(damage * damageBundle.shieldDamageMultiplier));
                if (ShieldPoints > 0)
                    // _shield?.UpdateSP(ShieldPoints);
                // _playerUI.SetShieldPoints(ShieldPoints);
                return;
            }
            tempDmg = damage - ShieldPoints;

            if (tempDmg >= 0)
                ShieldPoints = 0;

            else
            {
                ShieldPoints = -tempDmg;
                // _shield.UpdateSP(ShieldPoints);

                // _playerUI.SetShieldPoints(ShieldPoints);
                return;
            }
        }

        if (tempDmg == 0)
            return;

        if (damageBundle != null)
            tempDmg += StructuralDamage;

        // _playerUI.PlayTakingDamage(tempDmg, damage - tempDmg);

        // int lastARM = ArmorPoints - Mathf.CeilToInt((tempDmg));

        // if (lastARM >= 0) // урон по ХП не прошёл
        // {
        //     TakeArmorDamage?.Invoke(ArmorPoints - lastARM);
        //     SetArmorPoints(lastARM);
        // }
        // else // урон по ХП прошёл
        // {
        //     if (ArmorPoints > 0)
        //     {
        //         TakeArmorDamage?.Invoke(ArmorPoints);
        //         SetArmorPoints(0);
        //         // armor break
        //     }

        //     TakeHealthDamage?.Invoke(-lastARM);

        //     SetHitPoints(HitPoints + lastARM, damageBundle != null && damageBundle.ignoreOneShotProtection);
        // }
    }

    // public static void SetCriticalBorder(int newValue)
    // {
    //     // _criticalStateBorder = newValue;
    //     SetHitPoints(HitPoints);
    // }

    public static void ToggleOneShotProtection(bool tog)
    {
        OneShotProtection = tog;
    }

    private static void SetHitPoints(int newValue, bool ignoreOneShotProtection = false)
    {
        if (!Active)
            return;
            
        if (newValue > CurrentMaxHP)
            newValue = CurrentMaxHP;

        if (newValue == 0 && ignoreOneShotProtection)
            newValue = -1;

        if ((OneShotProtection && !ignoreOneShotProtection && (HitPoints >= CriticalStateBorder) && (newValue <= 0)) || newValue == 0)
        {
            ParryingHandler.ConstParry();
            HitPoints = 0;
        }
        else
            HitPoints = newValue;

        if (HitPoints < 0)
        {
            HitPoints = -1;
            Death();
        }
    }

    // private static void SetArmorPoints(int newValue)
    // {
    //     if (newValue > _armorCap)
    //         newValue = _armorCap;

    //     ArmorPoints = newValue;
    // }

    // public static void UpgradeArmor(int additiveArmorCap, int additiveValue)
    // {
    //     _armorCap += additiveArmorCap;
    //     ArmorPoints = Mathf.Clamp(ArmorPoints + additiveValue, 0, _armorCap);
    // }

    // public static void BreakArmoring()
    // {
    //     Armoring = false;
    //     _armorCap = 0;
    //     ArmorPoints = 0;
    // }

    // public static void BreakArmor()
    // {
    //     ArmorPoints = 0;
    // }

    // public static void RegenerateArmor(int addingValue)
    // {
    //     ArmorPoints += addingValue;

    //     if (ArmorPoints >= _armorCap)
    //         ArmorPoints = _armorCap;
    // }

    public static void RegenerateHP(int addingValue)
    {
        if (HitPoints >= CurrentMaxHP)
            return;

        // if (_playerUI != null)
        //     _playerUI.PlayRecuperation();

        SetHitPoints(HitPoints + addingValue);

        if (VictoryHandler.LevelVictoried)
        {
            WriteSaveData();
        }
    }

    public static void ConsumeHP(int takingValue)
    {
        //_playerUI.PlayTakingDamage(1, 0);

        SetHitPoints(HitPoints - takingValue);
    }

    public static void GetShield(int shieldPoints)
    {
        if (!Active)
            return;

        if (_shield != null)
            BreakShield();

        if (shieldPoints == 0)
        {
            //print("noneShield");
            return;
        }
        
        _shield = ShieldDistributor.SpawnShield(Player.PlayerTransform, shieldPoints);
        ShieldPoints = shieldPoints;

        // _playerUI.ToggleShield(true);
        // _playerUI.SetShieldPoints(ShieldPoints);
    }

    private static void BreakShield()
    {
        // if (_shield != null)
        //     _shield.BreakShield();
        _shield = null;
        // _playerUI.ToggleShield(false);
    }

    private static void CheckState()
    {
        if ((HitPoints <= CriticalStateBorder) && !CriticalState)
        {
            TimeHandler.CriticalState = true;
            CriticalState = true;
            // _playerUI.SetCriticalState(true);

            if (!OneShotProtection || !ParryingHandler.Initialized)
                return;

            ParringObject exp = ParryingHandler.GetParringObject(1);
            exp.transform.position = Player.PlayerTransform.position;
        }
        // else if ((HitPoints + ArmorPoints >= CriticalStateBorder) && CriticalState)
        // {
        //     TimeHandler.CriticalState = false;
        //     CriticalState = false;
        //     // _playerUI.SetCriticalState(false);
        // }
    }

    public static void MultiplyHP(float multiplier)
    {
        print($"multipliying HP ({multiplier}) from {_hpCap} to {Mathf.CeilToInt(_hpCap * multiplier)}");
        _hpCap = Mathf.CeilToInt(_hpCap * multiplier);
        HitPoints = Mathf.CeilToInt(HitPoints * multiplier);

        // _playerUI.MaxHP = _hpCap;
    }

    // public static void MultiplyARM(float multiplier)
    // {
    //     print($"multipliying ARM ({multiplier}) from {_armorCap} to {Mathf.CeilToInt(_armorCap * multiplier)}");
    //     _armorCap = Mathf.CeilToInt(_armorCap * multiplier);
    //     // ArmorPoints = Mathf.CeilToInt(ArmorPoints * multiplier);
    // }

    private static void ToggleInvulnerability(bool tog)
    {
        Invulnerable = tog;
    }

    public static void TryToggleInvulnerability(bool tog)
    {
        ToggleInvulnerability(tog);
    }

    public static void DeactivateAllBindedSystems()
    {
        print("---Deactivate all binded systems to PlayerShip data");
        Active = false;
        // PlayerController.CanControl = false;
        ToggleInvulnerability(true);

        //PlayerDeath?.Invoke();
    }

    private static void Death()
    {
        ReviveManager.TryRevive();

        DeactivateAllBindedSystems();
        PlayerDeath?.Invoke();
        // SceneStatics.UICore.GetComponent<DeathUIHandler>().Death();
    }

    private static void WriteSaveData()
    {
        GameSessionSave save = GameSessionInfoHandler.GetSessionSave();
        save.HealthPoints = HitPoints;
        save.MaxHealth = _hpCap;
        //save.ArmorPart = (float)ArmorPoints / _armorCap;
        print($"---save hp : {HitPoints}");

        GameSessionInfoHandler.RewriteSessionSave(save);
    }

    #if UNITY_EDITOR
    private void Update() {
        // if (Input.GetKeyDown(KeyCode.Alpha9))
        // {
        //     TakeDamage(999);
        // }
        // if (Input.GetKeyDown(KeyCode.H))
        // {
        //     RegenerateHP(3);
        // }
        // if (Input.GetKeyDown(KeyCode.D))
        // {
        //     TakeDamage(10);
        // }
        // if (Input.GetKeyDown(KeyCode.M))
        // {
        //     TakeDamage(20);
        // }
        // if (Input.GetKeyDown(KeyCode.A))
        // {
        //     RegenerateArmor(10);
        // }
    }
    #endif

}
