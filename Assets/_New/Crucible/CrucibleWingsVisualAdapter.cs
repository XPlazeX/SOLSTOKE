using UnityEngine;

public class CrucibleWingsVisualAdapter : MonoBehaviour
{
    [SerializeField] private CrucibleWingVisual[] wingVisuals = new CrucibleWingVisual[5];
    [SerializeField, Min(0.001f)] private float heatToBigPistolCycle = 50f;
    [SerializeField, Min(0.001f)] private float bigPistolCycleTime = 5f;

    private bool _selfSufficiency;
    private bool _stopped;
    private float _heatBank;
    private float _heatSlowdownStartBank;
    private double _engineCycles;

    private float HeatConsumption => heatToBigPistolCycle / bigPistolCycleTime;

    private void Start()
    {
        if (_stopped) return;

        UpdateVisuals(0f, false);
    }

    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.H))
        // {
        //     AddHeat(10f);
        // }
        // if (Input.GetKeyDown(KeyCode.W))
        // {
        //     _selfSufficiency = !_selfSufficiency;
        //     if (_selfSufficiency) AddHeat(heatToBigPistolCycle);
        // }

        Work(Time.deltaTime);
    }

    public void SetSelfSufficiency(bool selfSufficiency)
    {
        if (_stopped) return;

        _selfSufficiency = selfSufficiency;
    }

    public void Stop()
    {
        _stopped = true;
        _selfSufficiency = false;
        _heatBank = 0f;
        _heatSlowdownStartBank = 0f;
    }

    public void SetStarRadius(float radius, bool immediate = false)
    {
        if (_stopped) return;

        for (int i = 0; i < wingVisuals.Length; i++)
        {
            if (wingVisuals[i] != null)
                wingVisuals[i].SetStarOffset(radius, immediate);
        }
    }

    public void AddHeat(float h)
    {
        if (_stopped || h <= 0f) return;

        _heatBank = Mathf.Min(_heatBank + h, heatToBigPistolCycle);
        _heatSlowdownStartBank = _heatBank;

        if (wingVisuals.Length == 0) return;
        int activeWing = (int)(System.Math.Floor(_engineCycles * wingVisuals.Length) % wingVisuals.Length);
        if (wingVisuals[activeWing] != null)
            wingVisuals[activeWing].PulseHeat(h / heatToBigPistolCycle);
    }

    private void Work(float t)
    {
        if (_stopped) return;

        double previousCycles = _engineCycles;
        float startingHeat = _heatBank;
        bool wasRunning = _selfSufficiency || _heatBank > 0f;

        if (_selfSufficiency)
        {
            // Unlimited fuel holds maximum speed; visual heat pulses still follow the strokes.
            _heatBank = heatToBigPistolCycle;
            _heatSlowdownStartBank = _heatBank;
            _engineCycles += (double)t / bigPistolCycleTime;
        }
        else if (_heatBank > 0f)
        {
            // Quadratic falloff: normal initial speed, then a smooth stop in finite time.
            // The stopping time is proportional to the heat supplied.
            float remainingHeatRoot = Mathf.Max(0f, Mathf.Sqrt(_heatBank / _heatSlowdownStartBank)
                - HeatConsumption * t / (2f * _heatSlowdownStartBank));
            float remainingHeat = _heatSlowdownStartBank * remainingHeatRoot * remainingHeatRoot;
            double heatTaken = (double)_heatBank - remainingHeat;
            _heatBank = remainingHeat;
            _engineCycles += heatTaken / heatToBigPistolCycle;
        }

        UpdateVisuals(t, wasRunning);
        PulseCrossedWings(previousCycles, startingHeat);
    }

    private void UpdateVisuals(float t, bool isRunning)
    {
        float enginePhase = (float)(_engineCycles - System.Math.Floor(_engineCycles));
        for (int i = 0; i < wingVisuals.Length; i++)
        {
            if (wingVisuals[i] != null)
                wingVisuals[i].UpdateVisuals(enginePhase, i / (float)wingVisuals.Length, isRunning, t);
        }
    }

    private void PulseCrossedWings(double previousCycles, float startingHeat)
    {
        // Process every crossed stroke, including frames that span multiple strokes.
        long firstStroke = (long)System.Math.Floor(previousCycles * wingVisuals.Length) + 1;
        long lastStroke = (long)System.Math.Floor(_engineCycles * wingVisuals.Length);
        for (long stroke = firstStroke; stroke <= lastStroke; stroke++)
        {
            int wingIndex = (int)(stroke % wingVisuals.Length);
            float heatRatio = _selfSufficiency ? 1f : Mathf.Clamp01(startingHeat / heatToBigPistolCycle
                - (float)(stroke / (double)wingVisuals.Length - previousCycles));
            if (wingVisuals[wingIndex] != null)
                wingVisuals[wingIndex].PulseHeat(heatRatio);
        }
    }
}
