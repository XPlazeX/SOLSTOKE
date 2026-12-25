using System.Collections.Generic;
using DamageSystem;
using UnityEngine;

public class Crucible : MonoBehaviour
{
    private const float COMPLETED_RANGE_100 = 100f;

    public static event System.Action<int> HealthChanged;
    public static event System.Action StarCompletedEvent;
    public static event System.Action DefeatedEvent;
    public event System.Action UpgradeAvailabilityChanged;

    [SerializeField] private DamageKey _damageKey = DamageKey.Player;
    [SerializeField] private int targetHealth = 1000;
    [SerializeField] private int startHealth = 100;
    [SerializeField] private float enemyFallRadius = 6f;
    [SerializeField] private CrucibleWingsVisualAdapter wingsVisualAdapter;
    [SerializeField] private CrucibleCatcher catcher;
    [SerializeField] private UpgradesUI upgradesUI;
    [Header("Зоны распологаются в порядке отдаления")]
    [SerializeField] private CrucibleCorona corona;
    [SerializeField] private List<CrucibleArea> crucibleAreas = new List<CrucibleArea>();
    [SerializeField] private bool debug;
    [SerializeField] private StarProfile debugStarProfile;

    private static Crucible instance;

    private int _currentHealth;
    private int _maxHealth;
    private StarProfile _starProfile;
    private Star _starSample;
    private bool _starCompleted;
    private bool _defeated;
    private int _upgradeIndex = 0;

    public int Health => _currentHealth;
    public int MaxHealth => _maxHealth;
    public StarProfile HeatProfile => _starProfile;
    public int PeakHeat { get; private set; }
    public bool HasPendingUpgrade { get; private set; }

    public static Vector3 Position => instance == null ? Vector3.zero : instance.transform.position;
    public static Transform Transform => instance == null ? null : instance.transform;
    public static float Range100 => instance == null ? 1f : instance.CalculateRange100();
    public static float RangeFar => instance == null ? 100f : instance.crucibleAreas[instance.crucibleAreas.Count - 2].range;
    public static float EnemyFallRadius => instance.enemyFallRadius;
    public static bool IsDefeated => instance != null && instance._defeated;
    public static bool IsPlayerInRange100 => (Player.Position - Position).sqrMagnitude < Range100 * Range100;
    public static bool IsPlayerInRangeFar => (Player.Position - Position).sqrMagnitude > RangeFar * RangeFar;
    public static bool IsPlayerInRangeMid => !IsPlayerInRange100 && !IsPlayerInRangeFar;

    [ContextMenu("Sort Areas")]
    private void Sort() {
        crucibleAreas.Sort((a, b) => a.range.CompareTo(b.range));
    }

