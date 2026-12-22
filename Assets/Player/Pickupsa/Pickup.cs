using UnityEngine;

[RequireComponent(typeof(DeathCaller))]
[RequireComponent(typeof(Rigidbody2D))]
public class Pickup : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _lifeTime;
    [SerializeField] private int _playingEffectID = -1;
    [SerializeField] protected float _effectDuration;
    [SerializeField] protected string _timeScaleByStat;
    [SerializeField] private bool raiseEvent = true;

    private float _windAngle;
    private float _lifeTimer = 0f;
    private Rigidbody2D _rb;
    private GravityPlayer _gravity;

    private void Awake()
    {
        _rb = Rigidbody2DMotion.Configure(this);
        _gravity = GetComponent<GravityPlayer>();
    }

    private void OnEnable()
    {
        Rigidbody2DMotion.Synchronize(_rb);
        _lifeTimer = 0f;
    }

    private void Start() {
        _windAngle = GameObject.FindWithTag("Level core").GetComponent<EnvironmentSpawner>().WindAngle + Random.Range(150f, 210f);
    }

    private void FixedUpdate()
    {
        Vector2 movement = Quaternion.Euler(0, 0, _windAngle) * Vector3.up * _speed * Time.fixedDeltaTime;
        if (_gravity != null && _gravity.isActiveAndEnabled)
            movement += _gravity.GetMoveDelta(_rb.position);
        _rb.MovePosition(_rb.position + movement);

        _lifeTimer += Time.fixedDeltaTime;

        if (_lifeTimer > _lifeTime)
        {
            Destroying();
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (!other.CompareTag("Player"))
            return;

        Picked();
    }

    protected virtual void Picked()
    {
        if (_playingEffectID > -1)
            SceneStatics.UICore.GetComponent<PlayerUI>().PlayEffect((PlayerUI.Effect)_playingEffectID, _effectDuration + (string.IsNullOrEmpty(_timeScaleByStat) ? 0f : ShipStats.GetValue(_timeScaleByStat)));

        ModuleEventBus.RaiseBonusPicked();
        Destroying();
    }

    protected virtual void Destroying()
    {
        GetComponent<DeathCaller>().DeathExplosion();
        Destroy(gameObject);
    }
}
