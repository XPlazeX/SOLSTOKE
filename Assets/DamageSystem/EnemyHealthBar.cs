using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyHealthBar : PooledObject
{
    private SpriteRenderer _spriteRenderer;
    private DamageBody _body;
    private EnemyHandle _handle;
    private int _startHP = 1;
    private float _offsetY;
    private bool _elite;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(DamageBody targetBody, bool elite)
    {
        Unbind();
        if (targetBody == null || targetBody.GetComponent<_Invisible>() != null)
        {
            Release();
            return;
        }

        _body = targetBody;
        _handle = targetBody.GetComponent<EnemyHandle>();
        if (_handle != null)
            _handle.HealthBar = this;

        _startHP = Mathf.Max(1, targetBody.MaxHP);
        _elite = elite;
        BoxCollider2D collider = targetBody.GetComponent<BoxCollider2D>();
        _offsetY = collider != null ? collider.size.y * 1.3f : 2.6f;
        transform.SetParent(null, true);
        transform.position = targetBody.transform.position + Vector3.up * _offsetY;
        transform.rotation = Quaternion.identity;

        targetBody.HealthChanged += SetHP;
        targetBody.HealthModified += OnHealthModified;
        targetBody.Deathed += Release;
        SetHP(targetBody.HitPoints);
        _spriteRenderer.color = Color.clear;
    }

    public void Initialize(int startHP, bool elite)
    {
        Initialize(GetComponentInParent<DamageBody>(), elite);
        _startHP = Mathf.Max(1, startHP);
    }

    protected override void ResetState()
    {
        Unbind();
        if (_spriteRenderer == null)
            _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.color = Color.clear;
        _spriteRenderer.size = Vector2.zero;
    }

    public void SetHP(int hitPoints)
    {
        Gradient gradient = _elite ? SceneStatics.EliteHealthGradient : SceneStatics.HealthGradient;
        _spriteRenderer.color = gradient != null ? gradient.Evaluate((float)hitPoints / _startHP) : Color.white;

        float countBlocks = Mathf.Ceil(Mathf.Max(0, hitPoints) / 10f);
        if (countBlocks == 0f)
        {
            _spriteRenderer.size = Vector2.zero;
            return;
        }
        float rows = Mathf.Ceil(countBlocks / 20f);
        _spriteRenderer.size = new Vector2(Mathf.Ceil(countBlocks / rows), rows);
    }

    public void OnHealthModified(int newMaxHealth)
    {
        _startHP = Mathf.Max(1, newMaxHealth);
    }

    private void Update()
    {
        if (_body == null || !_body.gameObject.activeInHierarchy)
        {
            Release();
            return;
        }
        transform.position = _body.transform.position + Vector3.up * _offsetY;
    }

    protected override void OnDisable()
    {
        Unbind();
        base.OnDisable();
    }

    private void OnDestroy()
    {
        Unbind();
    }

    private void Unbind()
    {
        if (_body != null)
        {
            _body.HealthChanged -= SetHP;
            _body.HealthModified -= OnHealthModified;
            _body.Deathed -= Release;
        }
        if (_handle != null && _handle.HealthBar == this)
            _handle.HealthBar = null;
        _body = null;
        _handle = null;
    }
}
