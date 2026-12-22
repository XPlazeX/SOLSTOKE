using DamageSystem;
using UnityEngine;

public class _ExplosionBullet : MonoBehaviour
{
    [SerializeField] private int _explosionCode;
    [SerializeField] private bool _explodeOnEveryHit;
    [SerializeField] private ExplosionObject _explosionObject;
    [SerializeField] private bool _mute;
    [SerializeField] private bool _modParams;
    [SerializeField] private Color _color = Color.yellow;
    [SerializeField] private float _scale = 1f;
    [SerializeField] private float _shakePower;
    [SerializeField] private bool _modDamage;
    [SerializeField] private DamageBundle _damageBundle;
    [SerializeField, HideInInspector] private int _damage;

    public int ExplosionCode { get => _explosionCode; set => _explosionCode = value; }
    public Color ExplosionColor { get => _color; set => _color = value; }
    public float Scale { get => _scale; set => _scale = value; }
    public DamageBundle DamageBundle { get => _damageBundle; set => _damageBundle = value; }
    public int Damage
    {
        get => _modDamage && _damageBundle != null ? _damageBundle.damageValue : _damage;
        set
        {
            _damage = value;
            if (_damageBundle != null)
                _damageBundle.damageValue = value;
        }
    }

    private void Start()
    {
        Bullet bullet = GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.Deathed += SpawnExplosion;
            if (_explodeOnEveryHit)
                bullet.Hitted += SpawnExplosion;
        }

        if (_explosionObject == null && SceneStatics.SceneCore != null)
            SceneStatics.SceneCore.GetComponent<ExplosionHandler>()?.PreloadExplosion(_explosionCode);
    }

    public void SpawnExplosion(Vector3 position)
    {
        if (_explosionObject != null)
        {
            ExplosionObject explosion = Pool.Spawn(_explosionObject, position, Quaternion.identity, this);
            if (_mute)
                explosion.Mute();
            if (_modDamage && _damageBundle != null)
                explosion.SetDamageBundle(_damageBundle);
            else if (_damage > 0)
                explosion.SetDamageBundle(new DamageBundle { damageValue = _damage });
            if (_modParams)
            {
                explosion.SetColor(_color);
                explosion.SetScale(_scale);
            }
        }
        else
        {
            SpawnLegacyExplosion(position);
        }

        if (_modParams && _shakePower > 0f)
            CameraController.Shake(_shakePower);
    }

    private void SpawnLegacyExplosion(Vector3 position)
    {
        if (SceneStatics.SceneCore == null)
            return;
        ExplosionHandler handler = SceneStatics.SceneCore.GetComponent<ExplosionHandler>();
        if (handler == null)
            return;
        GameObject explosion = handler.InstantiateExplosion(position, _explosionCode);
        if (explosion == null)
            return;

        if (_mute)
            explosion.GetComponent<Explosion>()?.Mute();

        StaticBullet damageObject = explosion.GetComponent<StaticBullet>();
        if (_modDamage && _damageBundle != null && damageObject != null)
            damageObject.ModDamageBundle(_damageBundle);
        else if (_modParams && _damage > 0 && damageObject != null)
            damageObject.ModdedDamage = Mathf.RoundToInt(_damage * ShipStats.GetValue("ExplosionDamageMultiplier"));

        if (_modParams)
        {
            SpriteRenderer spriteRenderer = explosion.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
                spriteRenderer.color = _color;
            explosion.transform.localScale = Vector3.one * _scale / ShipStats.GetValue("Pressure");
        }
    }

    public void SpawnExplosion() => SpawnExplosion(transform.position);
}
