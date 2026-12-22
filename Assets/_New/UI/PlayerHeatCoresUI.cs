using System.Collections.Generic;
using UnityEngine;

public class PlayerHeatCoresUI : MonoBehaviour
{
    [SerializeField] private PlayerHeatCoresHandler playerHeatCoresHandler;
    [SerializeField] private Transform heatCoresParent;
    [SerializeField] private HeatCoreIcon heatCoreIconPrefab;
    [SerializeField] private float placeRadius;
    [SerializeField] private float placeStepAngle;

    private List<HeatCoreIcon> _placedHeatCores = new List<HeatCoreIcon>();

    private void OnEnable() {
        playerHeatCoresHandler.CoresChanged += OnCoresChanged;
        RebuildLayout();
    }

    void OnDisable()
    {
        playerHeatCoresHandler.CoresChanged -= OnCoresChanged;
    }

    public void RebuildLayout()
    {
        for (int i = 0; i < _placedHeatCores.Count; i++)
        {
            if (_placedHeatCores[i] != null) Destroy(_placedHeatCores[i].gameObject);
        }

        _placedHeatCores = new List<HeatCoreIcon>();
        int count = Mathf.Max(0, playerHeatCoresHandler.MaxCores);

        Vector3 placePosition = Quaternion.Euler(0f, 0f, -placeStepAngle / 2f * (count - 1)) * (Vector3.down * placeRadius);

        for (int i = 0; i < count; i++)
        {
            HeatCoreIcon heatCoreIcon = Instantiate(heatCoreIconPrefab, transform.position + placePosition, Quaternion.identity);
            heatCoreIcon.transform.SetParent(heatCoresParent);
            _placedHeatCores.Add(heatCoreIcon);

            placePosition = Quaternion.Euler(0f, 0f, placeStepAngle) * placePosition;
        }

        RefreshCoreIcons();
    }

    public void RefreshCoreIcons()
    {
        for (int i = 0; i < _placedHeatCores.Count; i++)
        {
            int heat = playerHeatCoresHandler.HandledCores[i];
            if (heat >= playerHeatCoresHandler.DoubleHeatInCore) _placedHeatCores[i].SetState(HeatCoreIcon.State.DoubleCharged);
            else if (heat >= playerHeatCoresHandler.HeatInCore) _placedHeatCores[i].SetState(HeatCoreIcon.State.Charged);
            else _placedHeatCores[i].SetState(HeatCoreIcon.State.Empty);
        }
    }

    private void OnCoresChanged()
    {
        RefreshCoreIcons();
    }
}
