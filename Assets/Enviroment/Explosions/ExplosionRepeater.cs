using UnityEngine;

public class ExplosionRepeater : MonoBehaviour
{
    [SerializeField] private bool autoStart = true;
    [SerializeField] private ExplosionObject explosionObject;
    [SerializeField] private float scale = 1f;
    [SerializeField] private bool overrideColor = false;
    [SerializeField] private Color color = new Color(0.9608f, 0.8706f, 0.7020f, 1f);
    [SerializeField] private float repeatTime = 2f;
    [SerializeField] private bool loop = true;
    [SerializeField] private int cycles = 3;
    [SerializeField] private float randomOffset;

    private int _cycled;
    private float _timer = 0f;
    private bool _started;
    private Vector3 _offset;

    void OnEnable()
    {
        _cycled = 0;
        _timer = 0f;
        _started = autoStart;
    }

    void FixedUpdate()
    {
        if (!_started) return;

        _timer -= Time.fixedDeltaTime;

        if (_timer < 0f)
        {
            Explode(transform.position + _offset + new Vector3(Random.Range(-randomOffset, randomOffset), Random.Range(-randomOffset, randomOffset), 0f));
            _cycled ++;
            _timer = repeatTime;

            if (!loop &&_cycled >= cycles)
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void Explode(Vector3 position)
    {
        if (explosionObject == null)
            return;
        ExplosionObject explosion = Pool.Spawn(explosionObject, position, transform.rotation, this);
        explosion.SetScale(scale);
        if (overrideColor)
            explosion.SetColor(color);
    }

    public void Activate()
    {
        gameObject.SetActive(true);
        _started = true;
    }

    public void Activate(Vector3 worldPosition)
    {
        _offset = transform.position - worldPosition;
        Activate();
    }
}
