using UnityEngine;

public class ThreatProgressionUI : MonoBehaviour
{
    [SerializeField] private ThreatController threatController;
    [SerializeField] private ProgressBarVisual bar = new ProgressBarVisual();

    private LevelThreatProgressionData progressionData;
    private float[] cumulativeThreat;
    private float displayedProgress;

    private void OnEnable()
    {
        if (threatController == null)
            threatController = FindObjectOfType<ThreatController>();
        if (threatController == null) return;

        threatController.ProgressionConfigured += SyncProgression;
        threatController.ThreatChanged += OnThreatChanged;
        SyncProgression();
    }

    private void OnDisable()
    {
        if (threatController == null) return;

        threatController.ThreatChanged -= OnThreatChanged;
        threatController.ProgressionConfigured -= SyncProgression;
    }

    private void Update()
    {
        bar.UpdatePulse(Time.unscaledDeltaTime);
    }

    private void SyncProgression()
    {
        progressionData = threatController.ProgressionData;
        int stepCount = progressionData != null ? Mathf.Max(0, progressionData.MaxThreatStep) : 0;
        cumulativeThreat = new float[stepCount + 1];

        // Each stage pays the cost of entering the next stage.
        for (int i = 0; i < stepCount; i++)
        {
            cumulativeThreat[i + 1] = cumulativeThreat[i] + Mathf.Max(0f, progressionData.GetThreatStep(i).requiringThreat);
        }

        bar.SetMarkerCount(stepCount);
        for (int i = 0; i < stepCount; i++)
        {
            float position = i == stepCount - 1 ? 1f : Normalize(cumulativeThreat[i + 1]);
            bar.PositionMarker(i, position);
        }

        bar.ResetPulse();
        displayedProgress = ReadProgress();
        bar.SetProgress(displayedProgress);
        UpdateMilestones();
    }

    private void OnThreatChanged(float _)
    {
        if (progressionData != threatController.ProgressionData) return;

        float progress = ReadProgress();
        if (progress > displayedProgress)
        {
            displayedProgress = progress;
            bar.SetProgress(progress);
            bar.Pulse();
        }

        UpdateMilestones();
    }

    private float ReadProgress()
    {
        if (progressionData == null) return 0f;
        if (threatController.Maxed) return 1f;

        float completedThreat = cumulativeThreat[threatController.CurrentThreatStep];
        return Normalize(completedThreat + threatController.CurrentThreat);
    }

    private float Normalize(float threat)
    {
        float totalThreat = cumulativeThreat[cumulativeThreat.Length - 1];
        return totalThreat > 0f ? Mathf.Clamp01(threat / totalThreat) : 0f;
    }

    private void UpdateMilestones()
    {
        for (int i = 0; i < cumulativeThreat.Length - 1; i++)
        {
            bar.SetMarkerReached(i, i < threatController.CurrentThreatStep);
        }
    }
}
