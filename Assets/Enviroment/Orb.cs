using System;
using UnityEngine;

public class Orb : PooledObject
{
    [SerializeField] private float speed;
    [SerializeField] private float distanceDisable = 0.05f;
    [SerializeField] private bool autoTargetPlayer = true;

    private Transform _target;
    private Action<GameObject, float> _onHitAction;
    private float _callbackValue = 0f;

    void Start()
    {
        if (autoTargetPlayer)
        {
            Set(Player.PlayerTransform);
        }
    }

    public void Set(Transform _targetTransform, Action<GameObject, float> onHitAction = null, float callbackValue = 0f)
    {
        _target = _targetTransform;
        _onHitAction = onHitAction;
        _callbackValue = callbackValue;
    }

    private void Update() {
        if (_target == null)
        {
            Death(false);
            return;
        }

        if ((transform.position - _target.position).magnitude <= distanceDisable)
        {
            Death(true);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, _target.position, speed * Time.deltaTime);
    }

    public void Death(bool hit = false)
    {
        if (hit && _onHitAction != null)
            _onHitAction.Invoke(gameObject, _callbackValue);

        gameObject.SetActive(false);
        
    }

    protected override void OnDisable() {
        base.OnDisable();
        _onHitAction = null;
    }
}
