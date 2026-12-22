using System;
using UnityEngine;

public class HeatCoresPort : MonoBehaviour
{
    public event Action<int> PlayerHeatTaked;
    public event Action<int> PortHeatGetted;
    public event Action<int> PortHeatChanged;

    [SerializeField] private bool active = true;
    [SerializeField] private float portingSqrDistance = 0.15f;
    [SerializeField] private float refreshTime = 0.1f;

    private float _refreshTimer;
    private int _storedHeat;

    public int MaxStoringHeat {get; private set;} = 100;
    public int StoredHeat => _storedHeat;
    public bool Active => active;

    void Update()
    {
        if (!active || Player.PlayerTransform == null) return;
        _refreshTimer -= Time.deltaTime;

        if (_refreshTimer <= 0f)
        {
            float d = (Player.PlayerTransform.position - transform.position).sqrMagnitude;

            if (d <= portingSqrDistance)
            {
                TakePlayerCoresHeat();
            }

            _refreshTimer = refreshTime;
        }
    }

    public void SetMaxStoringHeat(int h)
    {
        MaxStoringHeat = h;
    }

    public void SetActive(bool tog)
    {
        active = tog;
    }

    public void TakePlayerCoresHeat()
    {
        if (!active) return;
        int taken = PlayerHeatCoresHandler.DischargeHeat(MaxStoringHeat - _storedHeat);
        print(taken);

        _storedHeat += taken;
        PortHeatChanged?.Invoke(_storedHeat);
        PlayerHeatTaked?.Invoke(taken);
    }

    public int GetPortHeat()
    {
        if (!active) return 0;
        if (_storedHeat <= 0) return 0;

        PortHeatGetted?.Invoke(_storedHeat);
        int h = _storedHeat;
        _storedHeat = 0;
        PortHeatChanged?.Invoke(0);

        return h;
    }
}
