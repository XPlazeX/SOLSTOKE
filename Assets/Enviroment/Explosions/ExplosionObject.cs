using DamageSystem;
using UnityEngine;

public class ExplosionObject : PooledObject
{
    public event System.Action Detonated;

    [SerializeField] private float waitTime;
    [Header("Damage")]
    [SerializeField] private StaticBullet explosionDamageObject;
    [SerializeField] private float colliderLifetime = 0.4f;
    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem[] immediateParticleSystems = new ParticleSystem[0];
    [SerializeField] private ParticleSystem[] particleSystems = new ParticleSystem[0];
    [Header("Shockwaves")]
    [SerializeField] private ExplosionAnimatedLayer[] explosionAnimatedLayers = new ExplosionAnimatedLayer[0];
    [Header("Mask")]
    [SerializeField] private ExplosionAnimatedMask explosionAnimatedMask;
    [Header("Audio")]
    [SerializeField] private SoundObject sound;

    private float _timer;
    private float _animationTime;
    private float _colliderDisableTime;
    private bool _damageCollidersActive;
    private bool _sounded = false;
    private Vector3 _initialScale;
    private Collider2D[] _damageColliders = new Collider2D[0];
    private bool[] _initialColliderStates = new bool[0];

    public bool IsDetonated {get; private set;}

    private void Awake()
    {
        _initialScale = transform.localScale;
        if (explosionDamageObject != null)
        {
            _damageColliders = explosionDamageObject.GetComponents<Collider2D>();
            _initialColliderStates = new bool[_damageColliders.Length];
            for (int i = 0; i < _damageColliders.Length; i++)
                _initialColliderStates[i] = _damageColliders[i].enabled;
        }
    }

