using UnityEngine;

public class CrucibleCorona : MonoBehaviour
{
    [SerializeField] private PlayerShipState playerShipState;
    [SerializeField] private float radius = 10f;
    [SerializeField] private AnimationCurve mainWeaponFirerateProgression = AnimationCurve.Linear(0, 1, 1, 1);
    [SerializeField] private AnimationCurve secondaryWeaponFirerateProgression = AnimationCurve.Linear(0, 1, 1, 1);
    [SerializeField] private float topRegenerationReload = 0.1f;
    [SerializeField] private AnimationCurve regenerationProgression = AnimationCurve.Linear(0, 1, 1, 1);
    [SerializeField] private ParticleSystem coronaVisualParicleSystem;

    private float _baseCoronaEmission;
    private float _baseRadius = 1f;
    private float _regenerationTimer;
    private AnimationCurve _mainWeaponFirerateProgression;
    private AnimationCurve _secondaryWeaponFirerateProgression;
    private AnimationCurve _regenerateProgression;
    private bool _extinguished = false;

    public int RegenerateAmount {get; private set;} = 1;

    public static bool IsPlayerInside {get; private set;} = false;

    private void Start() {
        _secondaryWeaponFirerateProgression = secondaryWeaponFirerateProgression;
        _mainWeaponFirerateProgression = mainWeaponFirerateProgression;
        _regenerateProgression = regenerationProgression;
    }

    void Update()
    {
        _regenerationTimer -= Time.deltaTime;
        if (_extinguished || Player.PlayerTransform == null) return;

        float distance = Vector3.Distance(Player.PlayerTransform.position, transform.position);

        IsPlayerInside = distance <= radius;
        
        if (IsPlayerInside)
        {
            float regenerationPercentage = Mathf.Clamp01(1f - (distance / radius));
            float regenerationEffeciency = _regenerateProgression.Evaluate(regenerationPercentage) * RR.Get(RuntimeStat.CrucibleCoronaRegenerationMultiplier);

            _regenerationTimer = Mathf.Min(_regenerationTimer, topRegenerationReload / regenerationEffeciency);

            if (_regenerationTimer <= 0f)
            {
                playerShipState.RegenerateHealth(RegenerateAmount);
                _regenerationTimer = topRegenerationReload / regenerationEffeciency;
            }
        }
    }

    public void SetupFromStarProfile(StarProfile starProfile)
    {
        _baseRadius = starProfile.CoronaSizeProgression.x;
        topRegenerationReload = starProfile.BaseCoronaRegenReload;
        var emission = coronaVisualParicleSystem.emission;
        _baseCoronaEmission = emission.rateOverTimeMultiplier;
    }

    public void SetRadius(float newRadius)
    {
        if (_extinguished) return;
        radius = newRadius;

        var shape = coronaVisualParicleSystem.shape;
        shape.radius = newRadius;

        var emission = coronaVisualParicleSystem.emission;
        emission.rateOverTimeMultiplier = newRadius / _baseRadius * _baseCoronaEmission;
    }

    public void Extinguish()
    {
        if (_extinguished) return;

        var emission = coronaVisualParicleSystem.emission;
        emission.rateOverTimeMultiplier = 0f;

        _extinguished = true;
    }

    public float GetFirerateMultiplier(Vector3 worldPosition, bool main = true)
    {
        if (_extinguished) return 1f;

        float distance = Vector3.Distance(worldPosition, transform.position);
        float fireratePercentage = Mathf.Clamp01(1f - (distance / radius));
        float mult = RR.Get(RuntimeStat.CrucibleCoronaFirerateMultiplier);

        return mult * (main ? _mainWeaponFirerateProgression.Evaluate(fireratePercentage) : _secondaryWeaponFirerateProgression.Evaluate(fireratePercentage));
    }

    public void SetMainWeaponFirerateProgression(AnimationCurve ac)
    {
        mainWeaponFirerateProgression = ac;
        _mainWeaponFirerateProgression = ac;
    }

    public void SetSecondaryWeaponFirerateProgression(AnimationCurve ac)
    {
        secondaryWeaponFirerateProgression = ac;
        _secondaryWeaponFirerateProgression = ac;
    }

    public void SetRegenerationProgression(AnimationCurve ac)
    {
        regenerationProgression = ac;
        _regenerateProgression = ac;
    }
    
}
