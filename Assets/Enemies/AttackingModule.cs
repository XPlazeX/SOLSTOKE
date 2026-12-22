using UnityEngine;

public abstract class AttackingModule : MonoBehaviour, IAttackModule
{
    public abstract void LocalMultiplyAggro(float multiplier);
    public abstract void HandFire(bool volley = false);

    public void HandFire() => HandFire(false);

    public Vector3 FixedDeltaPosition {get; private set;} = Vector3.zero;
    private Vector3 _previousFixedPosition;

    protected virtual void OnEnable()
    {
        _previousFixedPosition = Rigidbody2DMotion.PositionOf(transform);
        FixedDeltaPosition = Vector3.zero;
    }

    protected virtual void OnDisable()
    {
        StopAllCoroutines();
    }

    void FixedUpdate()
    {
        Vector3 position = Rigidbody2DMotion.PositionOf(transform);
        FixedDeltaPosition = position - _previousFixedPosition;
        _previousFixedPosition = position;
    }
}
