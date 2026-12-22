using UnityEngine;

public class RRStatModifierModule : Module
{
    [SerializeField] private RRModifiersBlock modifiersBlock;

    public override void Load()
    {
        modifiersBlock.Cast();
    }
}
