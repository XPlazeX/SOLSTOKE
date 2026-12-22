using UnityEngine;

public class CrucibleWingVisual : MonoBehaviour
{
    [Header("Transforms")]
    [SerializeField] private Transform pivot;
    [SerializeField] private Transform wingRoot;
    [SerializeField] private Transform wingBigPistol;
    [SerializeField] private Transform[] wingSmallPistols = new Transform[8];
    [Header("Offsets")]
    [SerializeField] private float wngByStarSizeOffset = -0.05f;
    [SerializeField, Min(0f)] private float starOffsetSmoothTime = 0.25f;
    [SerializeField] private Vector2 wingBigPistolByHeatRange = new Vector2(0.2f, 1.5f);
    [SerializeField] private Vector2 smallPistolsStepRange = new Vector2(0.2f, 1.5f);
    [SerializeField] private AnimationCurve bigPistolProgression = AnimationCurve.EaseInOut(0f,0f, 1f,1f);
    [SerializeField] private AnimationCurve smallPistolProgression = AnimationCurve.EaseInOut(0f,0f, 1f,1f);
    [Header("Values")]
    [SerializeField] private float smallPistolsCyclesInBigPistol = 80f;
    [Header("Coloring")]
    [SerializeField] private SpriteRenderer bigPistolHeatRenderer;
    [SerializeField] private SpriteRenderer[] smallPistolsHeatRenderers = new SpriteRenderer[8];
    [SerializeField] private Gradient mainGradient;
    [SerializeField] private Gradient smallPistolsGradient;
    [SerializeField] private float bigPistolFullCooldownTime = 1f;
    [SerializeField, Min(0f)] private float smallPistolsFullCooldownTime = 1f;

    private const float ColdHeatRatio = 0.001f;
    private float _bigPistolHeatRatio;
    private float[] _smallPistolsHeatRatios;
    private float _targetStarOffset;
    private bool _hasStarOffset;

    private float BigPistolStroke => wingBigPistolByHeatRange.y - wingBigPistolByHeatRange.x;
    private float SmallPistolsStroke => smallPistolsStepRange.y - smallPistolsStepRange.x;

    private void Awake()
    {
        _smallPistolsHeatRatios = new float[smallPistolsHeatRenderers.Length];
    }

    public void UpdateVisuals(float enginePhase, float phaseOffset, bool isRunning, float t)
    {
        UpdateStarOffset(t);
        ApplyPose(enginePhase, phaseOffset, isRunning);
        BigPistolCooldown(t);
        if (!isRunning) SmallPistolsCooldown(t);
    }

    public void SetStarOffset(float radius, bool immediate = false)
    {
        _targetStarOffset = radius + wngByStarSizeOffset;
        _hasStarOffset = true;
        if (immediate || starOffsetSmoothTime <= 0f)
            ApplyStarOffset(_targetStarOffset);
    }

    private void UpdateStarOffset(float t)
    {
        if (!_hasStarOffset || wingRoot == null) return;

        float blend = starOffsetSmoothTime <= 0f ? 1f : 1f - Mathf.Exp(-t / starOffsetSmoothTime);
        float offset = Mathf.Lerp(wingRoot.localPosition.y, _targetStarOffset, blend);
        if (Mathf.Abs(offset - _targetStarOffset) < 0.00001f)
            offset = _targetStarOffset;
        ApplyStarOffset(offset);
    }

    private void ApplyStarOffset(float offset)
    {
        if (wingRoot == null) return;
        Vector3 position = wingRoot.localPosition;
        position.y = offset;
        wingRoot.localPosition = position;
    }

    public void PulseHeat(float heatRatio)
    {
        _bigPistolHeatRatio = Mathf.Max(_bigPistolHeatRatio, Mathf.Clamp01(heatRatio));
        bigPistolHeatRenderer.color = mainGradient.Evaluate(_bigPistolHeatRatio);
    }

    private void BigPistolCooldown(float t)
    {
        if (_bigPistolHeatRatio <= 0f) return;

        _bigPistolHeatRatio = bigPistolFullCooldownTime <= 0f
            ? 0f : Mathf.Max(0f, _bigPistolHeatRatio - t / bigPistolFullCooldownTime);
        bigPistolHeatRenderer.color = mainGradient.Evaluate(_bigPistolHeatRatio);
    }

    private void SmallPistolsCooldown(float t)
    {
        for (int i = 0; i < smallPistolsHeatRenderers.Length; i++)
        {
            _smallPistolsHeatRatios[i] = CoolHeatRatio(_smallPistolsHeatRatios[i], t, smallPistolsFullCooldownTime);
            smallPistolsHeatRenderers[i].color = smallPistolsGradient.Evaluate(_smallPistolsHeatRatios[i]);
        }
    }

    private static float CoolHeatRatio(float heatRatio, float t, float cooldownTime)
    {
        if (cooldownTime <= 0f) return 0f;

        // Lose 99.9% of the heat over the cooldown time, then finish at exactly zero.
        heatRatio *= Mathf.Pow(ColdHeatRatio, t / cooldownTime);
        return heatRatio <= ColdHeatRatio ? 0f : heatRatio;
    }

    private void ApplyPose(float enginePhase, float phaseOffset, bool isRunning)
    {
        float bigPistolCycle = Mathf.Repeat(enginePhase - phaseOffset, 1f);

        wingBigPistol.localPosition = new Vector3(0f, 
            wingBigPistolByHeatRange.x + bigPistolProgression.Evaluate(bigPistolCycle) * BigPistolStroke, 0f);

        for (int i = 0; i < wingSmallPistols.Length; i++)
        {
            // Offset after multiplying, so whole small-piston cycles cannot cancel the wing offset.
            float smallCycle = Mathf.Repeat(enginePhase * smallPistolsCyclesInBigPistol - phaseOffset
                + (i / (float)wingSmallPistols.Length), 1f);
            bool isLeft = wingSmallPistols[i].localPosition.x < 0f;
            wingSmallPistols[i].localPosition = new Vector3(
                (smallPistolsStepRange.x + smallPistolProgression.Evaluate(smallCycle) * SmallPistolsStroke) * (isLeft ? -1f : 1f),
                wingSmallPistols[i].localPosition.y, 0f);

            if (isRunning)
            {
                _smallPistolsHeatRatios[i] = 1f - smallCycle;
                smallPistolsHeatRenderers[i].color = smallPistolsGradient.Evaluate(_smallPistolsHeatRatios[i]);
            }
        }
    }

}
