using System;

public static class ModuleEventBus
{
    public static event Action MainWeaponPrepared;
    public static event Action MainWeaponAttacked;
    public static event Action SecondaryWeaponCharged;
    public static event Action SecondaryWeaponUsed;

    public static event Action PlayerRammed;
    public static event Action HeatCoreTaked;
    public static event Action HeatCoreDelivered;
    public static event Action ChargedHeatCoreTaked;
    public static event Action ChargedHeatCoreDelivered;

    public static event Action<int> PlayerDamageTaked;
    public static event Action<int> PlayerRegenerated;
    public static event Action PlayerCollided;

    public static event Action<int> CrucibleDamageTaked;
    public static event Action<int> CrucibleHeatTaked;

    public static event Action BonusPicked;
    public static event Action ObstacleDestroyed;
    public static event Action DeathPenaltyEntered;
    public static event Action DeathPenaltyExited;

    public static event Action<EnemyHandle> EnemyKilled;

    public static bool IsPlayerInCorona => CrucibleCorona.IsPlayerInside;
    public static bool IsPlayerInRange100 => Crucible.IsPlayerInRange100;
    public static bool IsPlayerInRangeMid => Crucible.IsPlayerInRangeMid;
    public static bool IsPlayerInRangeFar => Crucible.IsPlayerInRangeFar;

    public static bool IsRamShieldRaised => PlayerRamsHandler.IsShieldRaised;

    public static int HandlingHeatCores => PlayerHeatCoresHandler.CurrentCores;

    public static void RaiseMainWeaponPrepared() => MainWeaponPrepared?.Invoke();
    public static void RaiseMainWeaponAttacked() => MainWeaponAttacked?.Invoke();
    public static void RaiseSecondaryWeaponCharged() => SecondaryWeaponCharged?.Invoke();
    public static void RaiseSecondaryWeaponUsed() => SecondaryWeaponUsed?.Invoke();
    public static void RaisePlayerRammed() => PlayerRammed?.Invoke();
    public static void RaiseHeatCoreTaked() => HeatCoreTaked?.Invoke();
    public static void RaiseHeatCoreDelivered() => HeatCoreDelivered?.Invoke();
    public static void RaiseChargedHeatCoreTaked() => ChargedHeatCoreTaked?.Invoke();
    public static void RaiseChargedHeatCoreDelivered() => ChargedHeatCoreDelivered?.Invoke();
    public static void RaisePlayerDamageTaked(int dmg) => PlayerDamageTaked?.Invoke(dmg);
    public static void RaisePlayerRegenerated(int hp) => PlayerRegenerated?.Invoke(hp);
    public static void RaisePlayerCollided() => PlayerCollided?.Invoke();
    public static void RaiseCrucibleDamageTaked(int dmg) => CrucibleDamageTaked?.Invoke(dmg);
    public static void RaiseCrucibleHeatTaked(int hp) => CrucibleHeatTaked?.Invoke(hp);
    public static void RaiseBonusPicked() => BonusPicked?.Invoke();
    public static void RaiseObstacleDestroyed() => ObstacleDestroyed?.Invoke();
    public static void RaiseDeathPenaltyEntered() => DeathPenaltyEntered?.Invoke();
    public static void RaiseDeathPenaltyExited() => DeathPenaltyExited?.Invoke();
    public static void RaiseEnemyKilled(EnemyHandle e) => EnemyKilled?.Invoke(e);
}
