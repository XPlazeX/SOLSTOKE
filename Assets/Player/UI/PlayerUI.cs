using UnityEngine;
using UnityEngine.UI;

public class PlayerUI: MonoBehaviour
{
    public const int lowDamageAnimation = 5; 

    [SerializeField] private PlayerShipState _playerShipState;
    [SerializeField] private CanvasGroup _passiveUIGroup;
    [SerializeField] private Image _healthBar;
    [SerializeField] private Image _armorBar;
    [SerializeField] private GameObject _shieldObject;
    //[SerializeField] private Text _healthLabel;
    [SerializeField] private Text _armorLabel;
    [SerializeField] private Text _shieldLabel;
    [SerializeField] private Text _interventionLabel;
    [Header("Animations")]
    [SerializeField] private ColorFilterUI colorFilter;
    [SerializeField] private Animator[] _damageTakenAnimators; 
    [SerializeField] private Animator _effectAnimator;
    [SerializeField] private Animator _stateAnimator;
    [SerializeField] private Animator _abilityAnimator;
    [Space()]
    [SerializeField] private Color deathPenaltyColor = Color.gray;
    [SerializeField] private Color _mainColor;
    [SerializeField] private Color[] _effectColors = new Color[6];
    [Header("Sounds")]
    [SerializeField] private SoundObject[] _damageTakens;
    [SerializeField] private SoundObject _manyDamageTaken;
    [Header("Messages")]
    [SerializeField] private BigMessagesUI bigMessagesUI;
    [SerializeField] private LocalizedString[] deathPenaltyBigLocalizedMessages;
    [SerializeField] private LocalizedString[] eliteSpawnBigLocalizedMessages;
    [SerializeField] private LocalizedString[] winBigLocalizedMessages;
    [SerializeField] private LocalizedString[] defeatBigLocalizedMessages;

    private bool _deathPenalted;
    private SpawnDirector _spawnDirector;

    public enum Effect
    {
        Heal = 0,
        Parry = 1,
        LowDamage = 2,
        PowerUp = 3,
        Shielding = 4,
        Violet = 5,
        Contagion = 6
    }

    public int MaxHP {get; set;}

    private void OnEnable()
    {
        if (_armorBar != null)
            _armorBar.gameObject.SetActive(false);
        if (_armorLabel != null)
            _armorLabel.gameObject.SetActive(false);

        if (_playerShipState == null)
            _playerShipState = FindObjectOfType<PlayerShipState>();

        if (_playerShipState == null)
            return;

        _playerShipState.HealthChanged += OnHealthChanged;
        _playerShipState.HealthDamaged += OnHealthDamaged;
        _playerShipState.HealthRegenerated += OnHealthRegenerated;
        _playerShipState.DeathPenalted += RefreshHealthState;
        _playerShipState.StableStated += RefreshHealthState;

        _spawnDirector = FindObjectOfType<SpawnDirector>();
        if (_spawnDirector != null) _spawnDirector.EliteSpawned += OnElitesSpawn;
        Crucible.StarCompletedEvent += OnWinned;
        Crucible.DefeatedEvent += OnDefeated;

        RefreshHealthState();
    }

    private void OnDisable()
    {
        if (_spawnDirector != null) _spawnDirector.EliteSpawned -= OnElitesSpawn;
        Crucible.StarCompletedEvent -= OnWinned;
        Crucible.DefeatedEvent -= OnDefeated;

        if (_playerShipState == null)
            return;

        _playerShipState.HealthChanged -= OnHealthChanged;
        _playerShipState.HealthDamaged -= OnHealthDamaged;
        _playerShipState.HealthRegenerated -= OnHealthRegenerated;
        _playerShipState.DeathPenalted -= RefreshHealthState;
        _playerShipState.StableStated -= RefreshHealthState;
    }

