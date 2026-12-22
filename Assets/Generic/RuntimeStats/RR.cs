using System;
using System.Collections.Generic;
using UnityEngine;

public static class RR
{
    public enum RoundMode { Floor = -1, Round = 0, Ceil = 1 }
    public enum ModifierMode { Add, Multiply, Override }

    private struct TimedModifier
    {
        public int id;
        public RuntimeStat stat;
        public ModifierMode mode;
        public float value;
        public float remainingTime;
        public int order;
    }

    private static bool _initialized;
    private static float[] _baseValues;
    private static float[] _permanentValues;
    private static float[] _computedValues;
    private static RuntimeStatGroup[] _groups;
    private static RuntimeStatDefaultsAsset _defaultsAsset;
    private static readonly Dictionary<string, RuntimeStat> _statIds = new Dictionary<string, RuntimeStat>(StringComparer.Ordinal);
    private static readonly List<string> _statNames = new List<string>();
    private static readonly List<TimedModifier> _timedModifiers = new List<TimedModifier>();
    private static int _nextModifierId = 1;

    public static event Action<RuntimeStat, float> StatChanged;
    public static RuntimeValues RuntimeValue { get; } = new RuntimeValues();
    public static bool IsInitialized => _initialized;
    public static int Count { get { EnsureInitialized(); return _computedValues.Length; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void DomainReset()
    {
        _initialized = false;
        _baseValues = null;
        _permanentValues = null;
        _computedValues = null;
        _groups = null;
        _defaultsAsset = null;
        _statIds.Clear();
        _statNames.Clear();
        _timedModifiers.Clear();
        _nextModifierId = 1;
        StatChanged = null;
    }

    public static void Initialize(RuntimeStatDefaultsAsset defaultsAsset = null)
    {
        if (defaultsAsset != null)
            _defaultsAsset = defaultsAsset;
        RuntimeStat[] stats = (RuntimeStat[])Enum.GetValues(typeof(RuntimeStat));
        int count = stats.Length;
        _baseValues = new float[count];
        _permanentValues = new float[count];
        _computedValues = new float[count];
        _groups = new RuntimeStatGroup[count];
        _statIds.Clear();
        _statNames.Clear();

        foreach (RuntimeStat stat in stats)
        {
            _statIds.Add(stat.ToString(), stat);
            _statNames.Add(stat.ToString());
        }
        // Keep names already serialized in BEACONFALL modules and pickups.
        _statIds.Add("FlatSpread", RuntimeStat.MainWeaponFlatSpread);
        _statIds.Add("MovementForesightAddition", RuntimeStat.EnemyForesightAddition);
        RuntimeStatDefaults.Apply(SetFallback);

        RuntimeStatDefaultsAsset selectedDefaults = _defaultsAsset != null
            ? _defaultsAsset
            : Resources.Load<RuntimeStatDefaultsAsset>("RuntimeStats/RR Defaults");
        if (selectedDefaults != null)
        {
            foreach (RuntimeStatDefaultsAsset.Entry entry in selectedDefaults.Entries)
            {
                if (entry == null || (int)entry.stat < 0 || (int)entry.stat >= count)
                {
                    Debug.LogWarning("RR: ignored an invalid stat in the defaults asset.");
                    continue;
                }
                SetFallback(entry.stat, entry.value, entry.group);
            }
        }

        Array.Copy(_baseValues, _permanentValues, count);
        Array.Copy(_baseValues, _computedValues, count);
        _timedModifiers.Clear();
        _nextModifierId = 1;
        _initialized = true;

        // Objects enabled before the session loader must refresh cached values too.
        for (int i = 0; i < count; i++)
            StatChanged?.Invoke((RuntimeStat)i, _computedValues[i]);
    }

    private static void SetFallback(RuntimeStat stat, float value, RuntimeStatGroup group)
    {
        _baseValues[(int)stat] = value;
        _groups[(int)stat] = group;
    }

    private static void EnsureInitialized()
    {
        if (!_initialized)
            Initialize();
    }

    private static int IndexOf(RuntimeStat stat)
    {
        EnsureInitialized();
        int index = (int)stat;
        if (index < 0 || index >= _computedValues.Length)
            throw new ArgumentOutOfRangeException(nameof(stat), stat, "Unknown runtime stat.");
        return index;
    }

    public static RuntimeStat Resolve(string name)
    {
        RuntimeStat stat;
        if (!TryResolve(name, out stat))
            throw new ArgumentException("Unknown runtime stat: " + name, nameof(name));
        return stat;
    }

    public static bool TryResolve(string name, out RuntimeStat stat)
    {
        EnsureInitialized();
        stat = default(RuntimeStat);
        return name != null && _statIds.TryGetValue(name, out stat);
    }

    public static string GetName(RuntimeStat stat) => _statNames[IndexOf(stat)];

    // Legacy AddNewStat modules can still register custom names in the same store.
    public static RuntimeStat Register(string name, float defaultValue = 1f, RuntimeStatGroup group = RuntimeStatGroup.Player)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("A stat name is required.", nameof(name));
        RuntimeStat existing;
        if (TryResolve(name, out existing))
            return existing;

        int index = _computedValues.Length;
        Array.Resize(ref _baseValues, index + 1);
        Array.Resize(ref _permanentValues, index + 1);
        Array.Resize(ref _computedValues, index + 1);
        Array.Resize(ref _groups, index + 1);
        _baseValues[index] = _permanentValues[index] = _computedValues[index] = defaultValue;
        _groups[index] = group;
        RuntimeStat stat = (RuntimeStat)index;
        _statIds.Add(name, stat);
        _statNames.Add(name);
        return stat;
    }

    public static float Get(RuntimeStat stat)
    {
        int index = IndexOf(stat);
        return _computedValues[index];
    }

    public static float GetBase(RuntimeStat stat)
    {
        int index = IndexOf(stat);
        return _baseValues[index];
    }

    public static RuntimeStatGroup GetGroup(RuntimeStat stat)
    {
        int index = IndexOf(stat);
        return _groups[index];
    }

    public static int GetInt(RuntimeStat stat, RoundMode roundMode = RoundMode.Ceil)
    {
        float value = Get(stat);
        switch (roundMode)
        {
            case RoundMode.Floor: return Mathf.FloorToInt(value);
            case RoundMode.Round: return Mathf.RoundToInt(value);
            default: return Mathf.CeilToInt(value);
        }
    }

    // Permanent changes are kept separately so expiring buffs cannot erase upgrades.
    public static void Set(RuntimeStat stat, float value)
    {
        int index = IndexOf(stat);
        _permanentValues[index] = value;
        RebuildStat(stat);
    }

    public static void Add(RuntimeStat stat, float delta)
    {
        int index = IndexOf(stat);
        _permanentValues[index] += delta;
        RebuildStat(stat);
    }

    public static void Mul(RuntimeStat stat, float multiplier)
    {
        int index = IndexOf(stat);
        _permanentValues[index] *= multiplier;
        RebuildStat(stat);
    }

    public static void SetBase(RuntimeStat stat, float value, bool alsoResetComputed = true)
    {
        int index = IndexOf(stat);
        _baseValues[index] = value;
        if (alsoResetComputed)
            Reset(stat);
    }

    public static void Reset(RuntimeStat stat)
    {
        int index = IndexOf(stat);
        _permanentValues[index] = _baseValues[index];
        RebuildStat(stat);
    }

    public static void ResetGroup(RuntimeStatGroup group)
    {
        EnsureInitialized();
        for (int i = 0; i < _computedValues.Length; i++)
            if (group == RuntimeStatGroup.All || _groups[i] == group)
                Reset((RuntimeStat)i);
    }

    public static void ResetAll() => ResetGroup(RuntimeStatGroup.All);

    public static int AddTimedModifier(RuntimeStat stat, ModifierMode mode, float value, float duration, int order = 0)
    {
        IndexOf(stat);
        if (duration <= 0f)
        {
            switch (mode)
            {
                case ModifierMode.Add: Add(stat, value); break;
                case ModifierMode.Multiply: Mul(stat, value); break;
                case ModifierMode.Override: Set(stat, value); break;
            }
            return -1;
        }

        int id = _nextModifierId++;
        _timedModifiers.Add(new TimedModifier
        {
            id = id, stat = stat, mode = mode, value = value,
            remainingTime = duration, order = order
        });
        RebuildStat(stat);
        return id;
    }

    public static bool RemoveTimedModifier(int modifierId)
    {
        EnsureInitialized();
        for (int i = 0; i < _timedModifiers.Count; i++)
        {
            if (_timedModifiers[i].id != modifierId)
                continue;
            RuntimeStat stat = _timedModifiers[i].stat;
            _timedModifiers.RemoveAt(i);
            RebuildStat(stat);
            return true;
        }
        return false;
    }

    public static void Tick(float dt)
    {
        if (dt <= 0f || float.IsNaN(dt))
            return;
        EnsureInitialized();
        HashSet<RuntimeStat> dirtyStats = null;
        for (int i = _timedModifiers.Count - 1; i >= 0; i--)
        {
            TimedModifier modifier = _timedModifiers[i];
            modifier.remainingTime -= dt;
            if (modifier.remainingTime <= 0f)
            {
                if (dirtyStats == null)
                    dirtyStats = new HashSet<RuntimeStat>();
                dirtyStats.Add(modifier.stat);
                _timedModifiers.RemoveAt(i);
            }
            else
                _timedModifiers[i] = modifier;
        }
        if (dirtyStats != null)
            foreach (RuntimeStat stat in dirtyStats)
                RebuildStat(stat);
    }

    public static void ClearTimedModifiers(RuntimeStat stat)
    {
        IndexOf(stat);
        for (int i = _timedModifiers.Count - 1; i >= 0; i--)
            if (_timedModifiers[i].stat == stat)
                _timedModifiers.RemoveAt(i);
        RebuildStat(stat);
    }

    public static void ClearAllTimedModifiers()
    {
        EnsureInitialized();
        _timedModifiers.Clear();
        for (int i = 0; i < _computedValues.Length; i++)
            RebuildStat((RuntimeStat)i);
    }

    private static void RebuildStat(RuntimeStat stat)
    {
        int index = (int)stat;
        float additive = 0f;
        float multiplicative = 1f;
        bool hasOverride = false;
        float overrideValue = 0f;
        int overrideOrder = int.MinValue;
        foreach (TimedModifier modifier in _timedModifiers)
        {
            if (modifier.stat != stat)
                continue;
            switch (modifier.mode)
            {
                case ModifierMode.Add: additive += modifier.value; break;
                case ModifierMode.Multiply: multiplicative *= modifier.value; break;
                case ModifierMode.Override:
                    if (!hasOverride || modifier.order >= overrideOrder)
                    {
                        hasOverride = true;
                        overrideValue = modifier.value;
                        overrideOrder = modifier.order;
                    }
                    break;
            }
        }
        float result = hasOverride ? overrideValue : (_permanentValues[index] + additive) * multiplicative;
        if (_computedValues[index] == result)
            return;
        _computedValues[index] = result;
        StatChanged?.Invoke(stat, result);
    }

    public sealed class RuntimeValues
    {
        public float MainWeaponFirerateMultiplier => Get(RuntimeStat.MainWeaponFirerateMultiplier);
        public float MainWeaponFirerateRandomizing => Get(RuntimeStat.MainWeaponFirerateRandomizing);
        public float MainWeaponFlatSpread => Get(RuntimeStat.MainWeaponFlatSpread);
        public float MainWeaponPrepareTimeMultiplier => Get(RuntimeStat.MainWeaponPrepareTimeMultiplier);
        public float TakingDamageMultiplier => Get(RuntimeStat.TakingDamageMultiplier);
        public float TimeSlowMultiplier => Get(RuntimeStat.TimeSlowMultiplier);
        public float CriticalTimeSlowMultiplier => Get(RuntimeStat.CriticalTimeSlowMultiplier);
        public float PrepareTimeMultiplier => Get(RuntimeStat.PrepareTimeMultiplier);
        public float UnvulnerableTimeAfterDamageMultiplier => Get(RuntimeStat.UnvulnerableTimeAfterDamageMultiplier);
        public float RamHealValue => Get(RuntimeStat.RamHealValue);
        public float RamFirerateBoost => Get(RuntimeStat.RamFirerateBoost);
        public float RamBoostDuration => Get(RuntimeStat.RamBoostDuration);
        public float SpreadMultiplier => Get(RuntimeStat.SpreadMultiplier);
        public float ExplosionDamageMultiplier => Get(RuntimeStat.ExplosionDamageMultiplier);
        public float ExplosionAreaMultiplier => Get(RuntimeStat.ExplosionAreaMultiplier);
        public float PlayerShotSpeedMultiplier => Get(RuntimeStat.PlayerShotSpeedMultiplier);
        public float DeviceDamageMultiplier => Get(RuntimeStat.DeviceDamageMultiplier);
        public float EnemyHealthMultiplier => Get(RuntimeStat.EnemyHealthMultiplier);
        public float EnemyBulletSpeedMultiplier => Get(RuntimeStat.EnemyBulletSpeedMultiplier);
        public float EnemyAggresionMultiplier => Get(RuntimeStat.EnemyAggresionMultiplier);
        public float EnemyMobilityMultiplier => Get(RuntimeStat.EnemyMobilityMultiplier);
        public float EnemyForesightAddition => Get(RuntimeStat.EnemyForesightAddition);
        public float AsteroidSpawnRateMultiplier => Get(RuntimeStat.AsteroidSpawnRateMultiplier);
        public float AsteroidSpeedMultiplier => Get(RuntimeStat.AsteroidSpeedMultiplier);
        public float TimeBetweenWaves => Get(RuntimeStat.TimeBetweenWaves);
        public float EnemySpawnReloadMultiplier => Get(RuntimeStat.EnemySpawnReloadMultiplier);
        public float CrucibleCoronaFirerateMultiplier => Get(RuntimeStat.CrucibleCoronaFirerateMultiplier);
        public float CrucibleCoronaRegenerationMultiplier => Get(RuntimeStat.CrucibleCoronaRegenerationMultiplier);
        public float LuckMultiplier => Get(RuntimeStat.LuckMultiplier);
        public float PriceMultiplier => Get(RuntimeStat.PriceMultiplier);
        public float CurrentBusGateChoice => Get(RuntimeStat.CurrentBusGateChoice);
        public float StrongDebuffs => Get(RuntimeStat.StrongDebuffs);
        public float AdditiveHealth => Get(RuntimeStat.AdditiveHealth);
        public float AdditiveStartArmor => Get(RuntimeStat.AdditiveStartArmor);
        public float AdditiveArmorCap => Get(RuntimeStat.AdditiveArmorCap);
        public float CriticalHealthCap => Get(RuntimeStat.CriticalHealthCap);
        public float BlockArmor => Get(RuntimeStat.BlockArmor);
        public float TimeSlowValue => Get(RuntimeStat.TimeSlowValue);
        public float UnvulnerableTimeAfterDamage => Get(RuntimeStat.UnvulnerableTimeAfterDamage);
        public float MaxDamageTaken => Get(RuntimeStat.MaxDamageTaken);
        public float PlayerMaxContactDamage => Get(RuntimeStat.PlayerMaxContactDamage);
        public float InflictingDamageMultiplier => Get(RuntimeStat.InflictingDamageMultiplier);
        public float ForesightAddition => Get(RuntimeStat.ForesightAddition);
        public float CoreEffeciency => Get(RuntimeStat.CoreEffeciency);
        public float RamMoneyValue => Get(RuntimeStat.RamMoneyValue);
        public float RamMoneyPerEnemy => Get(RuntimeStat.RamMoneyPerEnemy);
        public float RamCosmiliteValue => Get(RuntimeStat.RamCosmiliteValue);
        public float DecadesBlockForRam => Get(RuntimeStat.DecadesBlockForRam);
        public float RamBoostByEnemy => Get(RuntimeStat.RamBoostByEnemy);
        public float LevelEntryHealthRegen => Get(RuntimeStat.LevelEntryHealthRegen);
        public float PartHealOnBossDefeat => Get(RuntimeStat.PartHealOnBossDefeat);
        public float ParryingArmorRegeneration => Get(RuntimeStat.ParryingArmorRegeneration);
        public float FlatDamageBoost => Get(RuntimeStat.FlatDamageBoost);
        public float PlayerShotLifetimeMultiplier => Get(RuntimeStat.PlayerShotLifetimeMultiplier);
        public float Pressure => Get(RuntimeStat.Pressure);
        public float ShieldDamageMultiplier => Get(RuntimeStat.ShieldDamageMultiplier);
        public float ShieldAreaScaleMultiplier => Get(RuntimeStat.ShieldAreaScaleMultiplier);
        public float BulletsForParry => Get(RuntimeStat.BulletsForParry);
        public float ParryAdditiveFirerateBoost => Get(RuntimeStat.ParryAdditiveFirerateBoost);
        public float EmissionFillTime => Get(RuntimeStat.EmissionFillTime);
        public float EmissionFirerateBoost => Get(RuntimeStat.EmissionFirerateBoost);
        public float EmissionDuration => Get(RuntimeStat.EmissionDuration);
        public float EmissionBlock => Get(RuntimeStat.EmissionBlock);
        public float EmissionResetPart => Get(RuntimeStat.EmissionResetPart);
        public float DeviceChargeTimeBoostFlat => Get(RuntimeStat.DeviceChargeTimeBoostFlat);
        public float DeviceChargeTimeBoostMultiplier => Get(RuntimeStat.DeviceChargeTimeBoostMultiplier);
        public float DeviceResetSpeedMultiplier => Get(RuntimeStat.DeviceResetSpeedMultiplier);
        public float DeviceReloadBoostAfterUse => Get(RuntimeStat.DeviceReloadBoostAfterUse);
        public float AdditiveUltratechDamageMultiplier => Get(RuntimeStat.AdditiveUltratechDamageMultiplier);
        public float UltratechDurationMultiplier => Get(RuntimeStat.UltratechDurationMultiplier);
        public float AdditiveRamsToUltratech => Get(RuntimeStat.AdditiveRamsToUltratech);
        public float AdditiveUltratechShield => Get(RuntimeStat.AdditiveUltratechShield);
        public float NoSpread => Get(RuntimeStat.NoSpread);
        public float SpreadSpeedMultiplier => Get(RuntimeStat.SpreadSpeedMultiplier);
        public float FlatHomingBoost => Get(RuntimeStat.FlatHomingBoost);
        public float HomingEfficiencyMultiplier => Get(RuntimeStat.HomingEfficiencyMultiplier);
        public float PiercesBoost => Get(RuntimeStat.PiercesBoost);
        public float PiercedDamageMultiplier => Get(RuntimeStat.PiercedDamageMultiplier);
        public float FlatBulletAccelerationBoost => Get(RuntimeStat.FlatBulletAccelerationBoost);
        public float BulletAccelerationMultiplier => Get(RuntimeStat.BulletAccelerationMultiplier);
        public float WeaponAccelerationMultiplier => Get(RuntimeStat.WeaponAccelerationMultiplier);
        public float FlatPlayerBulletAcceleration => Get(RuntimeStat.FlatPlayerBulletAcceleration);
        public float ShieldCapacityMultiplier => Get(RuntimeStat.ShieldCapacityMultiplier);
        public float DroneEffeciency => Get(RuntimeStat.DroneEffeciency);
        public float PickupChanceMultiplier => Get(RuntimeStat.PickupChanceMultiplier);
        public float CurrencyPickupReplaceMultiplier => Get(RuntimeStat.CurrencyPickupReplaceMultiplier);
        public float YellowPowerupTimeBoost => Get(RuntimeStat.YellowPowerupTimeBoost);
        public float RedPowerupTimeBoost => Get(RuntimeStat.RedPowerupTimeBoost);
        public float AsteroidHealthMultiplier => Get(RuntimeStat.AsteroidHealthMultiplier);
        public float AsteroidBlockArmorBoost => Get(RuntimeStat.AsteroidBlockArmorBoost);
        public float AdditiveWaves => Get(RuntimeStat.AdditiveWaves);
        public float WaveWeightBoost => Get(RuntimeStat.WaveWeightBoost);
        public float AdditiveWaveBuffer => Get(RuntimeStat.AdditiveWaveBuffer);
        public float StalkerChanceMultiplier => Get(RuntimeStat.StalkerChanceMultiplier);
        public float EliteChance => Get(RuntimeStat.EliteChance);
        public float AdditiveBlockArmor => Get(RuntimeStat.AdditiveBlockArmor);
        public float EnemyShieldHealthBoost => Get(RuntimeStat.EnemyShieldHealthBoost);
        public float EnemyTakenDamageMultiplier => Get(RuntimeStat.EnemyTakenDamageMultiplier);
        public float EnemyFlatArmor => Get(RuntimeStat.EnemyFlatArmor);
        public float EnemyProficienceyMultiplier => Get(RuntimeStat.EnemyProficienceyMultiplier);
        public float PlayerMovementMaxSpeedMultiplier => Get(RuntimeStat.PlayerMovementMaxSpeedMultiplier);
        public float PlayerChanceToPenetrateTooHeavyArmor => Get(RuntimeStat.PlayerChanceToPenetrateTooHeavyArmor);
    }
}

[Serializable]
public struct RRModifier
{
    public RuntimeStat runtimeStat;
    public RR.ModifierMode modifierMode;
    public float value;

