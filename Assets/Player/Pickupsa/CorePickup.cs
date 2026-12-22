using UnityEngine;

public class CorePickup : Pickup
{
    [SerializeField] private bool charged;

    protected override void Picked()
    {
        PlayerHeatCoresHandler.ChargeCore(charged);
        base.Picked();
    }
}
