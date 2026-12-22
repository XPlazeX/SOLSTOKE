using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHeatCoresHandler : MonoBehaviour
{
    public event Action CoresChanged;

    [SerializeField] private int heatInCore = 10;
    [SerializeField] private int maxCores = 5;
    [SerializeField] private bool allowDoubleCores = true;

    private List<int> _handledCores = new List<int>();
    private bool _allowDoubles;
    private int _cachedEnergy;

    public int HeatInCore => heatInCore;
    public int DoubleHeatInCore => heatInCore * 2;
    public int MaxCores => maxCores;
    public List<int> HandledCores => _handledCores;

    public static int CurrentCores => Current._cachedEnergy / Current.heatInCore;
    public static int CurrentTotalHeat => Current._cachedEnergy;
    public static bool HasAnyHeat => Current._cachedEnergy > 0;

    private static PlayerHeatCoresHandler instance;

    private static PlayerHeatCoresHandler Current
    {
        get
        {
            // Player.Initialize creates and disables a backup clone, whose
            // OnEnable must not redirect charges away from the current player.
            if (Player.PlayerObject != null)
                return Player.PlayerObject.GetComponentInChildren<PlayerHeatCoresHandler>();

            return instance;
        }
    }

    void OnEnable()
    {
        instance = this;
        Setup();
    }

    private void OnDisable()
    {
        if (instance == this)
            instance = null;
    }

    private void Setup()
    {
        ResetCores();
        _allowDoubles = allowDoubleCores;
    }

    private void ResetCores()
    {
        _handledCores = new List<int>(maxCores);
        for (int i = 0; i < maxCores; i++)
        {
            _handledCores.Add(0);
        }

        _cachedEnergy = 0;
    }

    public int GetHeatSum()
    {
        int sum = 0;

        for (int i = 0; i < _handledCores.Count; i++)
        {
            sum += _handledCores[i];
        }

        _cachedEnergy = sum;

        return sum;
    }

    public static void ChargeCore(bool isDouble)
    {
        Current.ChargeCoreInternal(isDouble);
        if (isDouble) ModuleEventBus.RaiseChargedHeatCoreTaked();
        else ModuleEventBus.RaiseHeatCoreTaked();
    }

    private void ChargeCoreInternal(bool isDouble)
    {
        if (!_allowDoubles) isDouble = false;

        bool split = false;

        for (int i = 0; i < _handledCores.Count; i++)
        {
            if (_handledCores[i] >= heatInCore * 2) continue;
            if (_handledCores[i] >= heatInCore && isDouble)
            {
                split = true;
                _handledCores[i] = heatInCore * 2;
                _cachedEnergy += heatInCore;
                break;
            }
            if (_handledCores[i] == 0)
            {
                _handledCores[i] = heatInCore * (isDouble ? 2 : 1);
                _cachedEnergy += _handledCores[i];
                CoresChanged?.Invoke();
                return;
            }
        }

        if (!split) return;

        for (int i = 0; i < _handledCores.Count; i++)
        {
            if (_handledCores[i] == 0)
            {
                _handledCores[i] = heatInCore;
                _cachedEnergy += heatInCore;
                CoresChanged?.Invoke();
                return;
            }
        }

        CoresChanged?.Invoke();
    }

    public static int DischargeAllCores() => Current.DischargeAllCoresInternal();

    private int DischargeAllCoresInternal()
    {
        int sum = GetHeatSum();

        ResetCores();
        if (sum > 0)
            CoresChanged?.Invoke();

        return sum;
    }

    public static int DischargeHeat(int requiring) => Current.DischargeHeatInternal(requiring);

    private int DischargeHeatInternal(int requiringHeat)
    {
        if (requiringHeat <= 0) return 0;
        print ($"{requiringHeat} from {_cachedEnergy}");
        if (requiringHeat >= _cachedEnergy) return DischargeAllCoresInternal();

        int taken = 0;

        for (int i = _handledCores.Count - 1; i >= 0; i--)
        {
            taken += _handledCores[i];
            requiringHeat -= taken;
            if (_handledCores[i] >= heatInCore * 2)
            {
                ModuleEventBus.RaiseChargedHeatCoreDelivered();
            } else
            {
                ModuleEventBus.RaiseHeatCoreDelivered();
            }
            if (requiringHeat <= 0) break;
        }

        return taken + requiringHeat;
    }
}
