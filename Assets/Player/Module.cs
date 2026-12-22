using UnityEngine;
using ModuleWork;
using DamageSystem;

public class Module : MonoBehaviour
{
    [SerializeField] private bool selfLoadOnStart = false;

    private bool _loaded;
    
    private void Start() 
    {
        CombatObjectRegistry.Current.Register(this);
        if (selfLoadOnStart)
        {
            Load();
        }
    }

    // Метод загрузки модуля перед боем.
    public virtual void Load()
    {
        if (_loaded) return;
        CombatObjectRegistry.Current.Register(this);
        _loaded = true;
    }
    public virtual void Asquiring() {}
    public virtual void MissionMenuLoad() {}
}

public class Gear : Module
{

}

public class AttackPattern : Gear
{
    public CommonAction Fired;

    [SerializeField] protected AttackObject attackObjectPrefab;
    [SerializeField] protected float fireReload = 1f;
    [SerializeField] private float spread = 0;
    [Range(0, 1f)][SerializeField] protected float spreadBulletSpeed = 0;
    [SerializeField] protected AudioClip soundWork;
    [SerializeField][Range(0, 1f)] private float volume = 1f;
    [SerializeField][Range(0, 2f)] private float startPitch = 1f;
    [SerializeField][Range(0, 3f)] private float pitchSpread = 0f;
    [Space()]
    [SerializeField] private WeaponRoot customWeaponRoot;

    public AttackObject AttackObjectPrefab => attackObjectPrefab;

    protected Transform[] _barrels => WeaponRoot.PlayerBarrels; // нужен, для ссылок на Barrels
    protected WeaponRoot _bindedWR;

    private float _fireReloading = 0f;
    private float FirerateMultiplier => RR.Get(RuntimeStat.MainWeaponFirerateMultiplier) * Crucible.GetFirerateMultiplierFromPosition(_bindedWR == null ? Vector3.zero : _bindedWR.transform.position);
    private float FirerateRandomizing => RR.Get(RuntimeStat.MainWeaponFirerateRandomizing);
    public float Spread => spread + RR.Get(RuntimeStat.MainWeaponFlatSpread);

    public float FireReload
    {
        get { return fireReload; }
        set { fireReload = value; }
    }

    public bool Active => _bindedWR.Prepared;

    public override void Load()
    {
        CombatObjectRegistry.Current.Register(this);
        if (customWeaponRoot != null)
        {
            _bindedWR = customWeaponRoot;
        } else
            _bindedWR = Player.PlayerObject.GetComponent<WeaponRoot>();

        Pool.GetRuntimeTemplate(attackObjectPrefab, this);
    }

    protected virtual void Update()
    {
        if (_fireReloading > fireReload / FirerateMultiplier)
            _fireReloading = fireReload / FirerateMultiplier;
            
        _fireReloading -= Time.deltaTime;
        
        if (!Active || !Player.Healthy || !Player.CanControl)
            return;

        if (PlayerInput.MainPressed && _fireReloading <= 0)
        {
            Fire();
            _fireReloading = FireReload * (1f / FirerateMultiplier) * Random.Range(1f / FirerateRandomizing, 1f * FirerateRandomizing);
        }
    }

    public virtual void Fire()
    {
        Fired?.Invoke();
        ModuleEventBus.RaiseMainWeaponAttacked();
        SoundPlayer.PlaySound(soundWork, volume, Random.Range(startPitch - pitchSpread, startPitch + pitchSpread));
    }

    protected void SpawnBullet(Vector3 position, float startRotation)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, RR.Get(RuntimeStat.NoSpread) == 1 ? 0 : (startRotation + (Random.Range(-Spread, Spread) * RR.Get(RuntimeStat.SpreadMultiplier))));
        AttackObject attackObject = Pool.Spawn(attackObjectPrefab, position, rotation, this);

        if (attackObject is Bullet && spreadBulletSpeed != 0)
            ((Bullet)attackObject).MultiplySpeedParams(1f + Random.Range(-spreadBulletSpeed, spreadBulletSpeed));
    }

    public AttackObject SpawnBullet()
    {
        return Pool.Spawn(attackObjectPrefab, _barrels[0].position, _barrels[0].rotation, this);
    }
}

public class Device : Gear 
{
    public event System.Action Released;

    [SerializeField] private float chargeBank = 10f;
    [SerializeField] private float startCharge = 0f;
    [SerializeField] private DeviceUI deviceUIPrefab;

    protected float _currentCharge;
    protected DeviceUI _deviceUI;
    private bool _loaded;
    private bool _releaseStart;
    private bool _releasing;
    private bool _releaseEnd;
    private bool _charged;

    public float CurrentCharge => _currentCharge;
    public float MaxCharge => chargeBank;
    public float CurrentChargeNormalized => _currentCharge / chargeBank;
    public bool IsReleaseStart => _releaseStart;
    public bool IsReleaseEnd => _releaseEnd;
    public bool IsReleasing => _releasing;
    protected bool CanOperate => _loaded && Player.Healthy && Player.CanControl;

