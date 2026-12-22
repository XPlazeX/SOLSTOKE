using System.Collections;
using UnityEngine;

public class ShieldComponent : PooledObject
{
    public event System.Action ShieldBreaked;
    public event System.Action ShieldRepaired;

    // [SerializeField] private Animator _animator;
    [SerializeField] private Gradient pulseGradient;
    [SerializeField] private Transform visualSample;
    [SerializeField] private float visualBaseScale = 1.1f;
    [SerializeField] private AnimationCurve alphaProgression = AnimationCurve.EaseInOut(0f, 0.15f, 1f, 0.85f);
    [SerializeField] private Color repairColor = Color.cyan;
    [SerializeField] private float repairBlinkTime = 0.6f;
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private float damageBlinkTime = 0.3f;
    [SerializeField] private float breakingScale = 2f;
    [SerializeField] private float breakTime = 0.5f;
    [SerializeField] private ExplosionObject defaultExplosionObject;

    private SpriteRenderer _mySR;
    private Transform _carrierTransform;
    private int _maxShieldPoints;
    private int _currentShieldPoints;

    bool _recoverable = false;
    bool _breaking = false;
    float _waitRecover = -1f;
    bool _breaked = false;

    public int CurrentShieldPoints => _currentShieldPoints;
    public int MaxShieldPoints => _maxShieldPoints;
    public bool Breaked => _breaked;

    private void Start() {
        _mySR = GetComponent<SpriteRenderer>();
    }

    private void LateUpdate() {
        if (_breaking == true)
            return;

        if (_carrierTransform == null || !_carrierTransform.gameObject.activeInHierarchy)
        {
            BreakShield();
            return;
        }

        transform.position = _carrierTransform.position;
        transform.rotation = _carrierTransform.rotation;

        if (_recoverable)
        {
            _waitRecover -= Time.deltaTime;
            // if ((_currentShield < _shieldMax) && _waitRecover <= 0)
            // {
            //     UpdateSP(_shieldMax);
            //     _carrierTransform.GetComponent<DamageBody>().GetShield(_shieldMax);
            // }
        }
    }

    // protected override void SetDefaultStats() 
    // {
    //     _breaking = false;
    //     if (_mySR == null)
    //         _mySR = GetComponent<SpriteRenderer>();
    //     if (_mySR != null)
    //         _mySR.color = new Color(_mySR.color.r, _mySR.color.g, _mySR.color.b, 1f);

    // }

    private void StartRecovering()
    {
        _waitRecover = 5f;
    }

    public void InitializeCarrier(Transform carrier, int maxSP)
    {
        _recoverable = false;
        _carrierTransform = carrier;
        // _shieldMax = maxSP;
        // _currentShield = _shieldMax;

        GetComponent<SpriteRenderer>().sprite = carrier.GetComponent<SpriteRenderer>().sprite;
        GetComponent<SpriteRenderer>().flipY = carrier.GetComponent<SpriteRenderer>().flipY;

        transform.position = _carrierTransform.position;
        transform.rotation = _carrierTransform.rotation;
        transform.localScale = Vector3.one * 1.1f;

        if (carrier.GetComponent<DamageBody>().GetType() == typeof(DamageBody))
            _recoverable = true;
    }

    public void UpdateMaxShieldPoints(int maxSP)
    {
        
    }

    private void UpdateSP(int newSP)
    {
        if (_mySR == null)
            _mySR = GetComponent<SpriteRenderer>();
        // _animator.SetTrigger("TakeDamage");
        // _mySR.color = new Color(_mySR.color.r, _mySR.color.g, _mySR.color.b, ((float)newSP / _shieldMax) + 0.3f);

        // if (newSP < _shieldMax)
        //     StartRecovering();

        // _currentShield = newSP;
        //print($"shield update : {newSP}");
    }

    private void BreakShield()
    {
        if (_breaking == true)
            return;
        //_animator.SetTrigger("Break");
        StartCoroutine(Breaking());
        _carrierTransform = null;
        _breaking = true;
    }

    //public void StartBreaking() => StartCoroutine(Breaking());

    public void Death() => gameObject.SetActive(false);

    private IEnumerator Breaking()
    {
        float timer = 0.5f;
        while (timer > 0)
        {
            if (_mySR == null)
                _mySR = GetComponent<SpriteRenderer>();

            _mySR.color = new Color(_mySR.color.r, _mySR.color.g, _mySR.color.b, 0.3f * (timer / 0.5f));
            transform.localScale = Vector3.one * (1.1f + (2f * (0.5f - timer)));

            timer -= Time.deltaTime;
            yield return null;
        }
    }
}
