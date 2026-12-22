using UnityEngine;

public class _Homing_ : MonoBehaviour
{
    [SerializeField] private string _targetTag;
    [SerializeField] private float _maxHomingDistance = 500f;
    [SerializeField] private float _homingPower;
    [SerializeField] private float _homingBoostOverTime = 0f;
    [SerializeField] private float _maxHomingPower;
    [SerializeField] private float _waitTime = 0f;
    [SerializeField] private float _checkReloadTime = 1f;
    [SerializeField] private bool _playerIfNullTarget = false;

    private Transform _target;
    private Rigidbody2D _rb;
    private float _checkReloadTimer;
    private float _waitTimer;
    private float _homingMultiplier = 1f;
    private float _homingBoost = 0f;

    public string TargetTag => _targetTag;
    public float HomingPower => _homingPower + _homingBoost; 

    private void Awake() => _rb = GetComponent<Rigidbody2D>();

    private void OnEnable() {
        _checkReloadTimer = 0f;
        _waitTimer = _waitTime;
        _homingBoost = 0f;
        _homingMultiplier = ShipStats.GetValue("HomingEfficiencyMultiplier");
    }

    public void ModParams(string targetTag, float homingPower)
    {
        _targetTag = targetTag;
        _homingPower = homingPower;
    }

    private void FixedUpdate() {
        _waitTimer -= Time.deltaTime;

        if (_waitTimer > 0f)
            return;

        _homingBoost = Mathf.Clamp(_homingBoost + _homingBoostOverTime * Time.fixedDeltaTime, 0f, _maxHomingPower);
            
        _checkReloadTimer -= Time.deltaTime;
        if (_checkReloadTimer <= 0)
        {
            _target = GetNearestTransformWithTag(_targetTag);
            _checkReloadTimer = _checkReloadTime;
        }
        Transform target = _target != null ? _target : (_playerIfNullTarget ? Player.PlayerTransform : null);
        if (target == null)
            return;

        Vector3 up = _rb != null ? Rigidbody2DMotion.UpOf(_rb) : transform.up;
        Vector3 direction = Rigidbody2DMotion.PositionOf(target) - Rigidbody2DMotion.PositionOf(transform);
        Vector3 nextUp = SceneStatics.FlatVector(Vector3.RotateTowards(up, direction, HomingPower * Time.fixedDeltaTime * _homingMultiplier, 0f));
        if (_rb != null)
            Rigidbody2DMotion.MoveUp(_rb, nextUp);
        else
            transform.up = nextUp;
    }

    private Transform GetNearestTransformWithTag(string targetTag)
    {
        GameObject[] allTargets = GameObject.FindGameObjectsWithTag(targetTag);
        Transform nearestTarget = null;
        float minDistance = 10000f;
        bool trapped = false;

        for (int i = 0; i < allTargets.Length; i++)
        {
            float distance = (allTargets[i].transform.position - transform.position).magnitude;
            if (distance > _maxHomingDistance) continue;

            HomingTrap trap = allTargets[i].GetComponent<HomingTrap>();
            if (trap != null && trap.Active)
            {
                if (!trapped)
                {
                    nearestTarget = allTargets[i].transform;
                    trapped = true;
                    continue;
                }
            } else if (trap == null && trapped)
            {
                continue;
            }
            
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestTarget = allTargets[i].transform;
            }
        }

        return nearestTarget;
    }
}