    public override void Load()
    {
        CombatObjectRegistry.Current.Register(this);
        _currentCharge = startCharge;
        _deviceUI = Instantiate(deviceUIPrefab, Player.PlayerTransform);
        _releaseStart = false;
        _releasing = false;
        _releaseEnd = false;
        _loaded = true;
    }

    protected virtual void Update()
    {
        if (!CanOperate) return;
        if (_releaseEnd) _releaseEnd = false;
        else if (_releasing) Releasing();
    }

    protected virtual void StartRelease()
    {
        _releaseStart = true;
        _releasing = true;
        Released?.Invoke();
        ModuleEventBus.RaiseSecondaryWeaponUsed();

        Releasing();
    }

    protected virtual void Releasing()
    {
        if (_releaseStart) _releaseStart = false;
    }

    protected virtual void EndRelease()
    {
        _releasing = false;
        _releaseEnd = true;
    }

    protected virtual void SetCharge(float c)
    {
        _currentCharge = Mathf.Clamp(c, 0f, MaxCharge);
        if (_charged && _currentCharge < chargeBank)
        {
            _charged = false;
        } else if (!_charged && _currentCharge >= chargeBank)
        {
            _charged = true;
            ModuleEventBus.RaiseSecondaryWeaponCharged();
        }
        _deviceUI.Fill(CurrentChargeNormalized);
    }
}

public class Core : Gear
{
    [SerializeField] protected float _maxMegawatts;
    [SerializeField] protected float _startMegawatts;
    [SerializeField] protected float _megawattsGrowth;

    public float MaxMegawatts => _maxMegawatts;
    public float StartMegawatts => _startMegawatts;
    public float Effeciency {get; private set;}

    public override void Load()
    {
        Effeciency = RR.Get(RuntimeStat.CoreEffeciency);
        ShipStats.StatChanged += ObserveStat;
    }

    protected virtual void OnDisable() {
        ShipStats.StatChanged -= ObserveStat;
    }

    protected virtual void ObserveStat(string name, float val)
    {
        if (name == "CoreEffeciency")
        {
            Effeciency = RR.Get(RuntimeStat.CoreEffeciency);
        } 
    }
}

public class Ability : Gear
{
    public delegate void useAction();
    public event useAction AbilityUsed;

    [SerializeField] protected float _energyConsume;
    [SerializeField] protected float _reloadTime;
    [SerializeField] protected bool _bindToPlayer;
    [SerializeField] private SoundObject soundWork;

    public float EnergyConsume => _energyConsume;
    public float ReloadTime => _reloadTime;

    private AbilityUI _abilityUI;
    private float _timer;

    public override void Load()
    {
        _abilityUI = SceneStatics.UICore.GetComponent<AbilityUI>();
        _abilityUI.SetStats(this);

        _abilityUI.ControlButton.onClick.AddListener(TryUse);

        if (_bindToPlayer)
        {
            transform.position = Player.PlayerTransform.position;
            transform.SetParent(Player.PlayerTransform);
        }
    }

    private void Update()
    {
        _timer -= Time.deltaTime;

        _abilityUI.ToggleInteractable((_timer <= 0f && PlayerCore.EnoughtEnergy(_energyConsume)));

        _abilityUI.SetFillIcon(Mathf.Clamp01(1f - (_timer / _reloadTime)));
    }

    public virtual void TryUse()
    {
        if (PlayerCore.EnoughtEnergy(_energyConsume) && _timer <= 0f)
        {
            PlayerCore.ConsumeEnergy(_energyConsume);
            SoundPlayer.PlaySound(soundWork);
            
            Use();

            _timer = _reloadTime;
        }
    }

    public virtual void Use()
    {
        AbilityUsed?.Invoke();
    }
}

public class Ultratech : Gear
{
    public delegate void useAction();
    public event useAction UTUsed;

    [SerializeField] protected GameObject _transformedShip;
    [SerializeField] protected int _ramsReload;
    [SerializeField] protected float _transformationDuration;

    public GameObject TransformedShip => _transformedShip;
    public int RamsReload => _ramsReload;
    public float TransformationDuration => _transformationDuration;

    public override void Load()
    {
        UltratechRoot ultratechRoot = SceneStatics.CharacterCore.GetComponent<UltratechRoot>();
        ultratechRoot.Initialize(this);
    }

    public virtual void OnUse() 
    {
        UTUsed?.Invoke();
    }
}

namespace ModuleWork
{
    public delegate void CommonAction();

    public enum GearType
    {
        Passive = 0,
        Weapon = 1,
        Device = 2,
        Ultratech = 3
    }  

    public enum ModuleStackType
    {
        NoneStacks = 0,
        Stacking = 1,
        Pack = 2
    }

    [System.Flags]
    public enum ModuleTags
    {
        None = 0,
        MainWeapon = 1 << 0,
        Device = 1 << 1,
        RamTech = 1 << 2,
        Hull = 1 << 3,
        Damage = 1 << 4,
        Survival = 1 << 5,
        Economy = 1 << 6,
        Drones = 1 << 7,
        All = ~0

    }
}