    private void RefreshHealthState()
    {
        if (_playerShipState.IsDeathPenalty && !_deathPenalted)
        {
            colorFilter.TransitionTo(deathPenaltyColor, false);
            bigMessagesUI.ShowMessage(deathPenaltyBigLocalizedMessages);
            _deathPenalted = true;
        } else if (!_playerShipState.IsDeathPenalty && _deathPenalted)
        {
            colorFilter.Clear();
            _deathPenalted = false;
        }
        OnHealthChanged(_playerShipState.CurrentHealthPoints);
    }

    private void OnHealthChanged(int health)
    {
        MaxHP = _playerShipState.MaxHealthPoints;
        ChangeHP(health, MaxHP > 0 ? Mathf.Clamp01((float)health / MaxHP) : 0f);
        SetCriticalState(MaxHP > 0 && (_playerShipState.IsDeathPenalty
            || health <= RR.GetInt(RuntimeStat.CriticalHealthCap)));
    }

    private void OnHealthDamaged(int damage)
    {
        PlayTakingDamage(damage);
    }

    private void OnHealthRegenerated(int health)
    {
        PlayRecuperation();
    }

    public void ChangeHP(int nowHP, float partMax)
    {
        _healthBar.fillAmount = partMax;
        //_healthLabel.text = nowHP.ToString() + " / " + MaxHP.ToString();
    }

    public void TogglePassiveUI(bool tog) => _passiveUIGroup.alpha = tog ? 1f : 0f;

    public void PlayTakingDamage(int value = 0, int flatBlock = 0)
    {
        if (value >= 20)
        {
            _damageTakenAnimators[0].SetTrigger("ManyDamage");
            SoundPlayer.PlayUISound(_manyDamageTaken);
            CameraController.Shake(1f);
            PSEmitter.Emit(20);
            return;
        }
        if (EmissionHandler.EmissionReady)
        {
            _damageTakenAnimators[0].SetTrigger("AdrenalineBlock");
            return;
        }
        if ((value > 0) && (value <= lowDamageAnimation))
        {
            PlayEffect(Effect.LowDamage, 0.15f);
            
            PSEmitter.Emit(3);
            return;
        }
        int idAnim = Random.Range(0, _damageTakenAnimators.Length);
        _damageTakenAnimators[idAnim].SetTrigger("TakeDamage");
        SoundPlayer.PlayUISound(_damageTakens[idAnim]);
        PSEmitter.Emit(10);
        CameraController.Shake(0.5f);
    }

    public void ToggleShield(bool tog) => _shieldObject.SetActive(tog);
    public void SetShieldPoints(int sp) => _shieldLabel.text = sp.ToString();

    public void PlayRecuperation()
    {
        PlayEffect(Effect.Heal, 0.5f);
    }

    public void PlayEffect(Effect effect, float durationMultiplier = 1f)
    {
        _effectAnimator.GetComponent<Image>().color = _effectColors[(int)effect];
        _effectAnimator.speed = 1f / durationMultiplier;
        _effectAnimator.SetTrigger("TriggerEffect");
    }

    public void PlayAbility(Color color, float durationMultiplier = 1f)
    {
        _abilityAnimator.GetComponent<Image>().color = color;
        _abilityAnimator.speed = 1f / durationMultiplier;
        _abilityAnimator.SetTrigger("Use");
    }

    public void ToggleIntervention(bool tog) => _interventionLabel.gameObject.SetActive(tog);

    public void SetCriticalState(bool tog) => _stateAnimator.SetBool("CriticalState", tog);
    public void TriggerPreDeath() => _stateAnimator.SetTrigger("PreDeath");
    public void Flash() => _stateAnimator.SetTrigger("Flash");

    private void OnDefeated()
    {
        bigMessagesUI.ShowMessage(defeatBigLocalizedMessages);
    }
    private void OnWinned()
    {
        bigMessagesUI.ShowMessage(winBigLocalizedMessages);
    }
    private void OnElitesSpawn()
    {
        bigMessagesUI.ShowMessage(eliteSpawnBigLocalizedMessages);
    }
}
