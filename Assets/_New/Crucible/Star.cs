using UnityEngine;

public class Star : MonoBehaviour
{
    private const int EMIT_ON_DEFEAT = 100;
    private const float DEFEAT_WIND_LIFETIME = 5f;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteRenderer glowRenderer;
    [SerializeField] private ParticleSystem starwind;
    [SerializeField] private ParticleSystem completedStarwind;
    [SerializeField] private CircleCollider2D circleCollider;
    [SerializeField] private float brightnessPulseOnGrowth = 0.5f;
    [SerializeField] private float brightnessPulseTime = 0.5f;
    [SerializeField] private float starwindEmitOnDamage = 10f;
    [SerializeField] private int baseDamageForEmit = 50;
    [SerializeField, Min(0f)] private float parameterSmoothTime = 0.25f;
    [SerializeField, Min(0f)] private float defeatShrinkTime = 0.5f;

    private static readonly int RadiusId = Shader.PropertyToID("_Radius");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int TemperatureId = Shader.PropertyToID("_Temperature");
    private static readonly int BrightnessId = Shader.PropertyToID("_Brightness");
    private static readonly int CoronaThicknessId = Shader.PropertyToID("_CoronaThickness");

    private StarProfile _starProfile;
    private Material _starMaterial;
    private float _targetHeat;
    private float _displayedHeat;
    private float _brightnessPulseTimer;
    private float _baseBrightness;
    private bool _completed;
    private bool _defeated;
    private float _defeatTimer;
    private float _defeatStartRadius;
    private float _defeatStartBrightness;
    private Vector3 _defeatStartGlowScale;
    private bool _defeatFinished;

    private bool IsFinished => _completed || _defeated;

    public float Radius { get; private set; }
    public float TargetRadius => _defeated ? 0f : _completed ? Radius : (_starProfile == null ? 0f : Mathf.Lerp(
        _starProfile.RadiusRange.x, _starProfile.RadiusRange.y, HeatProgress(_targetHeat)));

    private void Awake()
    {
        if (completedStarwind != null)
            completedStarwind.gameObject.SetActive(false);
    }

    public void SetupProfile(StarProfile starProfile)
    {
        if (IsFinished) return;

        _starProfile = starProfile;
        if (_starMaterial == null)
            _starMaterial = spriteRenderer.material;
        _brightnessPulseTimer = 0f;

        var colorOverLifetimeModule = starwind.colorOverLifetime;
        colorOverLifetimeModule.color = _starProfile.StarwindGradient;

        colorOverLifetimeModule = completedStarwind.colorOverLifetime;
        colorOverLifetimeModule.color = _starProfile.StarwindGradient;
        // The first visible frame already represents StartHeat, without a growth pulse.
        SetHeat(_starProfile.StartHeat, true);
    }

    public void Complete()
    {
        if (_starProfile == null || IsFinished) return;

        _completed = true;
        _brightnessPulseTimer = 0f;
        Radius = _starProfile.CompletedSize;
        _starMaterial.SetFloat(RadiusId, Radius);
        circleCollider.radius = Radius;
        _baseBrightness = _starProfile.CompletedBrightness;
        ApplyBrightness();

        if (completedStarwind != null)
        {
            completedStarwind.gameObject.SetActive(true);
            completedStarwind.Play();
        }
    }

    public void Defeat()
    {
        if (_starProfile == null || IsFinished) return;

        _defeated = true;
        _defeatStartBrightness = _starMaterial.GetFloat(BrightnessId);
        _brightnessPulseTimer = 0f;
        _defeatTimer = 0f;
        _defeatStartRadius = Radius;
        _defeatStartGlowScale = glowRenderer.transform.localScale;
        circleCollider.enabled = false;

        var emissionModule = starwind.emission;
        emissionModule.enabled = false;

        var mainModule = starwind.main;
        mainModule.startLifetime = DEFEAT_WIND_LIFETIME;

        UpdateDefeat(0f);
    }

    private void UpdateDefeat(float deltaTime)
    {
        if (_defeatFinished) return;

        _defeatTimer += deltaTime;
        float progress = defeatShrinkTime <= 0f ? 1f : Mathf.Clamp01(_defeatTimer / defeatShrinkTime);
        Radius = Mathf.Lerp(_defeatStartRadius, 0f, progress);
        _starMaterial.SetFloat(RadiusId, Radius);
        _starMaterial.SetFloat(BrightnessId, Mathf.Lerp(_defeatStartBrightness, 10f, progress));
        circleCollider.radius = Radius;
        glowRenderer.transform.localScale = Vector3.Lerp(_defeatStartGlowScale, Vector3.zero, progress);

        if (progress >= 1f)
        {
            _defeatFinished = true;
            starwind.Emit(EMIT_ON_DEFEAT);
            spriteRenderer.enabled = false;
            glowRenderer.enabled = false;
        }
    }

