public class DamageToRamShieldModule : Module
{
    private void OnEnable() {
        ModuleEventBus.PlayerDamageTaked += OnDamageTaken;
    }

    private void OnDisable() {
        ModuleEventBus.PlayerDamageTaked += OnDamageTaken;
    }

    private void OnDamageTaken(int dmg)
    {
        PlayerRamsHandler.TryRam(false);
    }
}
