using UnityEngine;

public class GravityPlayer : MonoBehaviour
{
    [SerializeField] private float _gravityPower;
    private Rigidbody2D _rb;
    private Pickup _pickup;
    private AsteroidBody _asteroid;

    private void Awake()
    {
        _rb = Rigidbody2DMotion.Configure(this);
        _pickup = GetComponent<Pickup>();
        _asteroid = GetComponent<AsteroidBody>();
    }

    public Vector2 GetMoveDelta(Vector2 position)
    {
        if (Player.PlayerTransform == null)
            return Vector2.zero;
        Vector2 direction = (Vector2)Rigidbody2DMotion.PositionOf(Player.PlayerTransform) - position;
        if (direction.sqrMagnitude <= Mathf.Epsilon)
            return Vector2.zero;
        Vector2 movement = direction.normalized * (_gravityPower / direction.sqrMagnitude) * Time.fixedDeltaTime;
        return _gravityPower > 0f ? Vector2.ClampMagnitude(movement, direction.magnitude) : movement;
    }

    private void FixedUpdate()
    {
        if ((_pickup != null && _pickup.isActiveAndEnabled) || (_asteroid != null && _asteroid.isActiveAndEnabled))
            return;
        _rb.MovePosition(_rb.position + GetMoveDelta(_rb.position));
    }
}
