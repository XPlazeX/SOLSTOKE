using UnityEngine;

public class SimpleDevice : Device
{
    [SerializeField] private float chargeSpeed = 1f;
    [SerializeField] private float chargeLoseSpeed = 2f;
    [SerializeField][Range(0, 1f)] private float useAmortization = 0.2f;

    protected override void Update()
    {
        if (!CanOperate)
        {
            SetCharge(Mathf.Min(MaxCharge, _currentCharge - chargeLoseSpeed * Time.deltaTime));
            return;
        }

        base.Update();

        if (PlayerInput.MainUp && _currentCharge >= MaxCharge)
        {
            StartRelease();
            EndRelease();
            return;
        }

        if (PlayerInput.MainPressed)
        {
            SetCharge(Mathf.Min(MaxCharge, _currentCharge + (chargeSpeed * Time.deltaTime * Crucible.GetFirerateMultiplierFromPosition(Player.Position, false))));
        } 
        else if (!PlayerInput.MainPressed)
        {
            SetCharge(Mathf.Min(MaxCharge, _currentCharge - chargeLoseSpeed * Time.deltaTime));
        }
    }

    protected override void StartRelease()
    {
        SetCharge(MaxCharge * useAmortization);

        base.StartRelease();
    }
}
