using UnityEngine;

namespace DamageSystem
{
    public delegate void healthOperation(int takingValue);
    public delegate void deathHandler();
    public delegate void bodyPositionHandler(Vector3 position);
    public delegate void bodyInflicting(IDamagable damagable, int resultDamage);
    
    public enum DamageKey
    {
        Unvulnerable = -1,
        Player = 0,
        Enemy = 1,
        Everything = 2,
        ToAsteroids = 3
    }

    public interface IDamagable
    {
        DamageKey KeyDamage {get;}

        bool TakeDamage(DamageBundle damageBundle, out bool killed);
    }

    public class AttackObject : PooledObject, ISerializationCallbackReceiver
    {
        public const float defaultDamageToAsteroid = 1f;
        public event bodyInflicting DamageBodyInflicted;

        [SerializeField] private DamageBundle damageBundle;
        private DamageBundle _initialDamageBundle;
        [SerializeField, HideInInspector] private int _damageBundleVersion;
        // Older prefabs store these fields directly on AttackObject.
        [SerializeField, HideInInspector] private DamageKey _damageKey = DamageKey.Everything;
        [SerializeField, HideInInspector] private int _damageValue;
        [SerializeField, HideInInspector] private float _shieldDamageMultiplier = 1f;
        [SerializeField, HideInInspector] private float _asteroidDamageMultiplier = 1f;

        public DamageKey KeyDamage => DMGBundle.damageKey;
        public DamageBundle DMGBundle
        {
            get
            {
                EnsureDamageBundle();
                return damageBundle;
            }
        }

        public int Damage 
        {
            get {return DMGBundle.damageValue;}
            set {DMGBundle.damageValue = value;}
        }

        protected virtual bool InflictDamage(IDamagable damagable, out bool killed, float moddedDamage = -1f)
        {
            killed = false;

            if (damagable == null || damagable.KeyDamage == DamageKey.Unvulnerable || !DMGBundle.Legitime)
                return false;

            DamageBundle bundle = DMGBundle;
            if (moddedDamage > 0)
                bundle = new DamageBundle(bundle) { damageValue = Mathf.CeilToInt(moddedDamage) };

            bool result = damagable.TakeDamage(bundle, out killed);

            if (result)
                DamageBodyInflicted?.Invoke(damagable, bundle.damageValue);
            return result;
        }

        public void ChangeDamageKey(DamageKey newKey) => DMGBundle.damageKey = newKey;

        protected override void ResetState()
        {
            if (_initialDamageBundle == null)
                _initialDamageBundle = new DamageBundle(DMGBundle);
            damageBundle = new DamageBundle(_initialDamageBundle);
        }

        public static bool InflictDamage(DamageBody targetBody, DamageKey key, int damageValue)
        {
            return InflictDamage(targetBody, new DamageBundle
            {
                damageKey = key,
                damageValue = damageValue
            }, out bool killed);
        }

        public static bool InflictDamage(IDamagable damagable, DamageBundle damageBundle, out bool killed)
        {
            killed = false;
            if (damagable == null || damageBundle == null || damagable.KeyDamage == DamageKey.Unvulnerable || !damageBundle.Legitime)
            {
                return false;
            }

            return damagable.TakeDamage(damageBundle, out killed);
        }

        public void OnBeforeSerialize() => EnsureDamageBundle();
        public void OnAfterDeserialize() => EnsureDamageBundle();

        private void EnsureDamageBundle()
        {
            if (damageBundle == null || (_damageBundleVersion == 0 && _damageValue != 0))
            {
                damageBundle = new DamageBundle
                {
                    damageKey = _damageKey,
                    damageValue = _damageValue,
                    shieldDamageMultiplier = _shieldDamageMultiplier,
                    asteroidDamageMultiplier = _asteroidDamageMultiplier
                };
            }
            _damageBundleVersion = 1;
        }
    }

    [System.Serializable]
    public class DamageBundle
    {
        [Header("Main Damage")]
        [Tooltip("Unvulnerable никогда не получают урон, Everything наносит урон всем, ToAsteroids делает проверку is AsteroidBody, Player и Enemy должны совпадать у наносителя и получателя.")]
        public DamageKey damageKey = DamageKey.Everything;
        [Tooltip("Базовый урон с которым всё считается. Если <= 0 - урон считаться НЕ БУДЕТ, даже если эффекты дают прибавку.")]
        public int damageValue = 0;
        [Tooltip("Множитель урона по ShieldPoints. Щит заблокирует удар перед нанесением урона телу.")]
        public float shieldDamageMultiplier = 1f;
        [Tooltip("Множитель урона по AsteroidBody")]
        public float asteroidDamageMultiplier = 1f;
        [Tooltip("Пробитие FlatArmor. Не суммируется с основным уроном, просто вычитает из FlatArmor")]
        public int armorPenetration = 0;
        [Header("Effects")]
        [Tooltip("Количество стана. Базовое количество стана на врагов = 60, восстанавливают 10 в секунду. Стан оглушает противника и делает его доступным для тарана на 2 сек")]
        public float stunAmount = 0f;
        [Tooltip("Структурный урон. Увеличивает получаемый урон на это значение.")]
        public int structuralDamage = 0;
        [Tooltip("Если true - попадание игнорирует отсечку в 10 хп и получение урона может сразу убить врага.")]
        public bool ignoreOneShotProtection = false;
        [Tooltip("Только это значение передаётся CrucibleBody при контакте.")]
        public int crucibleDamage = 0;
        [Tooltip("Считается после всего урона или если damageValue <= 0. Это восстановление здоровья, не скейлится от баффов урона.")]
        public int regeneratingValue = 0;
        [Tooltip("Сколько раз будет прогонятся данный DamageBundle")]
        public int cycles = 1;
        [Tooltip("Влияет на контекст смерти и (поведение)")]
        public DamageTag damageTag;

        public bool Legitime => (damageValue > 0 || regeneratingValue > 0 || structuralDamage > 0 || stunAmount > 0f || crucibleDamage > 0f) && cycles > 0;

        public DamageBundle() { }

        public DamageBundle(DamageBundle copy)
        {
            damageKey = copy.damageKey;
            damageValue = copy.damageValue;
            shieldDamageMultiplier = copy.shieldDamageMultiplier;
            asteroidDamageMultiplier = copy.asteroidDamageMultiplier;
            armorPenetration = copy.armorPenetration;
            stunAmount = copy.stunAmount;
            structuralDamage = copy.structuralDamage;
            ignoreOneShotProtection = copy.ignoreOneShotProtection;
            crucibleDamage = copy.crucibleDamage;
            regeneratingValue = copy.regeneratingValue;
            cycles = copy.cycles;
            damageTag = copy.damageTag;
        }
    }

    public enum DamageTag
    {
        None,
        LifetimeEnd,
        Contact,
        Ram,
        Crucible,
        Cumulative,
        Destructive,
        Charged,
        DeadZone,
        InstaKill
    }
}

namespace EffectsDesign
{
    public enum ShleifMode
    {
        None = 0,
        OnMove = 1,
        Always = 2
    }
}