    protected override void ResetState()
    {
        base.ResetState();
        IsDetonated = false;
        _damageCollidersActive = false;
        transform.localScale = _initialScale;
        for (int i = 0; i < _damageColliders.Length; i++)
            _damageColliders[i].enabled = waitTime <= 0f && colliderLifetime > 0f && _initialColliderStates[i];

        for (int i = 0; i < particleSystems.Length; i++)
        {
            particleSystems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        for (int i = 0; i < immediateParticleSystems.Length; i++)
        {
            if (immediateParticleSystems[i] != null)
                immediateParticleSystems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        for (int i = 0; i < explosionAnimatedLayers.Length; i++)
        {
            explosionAnimatedLayers[i].Reset();
        }

        if (explosionAnimatedMask != null) explosionAnimatedMask.Reset();

        _animationTime = CalculateAnimationTime();
        _timer = 0f;
        _sounded = false;

        for (int i = 0; i < immediateParticleSystems.Length; i++)
        {
            if (immediateParticleSystems[i] != null)
                immediateParticleSystems[i].Play();
        }
    }

    public void SetDamageBundle(DamageBundle damageBundle)
    {
        if (explosionDamageObject != null)
        {
            explosionDamageObject.ModDamageBundle(damageBundle);
        }
    }

    public void SetScale(float scale)
    {
        transform.localScale = Vector3.one * scale;
    }

    public void Mute() => _sounded = true;

    void Update()
    {
        _timer += Time.deltaTime;

        if (_timer < waitTime) return;

        if (!IsDetonated)
        {
            IsDetonated = true;
            _damageCollidersActive = _damageColliders.Length > 0 && colliderLifetime > 0f;
            _colliderDisableTime = _timer + colliderLifetime;
            for (int i = 0; i < _damageColliders.Length; i++)
                _damageColliders[i].enabled = _damageCollidersActive && _initialColliderStates[i];
            for (int i = 0; i < particleSystems.Length; i++)
                particleSystems[i].Play();
            if (!_sounded && sound != null)
            {
                SoundPlayer.PlaySound(sound, transform.position);
                _sounded = true;
            }
            Detonated?.Invoke();
        }

        if (_damageCollidersActive && _timer >= _colliderDisableTime)
        {
            _damageCollidersActive = false;
            for (int i = 0; i < _damageColliders.Length; i++)
                _damageColliders[i].enabled = false;
        }

        float elapsedTimer = _timer - waitTime;

        for (int i = 0; i < explosionAnimatedLayers.Length; i++)
        {
            explosionAnimatedLayers[i].Evaluate(elapsedTimer);
        }

        if (explosionAnimatedMask != null) explosionAnimatedMask.Evaluate(elapsedTimer);

        if (_timer >= _animationTime && !_damageCollidersActive)
        {
            Release();
        }
    }

    private float CalculateAnimationTime()
    {
        float t = 0f;

        for (int i = 0; i < particleSystems.Length; i++)
        {
            float d = ParticleSystemLifetimeUtility.GetRootDuration(particleSystems[i]);
            if (d > t) t = d;
        }

        for (int i = 0; i < explosionAnimatedLayers.Length; i++)
        {
            float d = explosionAnimatedLayers[i].Duration;
            if (d > t) t = d;
        }

        if (explosionAnimatedMask != null && explosionAnimatedMask.Duration > t) t = explosionAnimatedMask.Duration;

        float totalTime = waitTime + t;
        for (int i = 0; i < immediateParticleSystems.Length; i++)
        {
            float d = ParticleSystemLifetimeUtility.GetRootDuration(immediateParticleSystems[i]);
            if (d > totalTime) totalTime = d;
        }

        return totalTime;
    }

    public void SetColor(Color c)
    {
        for (int i = 0; i < explosionAnimatedLayers.Length; i++)
        {
            explosionAnimatedLayers[i].SetColor(c);
        }
    }
}

[System.Serializable]
public class ExplosionAnimatedLayer
{
    [SerializeField] private float waitTime = 0f;
    [SerializeField] private GameObject animatingObject;
    [SerializeField] private bool mayChangeColor = true;
    [SerializeField] private Gradient colorProgression = new Gradient();
    [SerializeField] private AnimationCurve scaleProgression = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField] private float scaleMultiplier = 1f;
    [SerializeField] private float animationTime = 0.5f;
    [SerializeField] private bool hideAfterTimer = false;

    private Gradient _targetGradient;
    private SpriteRenderer _sr;
    private bool _activated;

    public AnimationCurve ScaleProgression => scaleProgression;
    public float ScaleMultiplier => scaleMultiplier;
    public float WaitTime => waitTime;
    public float AnimationTime => animationTime;
    public float Duration => WaitTime + AnimationTime;

    public void Reset()
    {
        if (animatingObject == null)
            return;
        animatingObject.SetActive(false);
        _targetGradient = colorProgression;
        _activated = false;
        _sr = animatingObject.GetComponent<SpriteRenderer>();
    }

    public void SetColor(Color color)
    {
        if (!mayChangeColor) return;

        _targetGradient = GradientUtility.RecolorGradientKeepBrightness(_targetGradient, color);
    }

    public void Evaluate(float t)
    {
        if (t < waitTime || animatingObject == null) return;
        if (hideAfterTimer && t > waitTime + animationTime)
        {
            animatingObject.transform.localScale = Vector3.zero;
            return;
        }

        if (!_activated)
        {
            animatingObject.SetActive(true);
            _activated = true;
        }

        float elapse = animationTime > 0f ? Mathf.Clamp01((t - waitTime) / animationTime) : 1f;

        animatingObject.transform.localScale = (Vector3.one * scaleProgression.Evaluate(elapse)) * scaleMultiplier;

        if (_sr != null)
            _sr.color = _targetGradient.Evaluate(elapse);
    }
}

[System.Serializable]
public class ExplosionAnimatedMask
{
    [SerializeField] private float waitTime;
    [SerializeField] private Transform maskTransform;
    [SerializeField] private AnimationCurve scaleProgression;
    [SerializeField] private float animationTime;
    [SerializeField] private float scaleMultiplier;
    [SerializeField] private bool hideAfterTimer = true;

    public float Duration => waitTime + animationTime;

    public void Reset()
    {
        if (maskTransform == null) return;

        maskTransform.localScale = Vector3.zero;
    }

    public void Evaluate(float t)
    {
        if (t < waitTime || maskTransform == null) return;
        if (hideAfterTimer && t > waitTime + animationTime)
        {
            maskTransform.localScale = Vector3.zero;
            return;
        }

        float elapse = animationTime > 0f ? Mathf.Clamp01((t - waitTime) / animationTime) : 1f;

        maskTransform.localScale = Vector3.one * scaleProgression.Evaluate(elapse) * scaleMultiplier;
    }
}
