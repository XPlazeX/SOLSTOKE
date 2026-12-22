using UnityEngine;

public class AttackIndicator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] spriteIndicators;
    [SerializeField] private LineRenderer[] lineIndicators;
    [SerializeField] private Gradient warningGradient;

    private float triggerStartTime;
    private float triggerDuration;

    private void Awake()
    {
        SetColor(warningGradient.Evaluate(1f));
    }

    public void Trigger(float t)
    {
        triggerStartTime = Time.time;
        triggerDuration = Mathf.Max(0f, t);
        SetColor(warningGradient.Evaluate(triggerDuration > 0f ? 0f : 1f));
    }

    private void Update()
    {
        if (triggerDuration <= 0f) return;

        float progress = Mathf.Clamp01((Time.time - triggerStartTime) / triggerDuration);
        SetColor(warningGradient.Evaluate(progress));

        if (progress >= 1f) triggerDuration = 0f;
    }

    private void SetColor(Color color)
    {
        foreach (SpriteRenderer indicator in spriteIndicators)
        {
            if (indicator != null) indicator.color = color;
        }

        foreach (LineRenderer indicator in lineIndicators)
        {
            if (indicator == null) continue;

            Gradient gradient = indicator.colorGradient;
            GradientColorKey[] colorKeys = gradient.colorKeys;
            GradientAlphaKey[] alphaKeys = gradient.alphaKeys;

            for (int i = 0; i < colorKeys.Length; i++)
            {
                colorKeys[i].color = color;
            }

            // for (int i = 0; i < alphaKeys.Length; i++)
            // {
            //     alphaKeys[i].alpha = alphaKeys[i].alpha * color.a;
            // }

            gradient.SetKeys(colorKeys, alphaKeys);
            indicator.colorGradient = gradient;
        }
    }
}
