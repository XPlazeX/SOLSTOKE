using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public sealed class ProgressBarVisual
{
    [SerializeField] private Image fill;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color pulseColor = Color.white;
    [SerializeField, Min(0f)] private float pulseDuration = 0.35f;
    [SerializeField] private Sprite unreachedSprite;
    [SerializeField] private Sprite reachedSprite;
    [SerializeField] private List<Image> markers = new List<Image>();

    private float pulseRemaining;

    public void SetProgress(float progress)
    {
        SetFill(fill, progress);
    }

    // The fill's sizeDelta supplies the end caps. Its anchors span the measured progress.
    public static void SetFill(Image image, float progress)
    {
        if (image == null) return;

        RectTransform rect = image.rectTransform;
        Vector2 anchor = rect.anchorMax;
        anchor.x = Mathf.Clamp01(progress);
        rect.anchorMax = anchor;
    }

    public void SetMarkerCount(int count)
    {
        if (markers.Count == 0) return;

        Image template = markers[0];
        while (markers.Count < count)
        {
            markers.Add(UnityEngine.Object.Instantiate(template, template.transform.parent));
        }

        for (int i = 0; i < markers.Count; i++)
        {
            markers[i].gameObject.SetActive(i < count);
        }
    }

    public void PositionMarker(int index, float position)
    {
        if (index >= markers.Count) return;

        RectTransform rect = markers[index].rectTransform;
        float anchor = Mathf.Clamp01(position);
        rect.anchorMin = new Vector2(anchor, rect.anchorMin.y);
        rect.anchorMax = new Vector2(anchor, rect.anchorMax.y);
    }

    public void SetMarkerReached(int index, bool reached)
    {
        if (index < markers.Count)
            markers[index].sprite = reached ? reachedSprite : unreachedSprite;
    }

    public void ResetPulse()
    {
        pulseRemaining = 0f;
        if (fill != null) fill.color = normalColor;
    }

    public void Pulse()
    {
        pulseRemaining = pulseDuration;
        if (fill != null && pulseRemaining > 0f) fill.color = pulseColor;
    }

    public void UpdatePulse(float deltaTime)
    {
        if (pulseRemaining <= 0f) return;

        pulseRemaining = Mathf.Max(0f, pulseRemaining - deltaTime);
        if (fill != null)
            fill.color = Color.Lerp(normalColor, pulseColor, pulseRemaining / pulseDuration);
    }
}
