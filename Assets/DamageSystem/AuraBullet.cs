using UnityEngine;
using System.Collections;

public class AuraBullet : Bullet
{
    [SerializeField] private float _damageDelay = 0.25f;

    private Collider2D _collider;

    protected override void Awake() {
        base.Awake();
        Pierces = int.MaxValue;
        _collider = GetComponent<Collider2D>();
        _ignoreForce = true;
    }

    private IEnumerator Damaging(){
        while (true)
        {
            _collider.enabled = true;
            yield return new WaitForFixedUpdate();
            _collider.enabled = false;
            yield return new WaitForSeconds(_damageDelay);
        }
    }

    protected override void ResetState()
    {
        base.ResetState();
        StartCoroutine(Damaging());
    }
}
