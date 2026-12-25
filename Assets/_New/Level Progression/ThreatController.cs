using System;
using UnityEngine;

public class ThreatController : MonoBehaviour
{
    public event Action<float> ThreatChanged;
    public event Action<int> ThreatStepChanged;
    public event Action ProgressionConfigured;

    [SerializeField] private bool debug = true;
    [SerializeField] private LevelThreatProgressionData debugThreatProgressionData;
    [SerializeField] private SpawnDirector spawnDirector;

    private LevelThreatProgressionData _threatProgressionData;
    private float _currentThreat = 0f;
    private float _currentStepMaxThreat = 0f;
    private int _currentThreatStep = 0;
    private bool _maxed = false;

    public float CurrentThreat => _currentThreat;
    public int CurrentThreatStep => _currentThreatStep;
    public bool Maxed => _maxed;
    public LevelThreatProgressionData ProgressionData => _threatProgressionData;
    public float CurrentThreatNormalized => _currentThreat / _currentStepMaxThreat;

    private void OnEnable() 
    {
        EnemySpawner.EnemyDied += OnEnemyDied;
    }

    void OnDisable()
    {
        EnemySpawner.EnemyDied -= OnEnemyDied;
    }

    void Start()
    {
        if (debug) Setup(debugThreatProgressionData);
    }

    public void Setup(LevelThreatProgressionData threatProgressionData)
    {
        _threatProgressionData = threatProgressionData;
        SetThreatStep(0);
        ProgressionConfigured?.Invoke();
    }

    public void AddThreat(float threat)
    {
        if (_maxed) return;
        _currentThreat = Mathf.Max(0, _currentThreat + threat);

        if (_currentThreat >= _currentStepMaxThreat)
        {
            SetThreatStep(_currentThreatStep + 1);
            return;
        }

        ThreatChanged?.Invoke(_currentThreat);
    }

    private void SetThreatStep(int index)
    {
        if (_threatProgressionData == null)
        {
            Debug.LogError("LevelThreatProgressionData is null");
            return;
        }
        index = Mathf.Clamp(index, 0, _threatProgressionData.MaxThreatStep);
        _currentThreatStep = index;

        LevelThreatStep threatStep = _threatProgressionData.GetThreatStep(_currentThreatStep);
        _currentThreat = 0f;
        _currentStepMaxThreat = threatStep.requiringThreat;
        spawnDirector.SetProgressionDifficulty(_currentThreatStep, threatStep.budgetGrowthMultiplier, threatStep.maxWeightMultiplier, index == 0 ? false : true);

        _maxed = _currentThreatStep >= _threatProgressionData.MaxThreatStep;

        ThreatChanged?.Invoke(0f);
        ThreatStepChanged?.Invoke(_currentThreatStep);
    }

    private void OnEnemyDied(EnemyHandle enemyHandle)
    {
        float t = enemyHandle.weight;
        AddThreat(t);
    }

}
