
using UnityEngine;
using UnityEngine.UI;

public class HeatCoreIcon : MonoBehaviour
{
    [SerializeField] private CanvasGroup enablingGroup;
    [SerializeField] private Image coloringImage;
    [SerializeField] private Color chargedColor;
    [SerializeField] private Color doubleChargedColor;

    public void SetState(State state)
    {
        enablingGroup.alpha = state == State.Empty ? 0f : 1f;
        coloringImage.color = state == State.DoubleCharged ? doubleChargedColor : chargedColor;
    }

    public enum State
    {
        Empty,
        Charged,
        DoubleCharged
    }
}