    public void Cast()
    {
        switch (modifierMode)
        {
            case RR.ModifierMode.Add:
                RR.Add(runtimeStat, value);
            break;
            case RR.ModifierMode.Multiply:
                RR.Mul(runtimeStat, value);
            break;
            case RR.ModifierMode.Override:
                RR.Set(runtimeStat, value);
            break;
            default:
                throw new Exception($"Неизвестный RR.ModifierMode: {modifierMode}");
        }
    }

    public void Uncast()
    {
        switch (modifierMode)
        {
            case RR.ModifierMode.Add:
                RR.Add(runtimeStat, -value);
            break;
            case RR.ModifierMode.Multiply:
                RR.Mul(runtimeStat, 1f / value);
            break;
            case RR.ModifierMode.Override:
                RR.Reset(runtimeStat);
            break;
            default:
                throw new Exception($"Неизвестный RR.ModifierMode: {modifierMode}");
        }
    }
}

[Serializable]
public struct RRModifiersBlock
{
    public RRModifier[] modifiers;

    public void Cast()
    {
        for (int i = 0; i < modifiers.Length; i++)
        {
            modifiers[i].Cast();
        }
    }

    public void Uncast()
    {
        for (int i = 0; i < modifiers.Length; i++)
        {
            modifiers[i].Uncast();
        }
    }
}