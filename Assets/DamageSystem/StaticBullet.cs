using UnityEngine;
using DamageSystem;
using System.Collections.Generic;

public class StaticBullet : MonoBehaviour, ISerializationCallbackReceiver
{
    public event System.Action<GameObject> Collided;

    [SerializeField] private DamageBundle damageBundle;
    [SerializeField, HideInInspector] private int _damageBundleVersion;
    [SerializeField, HideInInspector] private DamageKey _damageKey = DamageKey.Everything;
    [SerializeField, HideInInspector] private int _damageValue;
    [SerializeField] private bool auraDamage;
    [SerializeField] private float auraDamageTick = 0.25f;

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
    public bool IsAura { get => auraDamage; set => auraDamage = value; }
    public DamageBundle DMGBundle => IsModdedDamage ? _moddedDamageBundle : damageBundle;

    private List<IDamagable> _cachedKeys = new List<IDamagable>();
    private Dictionary<IDamagable, float> _cachedTargets = new Dictionary<IDamagable, float>();
    private DamageBundle _moddedDamageBundle;

    private void OnDisable() {
        if (IsModdedDamage)
        {
            IsModdedDamage = false;
            _moddedDamageBundle = null;
        }
    }

    void Update()
    {
        _cachedKeys.Clear();
        _cachedKeys.AddRange(_cachedTargets.Keys);

        for (int i = 0; i < _cachedKeys.Count; i++)
        {
            _cachedTargets[_cachedKeys[i]] -= Time.deltaTime;
            if (_cachedTargets[_cachedKeys[i]] <= 0f) _cachedTargets.Remove(_cachedKeys[i]);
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
        if (auraDamage) return;
        IDamagable idamagable = other.GetComponentInParent<IDamagable>();

        if (idamagable == null)
            return;

        EnsureDamageBundle();

        if (!IsModdedDamage)
        {
            if (AttackObject.InflictDamage(idamagable, damageBundle, out bool killed)) Collided?.Invoke(other.gameObject);
        }
        else
        {
            if (AttackObject.InflictDamage(idamagable, _moddedDamageBundle, out bool killed)) Collided?.Invoke(other.gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!auraDamage) return;

        IDamagable idamagable = other.GetComponentInParent<IDamagable>();

        if (idamagable == null || _cachedTargets.ContainsKey(idamagable))
            return;

        EnsureDamageBundle();
        
        if (!IsModdedDamage)
        {
            if (AttackObject.InflictDamage(idamagable, damageBundle, out bool killed)) Collided?.Invoke(other.gameObject);
        }
        else
        {
            if (AttackObject.InflictDamage(idamagable, _moddedDamageBundle, out bool killed)) Collided?.Invoke(other.gameObject);
        }

        _cachedTargets[idamagable] = auraDamageTick;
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