    private void Start() {
        if (debug)
        {
            Setup(debugStarProfile);
        }
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            GetHealth(10);
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            GetHealth(50);
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            TakeDamage(new DamageBundle() {damageKey = DamageKey.Everything, crucibleDamage = 10});
        }
    }

    private void Setup(StarProfile starProfile)
    {
        instance = this;

        if (_starSample != null)
        {
            Destroy(_starSample.gameObject);
        }

        crucibleAreas = new List<CrucibleArea>(starProfile.CrucibleAreas);

        _starProfile = starProfile;
        _starSample = Instantiate(starProfile.StarPrefab, transform.position, Quaternion.identity, transform);
        _starSample.SetupProfile(starProfile);

        corona.SetupFromStarProfile(starProfile);

        _maxHealth = Mathf.Max(0, _starProfile.MaxHeat);
        _upgradeIndex = 0;
        PeakHeat = 0;
        SetHealth(_starProfile.StartHeat, false);
    }

    private void SetHealth(int health, bool animate = true)
    {
        if (_defeated) return;
        int previousHealth = _currentHealth;
        if (!_starCompleted)
            _currentHealth = Mathf.Clamp(health, 0, _maxHealth);
        PeakHeat = Mathf.Max(PeakHeat, _currentHealth);

        if (_currentHealth > 0 && _upgradeIndex < _starProfile.HeatProgressionSteps.Length
            && _currentHealth >= _starProfile.HeatProgressionSteps[_upgradeIndex])
        {
            if (catcher.TryRequestCatch(OpenMutationsUpgrade))
            {
                _upgradeIndex++;
                HasPendingUpgrade = true;
                UpgradeAvailabilityChanged?.Invoke();
            }
        }
        if (_starCompleted) return;

        corona.SetRadius(Mathf.Lerp(
            _starProfile.CoronaSizeProgression.x, _starProfile.CoronaSizeProgression.y,
            (float)_currentHealth / _maxHealth));

        int heatChange = _currentHealth - previousHealth;

        if (_currentHealth >= _maxHealth && !_starCompleted)
        {
            if (animate && wingsVisualAdapter != null)
                wingsVisualAdapter.AddHeat(heatChange);
            _starSample.TriggerGrowth();

            HealthChanged?.Invoke(_currentHealth);
            StarCompleted();
            return;
        }
        else if (_currentHealth <= 0 && !_defeated)
        {
            HealthChanged?.Invoke(0);
            Defeat();
            return;
        }

        if (_starSample != null)
        {
            _starSample.SetHeat(_currentHealth, !animate);
            if (wingsVisualAdapter != null)
                wingsVisualAdapter.SetStarRadius(_starSample.TargetRadius, !animate);

            if (animate && heatChange > 0)
            {
                _starSample.TriggerGrowth();
            }
            else if (animate && heatChange < 0)
            {
                _starSample.TriggerDamage(-heatChange);
            }
        }

        if (animate && heatChange > 0 && wingsVisualAdapter != null)
            wingsVisualAdapter.AddHeat(heatChange);
        
        HealthChanged?.Invoke(_currentHealth);
    }

    public static void TakeDamage(DamageBundle damageBundle)
    {
        if (damageBundle == null) return;

        if (damageBundle.damageKey != instance._damageKey && damageBundle.damageKey != DamageKey.Everything) return;

        int damage = damageBundle.crucibleDamage;
        if (damage <= 0) return;

        instance.SetHealth(instance._currentHealth - damage);
        ModuleEventBus.RaiseCrucibleDamageTaked(damage);
    }

    public static void GetHealth(int health)
    {
        instance.SetHealth(instance._currentHealth + health);
        ModuleEventBus.RaiseCrucibleHeatTaked(health);
    }

    public int GetAreaIndexFromPosition(Vector3 worldPosition)
    {
        float distance = (transform.position - worldPosition).magnitude;

        for (int i = 0; i < crucibleAreas.Count; i++)
        {
            if (distance < crucibleAreas[i].range)
                return i;
        }

        return crucibleAreas.Count - 1;
    }

    public static float GetEffeciencyFromPosition(Vector3 worldPosition)
    {
        if (instance == null)
        {
            Debug.LogError("Crucible instance is null");
            return 0f;
        }

        return instance.crucibleAreas[instance.GetAreaIndexFromPosition(worldPosition)].effeciency;
    }

    public static float GetFirerateMultiplierFromPosition(Vector3 worldPosition, bool isMain = true)
    {
        if (instance == null)
        {
            Debug.LogError("Crucible instance is null");
            return 1f;
        }

        return instance.corona.GetFirerateMultiplier(worldPosition, isMain);
    }

    private void OpenMutationsUpgrade()
    {
        HasPendingUpgrade = false;
        UpgradeAvailabilityChanged?.Invoke();
        upgradesUI.OpenPanel(UpgradeStageType.MutationsChoice);
    }

    private float GetRange100()
    {
        float maxDistance = -1f;

        for (int i = 0; i < crucibleAreas.Count; i++)
        {
            if (crucibleAreas[i].effeciency >= 1f && crucibleAreas[i].range > maxDistance) maxDistance = crucibleAreas[i].range;
        }

        return maxDistance;
    }

    private void StarCompleted()
    {
        if (_starCompleted || _defeated) return;

        corona.SetRadius(Range100);

        _starCompleted = true;
        _starSample.Complete();

        wingsVisualAdapter.SetStarRadius(_starSample.Radius, true);
        wingsVisualAdapter.SetSelfSufficiency(true);
        SceneStatics.UICore.GetComponent<PlayerUI>().Flash();

        DamageBody[] dbs = FindObjectsOfType<DamageBody>();
        foreach (DamageBody db in dbs)
        {
            if (db != null && db.KeyDamage != DamageKey.Player)
            {
                db.TakeDamage(new DamageBundle() 
                { damageKey = DamageKey.Everything, 
                damageTag = DamageTag.InstaKill, 
                damageValue = 9999 }, out bool killed);
            }
        }

        StarCompletedEvent?.Invoke();
    }

    private void Defeat()
    {
        if (_starCompleted || _defeated) return;

        _defeated = true;
        if (_starSample != null)
            _starSample.Defeat();
        if (wingsVisualAdapter != null)
            wingsVisualAdapter.Stop();
        if (corona != null)
            corona.Extinguish();

        DefeatedEvent?.Invoke();
    }

    private float CalculateRange100()
    {
        //instance == null ? 1f : (instance._starCompleted ? COMPLETED_RANGE_100 : instance.GetRange100());
        if (_starCompleted) return COMPLETED_RANGE_100;
        else if (_defeated) return -1f;
        else return GetRange100();
    }
}

[System.Serializable]
public struct CrucibleArea
{
    public float range;
    public float effeciency;
}
