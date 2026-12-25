using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerTargetCursor : MonoBehaviour
{
    [SerializeField] private float _playerOffset;
    [SerializeField] private bool _toPlayer = false;

    private SpriteRenderer _sr;
    private Transform _targetingTransform;
    private bool _active = true;
    private bool _visible  = true;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _targetingTransform = transform.parent;

        transform.SetParent(null);
    }

    private void Update() 
    {
        if (GetTarget() == null || GetPivot() == null || !_active)
        {
            // _sr.enabled = false;
            return;
        }

        transform.position = GetTarget().position + (GetPivot().position - GetTarget().position).normalized * _playerOffset;
        transform.up = (GetPivot().position - GetTarget().position);

        if (_visible && (GetTarget().position - GetPivot().position).magnitude < _playerOffset)
        {
            _sr.enabled = false;
            _visible = false;
            // _active = false;
        } else if (!_visible && (GetTarget().position - GetPivot().position).magnitude > _playerOffset)
        {
            _sr.enabled = true;
            _visible = true;
            // _active = true;
        }
    }

    private Transform GetPivot() => _toPlayer ? Player.PlayerTransform : _targetingTransform;
    private Transform GetTarget() => _toPlayer ? _targetingTransform : Player.PlayerTransform;

    public void SetVisible(bool visible)
    {
        _active = visible;
        _sr.enabled = visible;
        _visible = visible;
    }
}
