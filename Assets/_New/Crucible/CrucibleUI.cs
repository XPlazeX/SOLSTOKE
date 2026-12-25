using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CrucibleUI : MonoBehaviour
{
    [SerializeField] private Crucible crucible;
    [SerializeField] private ProgressBarVisual bar = new ProgressBarVisual();
    [SerializeField] private Image rallyFill;
    [SerializeField] private TMP_Text heatText;
    [SerializeField] private GameObject upgradeIndicator;
    [SerializeField] private GameObject warningIndicator;
    [SerializeField, Min(0)] private int warningHeat = 100;
    [SerializeField, Min(0f)] private float rallyDelay = 0.45f;
    [SerializeField, Min(0f)] private float rallyDuration = 0.65f;
    [SerializeField, Min(0f)] private float textDuration = 0.3f;

    private StarProfile heatProfile;
    private int[] milestones = Array.Empty<int>();
    private int maxHeat;
    private int targetHeat;
    private float displayedHeat;
    private float textStart;
    private float textElapsed;
    private int lastTextHeat;
    private float rallyProgress;
    private float rallyStart;
    private float rallyElapsed;

    private void OnEnable()
    {
        if (crucible == null) return;

        Crucible.HealthChanged += OnHeatChanged;
        crucible.UpgradeAvailabilityChanged += UpdateUpgradeIndicator;
        SyncHeat();
        UpdateUpgradeIndicator();
    }

    private void OnDisable()
    {
        Crucible.HealthChanged -= OnHeatChanged;
        if (crucible != null)
            crucible.UpgradeAvailabilityChanged -= UpdateUpgradeIndicator;
    }

    private void Update()
    {
        float deltaTime = Time.unscaledDeltaTime;
        bar.UpdatePulse(deltaTime);

        if (displayedHeat != targetHeat)
        {
            textElapsed += deltaTime;
            displayedHeat = Mathf.SmoothStep(textStart, targetHeat, Mathf.Clamp01(textElapsed / textDuration));
            UpdateText();
        }

        float progress = Normalize(targetHeat);
        if (rallyProgress > progress)
        {
            rallyElapsed += deltaTime;
            if (rallyElapsed >= rallyDelay)
            {
                float t = rallyDuration > 0f ? (rallyElapsed - rallyDelay) / rallyDuration : 1f;
                float trailingProgress = Mathf.SmoothStep(rallyStart, progress, Mathf.Clamp01(t));
                rallyProgress = Mathf.Min(rallyProgress, trailingProgress);
                UpdateRallyFill(progress);
            }
        }
    }

    private void SyncHeat()
    {
        heatProfile = crucible.HeatProfile;
        maxHeat = crucible.MaxHealth;
        targetHeat = crucible.Health;
        milestones = heatProfile?.HeatProgressionSteps ?? Array.Empty<int>();
        bar.SetMarkerCount(milestones.Length);
        for (int i = 0; i < milestones.Length; i++)
        {
            bar.PositionMarker(i, Normalize(milestones[i]));
        }

        bar.ResetPulse();
        rallyProgress = Normalize(targetHeat);
        bar.SetProgress(rallyProgress);
        UpdateRallyFill(rallyProgress);
        displayedHeat = targetHeat;
        lastTextHeat = -1;
        UpdateText();
        UpdateMilestonesAndWarning();
    }

    private void OnHeatChanged(int _)
    {
        if (crucible == null) return;
        if (heatProfile != crucible.HeatProfile || maxHeat != crucible.MaxHealth)
        {
            SyncHeat();
            return;
        }

        int heat = crucible.Health;
        if (heat == targetHeat) return;

        int previousHeat = targetHeat;
        targetHeat = heat;
        float progress = Normalize(heat);
        bar.SetProgress(progress);

        if (heat < previousHeat)
        {
            rallyProgress = Mathf.Max(rallyProgress, Normalize(previousHeat));
            rallyStart = rallyProgress;
            rallyElapsed = 0f;
            UpdateRallyFill(progress);
        }
        else
        {
            bar.Pulse();
            if (progress >= rallyProgress)
            {
                rallyProgress = progress;
                UpdateRallyFill(progress);
            }
        }

        textStart = displayedHeat;
        textElapsed = 0f;
        if (textDuration <= 0f)
        {
            displayedHeat = targetHeat;
            UpdateText();
        }

        UpdateMilestonesAndWarning();
    }

    private void UpdateRallyFill(float progress)
    {
        if (rallyFill == null) return;

        ProgressBarVisual.SetFill(rallyFill, rallyProgress);
        rallyFill.enabled = rallyProgress > progress;
    }

    private void UpdateMilestonesAndWarning()
    {
        for (int i = 0; i < milestones.Length; i++)
        {
            bar.SetMarkerReached(i, crucible.PeakHeat >= milestones[i]);
        }

        if (warningIndicator != null)
            warningIndicator.SetActive(heatProfile != null && targetHeat <= warningHeat);
    }

    private void UpdateUpgradeIndicator()
    {
        if (upgradeIndicator != null)
            upgradeIndicator.SetActive(crucible.HasPendingUpgrade);
    }

    private void UpdateText()
    {
        int heat = Mathf.RoundToInt(displayedHeat);
        if (heatText != null && heat != lastTextHeat)
        {
            heatText.text = $"{heat}/{maxHeat}";
            lastTextHeat = heat;
        }
    }

    private float Normalize(int heat)
    {
        return maxHeat > 0 ? (float)heat / maxHeat : 0f;
    }
}
