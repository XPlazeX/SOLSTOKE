using UnityEngine;
using DamageSystem;

public class StaticBullet : MonoBehaviour, ISerializationCallbackReceiver
{
    public event System.Action<GameObject> Collided;

    [SerializeField] private DamageBundle damageBundle;
    [SerializeField, HideInInspector] private int _damageBundleVersion;
    [SerializeField, HideInInspector] private DamageKey _damageKey = DamageKey.Everything;
    [SerializeField, HideInInspector] private int _damageValue;
    [SerializeField] private bool _hoverable;

    public int ModdedDamage
    {
        get { return IsModdedDamage ? _moddedDamageBundle.damageValue : -1; }
        set
        {
            if (value < 0)
            {
                IsModdedDamage = false;
                _moddedDamageBundle = null;
                return;
            }
            EnsureDamageBundle();
            ModDamageBundle(new DamageBundle(damageBundle) { damageValue = value });
        }
    }

    public bool IsModdedDamage {get; private set;} = false;
    private DamageBundle _moddedDamageBundle;

    private void OnDisable() {
        if (IsModdedDamage)
        {
            IsModdedDamage = false;
            _moddedDamageBundle = null;
        }
    }

    public void MultiplyDamage(float multiplier)
    {
        EnsureDamageBundle();
        IsModdedDamage = true;
        _moddedDamageBundle = new DamageBundle(damageBundle)
        {
            damageValue = Mathf.RoundToInt(damageBundle.damageValue * multiplier)
        };
    }

    public void ModDamageBundle(DamageBundle newBundle)
    {
        if (newBundle == null)
            return;
        IsModdedDamage = true;
        _moddedDamageBundle = new DamageBundle(newBundle);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        EnsureDamageBundle();
        IDamagable idamagable = other.GetComponentInParent<IDamagable>();

        if (idamagable == null)
            return;

        Collided?.Invoke(other.gameObject);

        if (!IsModdedDamage)
            AttackObject.InflictDamage(idamagable, damageBundle, out bool killed);
        else
        {
            AttackObject.InflictDamage(idamagable, _moddedDamageBundle, out bool killed);
        }
            

    }

    public void OnBeforeSerialize() => EnsureDamageBundle();
    public void OnAfterDeserialize() => EnsureDamageBundle();

    private void EnsureDamageBundle()
    {
        if (damageBundle == null || (_damageBundleVersion == 0 && _damageValue != 0))
            damageBundle = new DamageBundle { damageKey = _damageKey, damageValue = _damageValue };
        _damageBundleVersion = 1;
    }
}
