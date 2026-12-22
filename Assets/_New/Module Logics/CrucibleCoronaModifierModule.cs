using UnityEngine;

public class CrucibleCoronaModifierModule : Module
{
    [SerializeField] private bool modMainWeaponFirerate;
    [SerializeField] private AnimationCurve mainWeaponFirerateProgression;
    [SerializeField] private bool modSecondaryWeaponFirerate;
    [SerializeField] private AnimationCurve secondaryWeaponFirerateProgression;
    [SerializeField] private bool modRegeneration;
    [SerializeField] private AnimationCurve regenerationProgression;

    public override void Load()
    {
        CrucibleCorona corona = FindObjectOfType<CrucibleCorona>();
        if (modMainWeaponFirerate) corona.SetMainWeaponFirerateProgression(mainWeaponFirerateProgression);
        if (modSecondaryWeaponFirerate) corona.SetSecondaryWeaponFirerateProgression(secondaryWeaponFirerateProgression);
        if (modRegeneration) corona.SetRegenerationProgression(regenerationProgression);
    }
}
