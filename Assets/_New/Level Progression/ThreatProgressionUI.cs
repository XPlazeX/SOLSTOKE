using UnityEngine;
using UnityEngine.UI;

public class ThreatProgressionUI : MonoBehaviour
{
    [SerializeField] private ThreatController threatController;
    [SerializeField] private Image threatFill;
    [SerializeField] private GameObject[] threatStepIndicators;

    void OnEnable()
    {
        if (threatController == null)
        {
            threatController = GameObject.FindObjectOfType<ThreatController>();
        }

        if (threatController != null)
        {
            threatController.ThreatChanged += OnThreatChanged;
            threatController.ThreatStepChanged += OnThreatStepChanged;
            OnThreatChanged(threatController.CurrentThreat);
            OnThreatStepChanged(threatController.CurrentThreatStep);
        }
    }

    void OnDisable()
    {
        if (threatController != null)
        {
            threatController.ThreatChanged -= OnThreatChanged;
            threatController.ThreatStepChanged -= OnThreatStepChanged;
        }
    }

    public void OnThreatChanged(float t)
    {
        if (threatController == null) return;

        threatFill.fillAmount = threatController.Maxed ? 1f : threatController.CurrentThreatNormalized;
    }

    public void OnThreatStepChanged(int s)
    {
        if (threatController == null) return;

        for (int i = 0; i < threatStepIndicators.Length; i++)
        {
            threatStepIndicators[i].SetActive(i < s);
        }
    }
}
