using UnityEngine;

public class CrucibleHeatHandler : MonoBehaviour
{
    [SerializeField] private float handledHeat = 10f;
    [SerializeField] private Orb heatOrbPrefab;
    [SerializeField] private int ramCores = 1;
    [SerializeField] private bool doubleRamCores = false;
    [Header("Visual")]
    [SerializeField] private AnimationCurve heatOrbSizeProgression = AnimationCurve.EaseInOut(0f, 0.2f, 1f, 1f);
    [SerializeField] private AnimationCurve heatOrbTrailLifetimeProgression = AnimationCurve.EaseInOut(0f, 0.1f, 1f, 0.3f);
    [SerializeField] private float visualUpdateTime = 0.1f;
    [SerializeField] private SpriteRenderer glowSpriteRenderer;
    [SerializeField] private Gradient glowGradient;
    [SerializeField] private AnimationCurve glowSizeProgression = AnimationCurve.EaseInOut(0f, 0.1f, 1f, 1.5f);
    [SerializeField] private float coronaTopPart = 0.15f;
    [SerializeField] private ParticleSystem coronedParticleSystem;
    [SerializeField] private float coronedTopEmissionOverTime = 50f;
    [SerializeField] private AnimationCurve coronedProgression = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private bool _released = false;
    private float _visualTimer;
    private float _cachedRange100;

    private void OnEnable() {
        _cachedRange100 = Crucible.Range100;
    }

    void Update()
    {
        _visualTimer -= Time.deltaTime;

        if (_visualTimer > 0f) return;

        float effeciency = Crucible.GetEffeciencyFromPosition(transform.position);
        if (glowSpriteRenderer != null)
        {
            glowSpriteRenderer.color = glowGradient.Evaluate(effeciency);
            glowSpriteRenderer.transform.localScale = Vector3.one * glowSizeProgression.Evaluate(effeciency);
        }
        if (coronedParticleSystem != null)
        {
            var emission = coronedParticleSystem.emission;
            emission.enabled = effeciency >= (1f - coronaTopPart);

            float distanceToCrucible = (transform.position - Crucible.Position).magnitude;
            float emissionPower = coronedProgression.Evaluate(Mathf.Clamp01((_cachedRange100 - distanceToCrucible) / distanceToCrucible));
            emission.rateOverTimeMultiplier = coronedTopEmissionOverTime * emissionPower;

            var velocityOverLifetime = coronedParticleSystem.velocityOverLifetime;
            velocityOverLifetime.speedModifierMultiplier = emissionPower;
        }

        _visualTimer = visualUpdateTime;
    }

    public void ReleaseHeat()
    {
        if (_released) return;
        _released = true;

        Orb heatOrb = Pool.Spawn(heatOrbPrefab, transform.position, Quaternion.identity);

        float effeciency = Crucible.GetEffeciencyFromPosition(transform.position);
        float callbackHeat = handledHeat * effeciency;

        heatOrb.Set(Crucible.Transform, OnHeatOrbReachCrucible, callbackHeat);

        FXModifier fx = heatOrb.GetComponent<FXModifier>();
        if (fx == null) return;
        fx.SetTransformScale(heatOrbSizeProgression.Evaluate(effeciency));
        fx.SetTrailColor(glowGradient.Evaluate(effeciency));
        fx.SetTrailLifetime(heatOrbTrailLifetimeProgression.Evaluate(effeciency));
    }

    public void RamReleaseCores()
    {
        for (int i = 0; i < ramCores; i++)
        {
            PlayerHeatCoresHandler.ChargeCore(doubleRamCores);
        }
    }

    private void OnHeatOrbReachCrucible(GameObject orb, float heat)
    {
        Crucible.GetHealth(Mathf.CeilToInt(heat));
    }
}