    private void Update()
    {
        if (_defeated)
        {
            UpdateDefeat(Time.deltaTime);
            return;
        }

        if (_starProfile == null || _completed) return;

        bool heatChanged = _displayedHeat != _targetHeat;
        bool wasPulsing = _brightnessPulseTimer > 0f;
        if (heatChanged)
        {
            float blend = parameterSmoothTime <= 0f ? 1f : 1f - Mathf.Exp(-Time.deltaTime / parameterSmoothTime);
            _displayedHeat = Mathf.Lerp(_displayedHeat, _targetHeat, blend);
            // A relative tolerance also finishes at high heat / high FPS, where float Lerp can stall.
            if (Mathf.Abs(_displayedHeat - _targetHeat) <= Mathf.Max(1, _starProfile.MaxHeat) * 0.00001f)
                _displayedHeat = _targetHeat;
            ApplyHeatParameters();
        }

        _brightnessPulseTimer = Mathf.Max(0f, _brightnessPulseTimer - Time.deltaTime);
        if (heatChanged || wasPulsing)
            ApplyBrightness();
    }

    public void SetHeat(int heat, bool immediate = false)
    {
        if (_starProfile == null || IsFinished) return;

        _targetHeat = Mathf.Clamp(heat, 0, Mathf.Max(0, _starProfile.MaxHeat));
        if (immediate || parameterSmoothTime <= 0f)
        {
            _displayedHeat = _targetHeat;
            ApplyHeatParameters();
            ApplyBrightness();
        }
    }

    private float HeatProgress(float heat)
    {
        return Mathf.Clamp01(heat / Mathf.Max(1, _starProfile.MaxHeat));
    }

    private void ApplyHeatParameters()
    {
        float heatProgress = HeatProgress(_displayedHeat);

        Radius = Mathf.Lerp(_starProfile.RadiusRange.x, _starProfile.RadiusRange.y, heatProgress);
        _starMaterial.SetFloat(RadiusId, Radius);
        circleCollider.radius = Radius;

        _starMaterial.SetColor(ColorId, _starProfile.TintProgression.Evaluate(heatProgress));

        float temperature = Mathf.Lerp(_starProfile.TemperatureRange.x, _starProfile.TemperatureRange.y, heatProgress);
        _starMaterial.SetFloat(TemperatureId, temperature);
        _baseBrightness = Mathf.Lerp(_starProfile.BrightnessRange.x, _starProfile.BrightnessRange.y, heatProgress);

        float coronaThickness = Mathf.Lerp(_starProfile.CoronaThicknessRange.x, _starProfile.CoronaThicknessRange.y, heatProgress);
        _starMaterial.SetFloat(CoronaThicknessId, coronaThickness);

        float glowSize = Mathf.Lerp(_starProfile.GlowSizeRange.x, _starProfile.GlowSizeRange.y, heatProgress);
        glowRenderer.transform.localScale = new Vector3(glowSize, glowSize, 1f);
        glowRenderer.color = _starProfile.GlowGradient.Evaluate(heatProgress);

        var mainModule = starwind.main;
        mainModule.startLifetime = Mathf.Lerp(_starProfile.StarwindLifetimeRange.x, _starProfile.StarwindLifetimeRange.y, heatProgress);
        var emissionModule = starwind.emission;
        emissionModule.rateOverTime = Mathf.Lerp(_starProfile.StarwindEmissionRange.x, _starProfile.StarwindEmissionRange.y, heatProgress);
    }

    private void ApplyBrightness()
    {
        float pulse = 0f;
        if (_brightnessPulseTimer > 0f && brightnessPulseTime > 0f)
        {
            float progress = Mathf.Clamp01(1f - _brightnessPulseTimer / brightnessPulseTime);
            pulse = Mathf.Max(0f, brightnessPulseOnGrowth) * Mathf.Sin(progress * Mathf.PI);
        }
        _starMaterial.SetFloat(BrightnessId, _baseBrightness + pulse);
    }

    public void TriggerGrowth()
    {
        if (IsFinished) return;

        // Renew an active pulse on its rising half without dropping its brightness.
        _brightnessPulseTimer = _brightnessPulseTimer > 0f
            ? Mathf.Max(_brightnessPulseTimer, brightnessPulseTime - _brightnessPulseTimer)
            : Mathf.Max(0f, brightnessPulseTime);
        if (brightnessPulseTime <= 0f)
        {
            _brightnessPulseTimer = 0f;
            ApplyBrightness();
        }
    }

    public void TriggerDamage(int dmg)
    {
        if (IsFinished || dmg <= 0) return;
        float m = (float)dmg / Mathf.Max(1, baseDamageForEmit);
        starwind.Emit(Mathf.CeilToInt(starwindEmitOnDamage * m));
    }

    private void OnDestroy()
    {
        if (_starMaterial != null)
            Destroy(_starMaterial);
    }
}
