using DamageSystem;
using UnityEngine;

public class PlayerShipState : MonoBehaviour
{
    public event System.Action<int> HealthChanged;
    public event System.Action DeathPenalted;
    public event System.Action StableStated;

    public event System.Action<int> HealthDamaged;
    public event System.Action<int> HealthRegenerated;
    public event System.Action<int> ShieldDamaged;
    public event System.Action<int> ShieldRegenerated;

    [SerializeField] private PlayerHealthState playerHealthState;
    [SerializeField] private PlayerDeathState playerDeathState;
    [SerializeField] private PlayerDamageResolver playerDamageResolver;
    [SerializeField] private bool debug;
    [SerializeField] private int debugMaxHp = 100;
    [SerializeField] private int debugCurrentHp = 100;

    private bool _setupped;

    public int MaxHealthPoints => playerHealthState.MaxHP;
    public int CurrentHealthPoints => playerHealthState.CurrentHP;
    public bool IsAlive => !playerHealthState.IsRestoringCycle;
    public bool IsDeathPenalty => !IsAlive;

    private void Start() {
        if (debug)
        {
            Setup();
        }
    }

    public void Setup()
    {
        if (!_setupped)
        {
            playerHealthState.HealthChanged += OnHealthChanged;
            playerHealthState.HealthEnded += OnHealthEnded;
            playerHealthState.HealthFullyRestored += OnHealthFullyRestored;

            _setupped = true;
        }

        if (debug)
        {
            playerHealthState.Setup(debugMaxHp, debugCurrentHp);
        }

        // Publish the initial state even when only the maximum health changed.
        HealthChanged?.Invoke(CurrentHealthPoints);
    }

    void OnDisable()
    {
        if (_setupped)
        {
            playerHealthState.HealthChanged -= OnHealthChanged;
            playerHealthState.HealthEnded -= OnHealthEnded;
            playerHealthState.HealthFullyRestored -= OnHealthFullyRestored;

            _setupped = false;
        }
    }

    public void RegenerateHealth(int amount)
    {
        if (amount <= 0 || CurrentHealthPoints >= MaxHealthPoints) return;
        amount = Mathf.Max(0, amount);

        playerHealthState.RestoreHP(amount);
        HealthRegenerated?.Invoke(amount);
    }

    public bool TakeDamage(DamageBundle damageBundle, out bool killed)
    {
        killed = false;
        
        PlayerDamageResolver.Result damageResult = playerDamageResolver.TakeDamage(
            new PlayerDamageResolver.ShipContext()
            {
                maxHP = MaxHealthPoints,
                currentHp = CurrentHealthPoints,
                shieldPoints = 0,
                isDead = IsDeathPenalty
            }, damageBundle
        );

        if (!damageResult.legitime) return false;

        int shieldDiff = 0;
        int healthDiff = CurrentHealthPoints - damageResult.settingHealthPoints;

        if (healthDiff > 0)
        {
            playerHealthState.LoseHP(healthDiff);
            HealthDamaged?.Invoke(healthDiff);
            ModuleEventBus.RaisePlayerDamageTaked(healthDiff);
        } 
        else if (healthDiff < 0)
        {
            playerHealthState.RestoreHP(-healthDiff);
            HealthRegenerated?.Invoke(-healthDiff);
            ModuleEventBus.RaisePlayerRegenerated(-healthDiff);
        }

        killed = damageResult.killed;
        return true;
    }

    private void OnHealthChanged(int hp)
    {
        HealthChanged?.Invoke(hp);
    }

    private void OnHealthEnded()
    {
        playerDeathState.SetDeathPenalty(true);
        DeathPenalted?.Invoke();
        ModuleEventBus.RaiseDeathPenaltyEntered();
    }
    

    private void OnHealthFullyRestored()
    {
        playerDeathState.SetDeathPenalty(false);
        StableStated?.Invoke();
        ModuleEventBus.RaiseDeathPenaltyExited();
    }
}
