using UnityEngine;

public class CrucibleCatchersVisualAdapter : MonoBehaviour
{
    [SerializeField] private CrucibleCatcherVisual[] crucibleCatcherVisuals = new CrucibleCatcherVisual[0];

    public bool IsIdle
    {
        get
        {
            foreach (var visual in crucibleCatcherVisuals)
            {
                if (visual != null && !visual.IsIdle) return false;
            }
            return true;
        }
    }

    public bool IsCaught
    {
        get
        {
            foreach (var visual in crucibleCatcherVisuals)
            {
                if (visual != null && !visual.IsCaught) return false;
            }
            return true;
        }
    }

    public float TensionProgress
    {
        get
        {
            // Follow the slowest visual so the player arrives when all hooks are tensioned.
            float progress = 1f;
            foreach (var visual in crucibleCatcherVisuals)
            {
                if (visual != null) progress = Mathf.Min(progress, visual.TensionProgress);
            }
            return progress;
        }
    }

    public void Catch()
    {
        foreach (var visual in crucibleCatcherVisuals)
        {
            if (visual != null) visual.Catch();
        }
    }

    public void Release()
    {
        foreach (var visual in crucibleCatcherVisuals)
        {
            if (visual != null) visual.Release();
        }
    }
}
