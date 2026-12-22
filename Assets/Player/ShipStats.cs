using UnityEngine;

// Compatibility API for modules whose stat names are serialized in existing prefabs.
// All values, modifiers and change notifications are owned by RR.
public class ShipStats
{
    public delegate void statOperation(string name, float newValue);
    private static statOperation _statChanged;

    public static event statOperation StatChanged
    {
        add
        {
            _statChanged += value;
            RR.StatChanged -= ForwardChange;
            RR.StatChanged += ForwardChange;
        }
        remove
        {
            _statChanged -= value;
            if (_statChanged == null)
                RR.StatChanged -= ForwardChange;
        }
    }

    public enum RoundMode { Floor = -1, Round = 0, Ceil = 1 }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void DomainReset() => ClearSubscribers();

    public void Initialize() => RR.Initialize();
    public static void ShowCapacity() => Debug.Log(RR.Count);

    public static void ClearSubscribers()
    {
        _statChanged = null;
        RR.StatChanged -= ForwardChange;
    }

    private static void ForwardChange(RuntimeStat stat, float value)
    {
        string name = RR.GetName(stat);
        if (stat == RuntimeStat.MainWeaponFlatSpread)
            name = "FlatSpread";
        else if (stat == RuntimeStat.EnemyForesightAddition)
            name = "MovementForesightAddition";
        _statChanged?.Invoke(name, value);
    }

    public static float GetValue(string statName) => RR.Get(RR.Resolve(statName));
    public static int GetIntValue(string statName, RoundMode roundMode = RoundMode.Ceil)
        => RR.GetInt(RR.Resolve(statName), (RR.RoundMode)roundMode);
    public static void ModifyStat(string name, float newValue) => RR.Set(RR.Resolve(name), newValue);
    public static void IncreaseStat(string name, float addValue) => RR.Add(RR.Resolve(name), addValue);
    public static void MultiplyStat(string name, float multiplier) => RR.Mul(RR.Resolve(name), multiplier);
    public static void AddNewStat(string statName, float defaultValue = 1f) => RR.Register(statName, defaultValue);
}
