using UnityEngine;

[RequireComponent(typeof(EnemySlowFieldModule))]
public class BeagleSlowingFieldVisualAdapter : MonoBehaviour
{
    private EnemySlowFieldModule _field;
    private StaticBullet _staticBullet;

    private void Awake()
    {
        _field = GetComponent<EnemySlowFieldModule>();
    }

    private void OnEnable()
    {
        Bind(GetComponent<StaticBullet>());
    }

    private void OnDisable()
    {
        Bind(null);
    }

    public void Bind(StaticBullet staticBullet)
    {
        if (ReferenceEquals(_staticBullet, staticBullet)) return;

        if (_staticBullet != null)
            _staticBullet.Collided -= OnCollided;

        _staticBullet = isActiveAndEnabled ? staticBullet : null;
        if (_staticBullet != null)
            _staticBullet.Collided += OnCollided;
    }

    private void OnCollided(GameObject target)
    {
        _field.Blink();
    }
}
