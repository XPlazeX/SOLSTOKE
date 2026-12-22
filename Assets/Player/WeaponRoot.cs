using UnityEngine;

public delegate void AttackHandler();
public class WeaponRoot : MonoBehaviour
{
    public delegate void weaponOperation();
    public event weaponOperation WeaponCharged;

    // private AttackHandler mainAttack;

    [SerializeField] private Transform[] barrels;
    [SerializeField] private float prepareTime;
    [SerializeField] private DeviceUI customWeaponUI;
    [SerializeField] private bool noWeaponUI;

    public static Transform[] PlayerBarrels;

    private DeviceUI _weaponUI;
    private bool Active => Player.Alive && Player.CanControl;
    public bool Prepared => (_preparing >= prepareTime) && Active;
    public float PrepareSpeed {get; private set;} = 1f;

    private float _preparing = 0f;

    private void OnEnable() {
        ShipStats.StatChanged += ObserveStat;
        PrepareSpeed = RR.Get(RuntimeStat.PrepareTimeMultiplier);
    }

    private void OnDisable() {
        ShipStats.StatChanged -= ObserveStat;
    }

    private void Start()
    {      
        if (customWeaponUI != null)
        {
            _weaponUI = customWeaponUI;
        } else if (!noWeaponUI)
            _weaponUI = GameObject.FindWithTag("WeaponCharge").GetComponent<DeviceUI>();

        if (transform == Player.PlayerTransform)
        {
            PlayerBarrels = barrels;
        }
    }

    public void ReplaceBarrel(int id, Transform newBarrel)
    {
        barrels[id] = newBarrel;
    }

    void Update()
    {
        if (!Active || Time.timeScale == 0 || !Player.Healthy)
            return;

        if (PlayerInput.MainPressed)
        {
            if ((_preparing < prepareTime) && (_preparing + Time.unscaledDeltaTime * PrepareSpeed >= prepareTime))
            {
                WeaponCharged?.Invoke();
                ModuleEventBus.RaiseMainWeaponPrepared();
            }

            SetPreparing(_preparing += Time.unscaledDeltaTime * PrepareSpeed);
        }


        #if UNITY_EDITOR
            if (Input.GetMouseButtonUp(0))
            {
                SetPreparing(0);
            }
        #elif UNITY_ANDROID
            if (Input.touchCount == 0)
            {
                SetPreparing(0);
            }
        #endif
    }

    private void SetPreparing(float val)
    {
        _preparing = val;
        if (!noWeaponUI)
            _weaponUI.Fill(_preparing / prepareTime);
    }

    protected virtual void ObserveStat(string name, float val)
    {
        if (name == "PrepareTimeMultiplier")
        {
            PrepareSpeed = RR.Get(RuntimeStat.PrepareTimeMultiplier);
        }

    }
}
