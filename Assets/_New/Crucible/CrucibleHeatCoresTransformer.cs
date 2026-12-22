using UnityEngine;

public class CrucibleHeatCoresTransformer : MonoBehaviour
{
    [SerializeField] private HeatCoresPort heatCoresPort;

    private Crucible _crucible;

    private void OnEnable() {
        _crucible = GetComponentInParent<Crucible>();
        Crucible.HealthChanged += OnCrucibleHealthChanged;

        if (heatCoresPort != null)
        {
            heatCoresPort.PlayerHeatTaked += OnPlayerHeatTaked;
        
        }

        OnCrucibleHealthChanged(0);
    }

    void OnDisable()
    {
        Crucible.HealthChanged -= OnCrucibleHealthChanged;

        if (heatCoresPort != null)
        {
            heatCoresPort.PlayerHeatTaked -= OnPlayerHeatTaked;
        }
    }

    private void OnPlayerHeatTaked(int h)
    {
        if (_crucible == null) return;

        int portTaken = heatCoresPort.GetPortHeat();

        Crucible.GetHealth(portTaken);
    }

    private void OnCrucibleHealthChanged(int h)
    {
        heatCoresPort.SetMaxStoringHeat(_crucible == null ? 0 : _crucible.MaxHealth);
    }
}
