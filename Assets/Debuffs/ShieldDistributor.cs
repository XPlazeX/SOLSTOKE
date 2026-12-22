using UnityEngine;

public class ShieldDistributor : MonoBehaviour
{
    [SerializeField] private ShieldComponent _shieldObject;
    [SerializeField] private DamageBufferComponent damageBufferComponent;

    // private static PullForObjects _shieldPool;
    private static ShieldComponent _shieldSample;
    private static PullForObjects _damageBufferPool;

    public bool Initialize()
    {
        // _shieldPool = new PullForObjects(_shieldObject);
        _shieldSample = _shieldObject;
        if (damageBufferComponent != null)
            _damageBufferPool = new PullForObjects(damageBufferComponent);
        else
            _damageBufferPool = null;

        return true;
    }

    public static ShieldComponent SpawnShield(Transform carrier, int maxHP)
    {
        // if (_shieldPool == null)
        //     return null;
        ShieldComponent shield = Pool.Spawn(_shieldSample);//_shieldPool.GetGameObject().GetComponent<ShieldComponent>();
        shield.InitializeCarrier(carrier, maxHP);

        return shield;
    }

    public static DamageBufferComponent SpawnDamageBuffer(Transform carrier)
    {
        if (_damageBufferPool == null)
            return null;
        DamageBufferComponent db = _damageBufferPool.GetGameObject().GetComponent<DamageBufferComponent>();
        db.InitializeCarrier(carrier);

        return db;
    }
}
