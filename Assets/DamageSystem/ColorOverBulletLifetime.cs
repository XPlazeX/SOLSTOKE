using UnityEngine;

[RequireComponent(typeof(Bullet))]
public class ColorOverBulletLifetime : MonoBehaviour
{
    public const float UPDATES_PER_SECOND = 15f;

    [SerializeField] private Gradient lifetimeGradient;
    [SerializeField] private SpriteRenderer[] spriteRenderers;

    private float _timer;
    private Bullet _bullet;

    private void Start() {
        _bullet = GetComponent<Bullet>();
    }

    void Update()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                spriteRenderers[i].color = lifetimeGradient.Evaluate(_bullet.LifetimeLeftNormalized);
            }

            _timer = 1f / UPDATES_PER_SECOND;
        }
    }
}
