using System;
using DamageSystem;
using UnityEngine;

/// <summary>
/// Создаёт пресет смерти (эффекта смерти) по DeathContext.
/// </summary>
public class DeathCaller : MonoBehaviour
{
    [SerializeField] private int _deathExplosionType;
    [SerializeField] private bool hasWreck = true;
    [SerializeField] private Wreck wreck;
    [SerializeField] private float wreckVelocityMultiplier = 0.66f;
    [SerializeField] private float wreckRandomImpulse = 0f;
    // [SerializeField] private bool ramToPlayerHeat;
    [SerializeField] private CrucibleHeatHandler crucibleHeatHandler;
    [Space()]
    [SerializeField] private bool hasExplosion;
    [SerializeField] private ExplosionObject explosionObject;
    [SerializeField] private float scale = 1f;
    [SerializeField] private bool overrideColor = false;
    [SerializeField] private Color color = new Color(0.9608f, 0.8706f, 0.7020f, 1f);
    [Space()]
    [SerializeField] private bool hasShuttles = false;
    [SerializeField] private ShuttleMine[] shuttleMines;

    public void Call(DeathContext ctx)
    {
        if (crucibleHeatHandler != null && ctx.damageTag != DamageTag.Crucible)
        {
            bool isRam = ctx.damageTag == DamageTag.Ram;
            if (!isRam)
            {
                crucibleHeatHandler.ReleaseHeat();
            } else if (isRam)
            {
                crucibleHeatHandler.RamReleaseCores();
            }
        }

        if (hasWreck && wreck != null)
        {
            
            Wreck w = Instantiate(wreck, transform.position, transform.rotation);

            w.SetFixedStepDelta(ctx.velocity * wreckVelocityMultiplier 
            + Quaternion.Euler(0,0, UnityEngine.Random.Range(0, 360f)) * Vector3.one * UnityEngine.Random.Range(0, wreckRandomImpulse * Time.fixedDeltaTime));
            w.Detonate();

            if (ctx.damageTag == DamageTag.Charged)
            {
                w.TryCharge();
            }   
        }

        if (hasExplosion && explosionObject != null)
        {
            Explode(transform.position);
        }
        else if (!hasExplosion)
        {
            SpawnLegacyExplosion();
        }

        if (hasShuttles && shuttleMines != null && shuttleMines.Length > 0)
        {
            DeployShuttles();
        }
    }

    private void Explode(Vector3 position)
    {
        ExplosionObject explosion = Pool.Spawn(explosionObject, position, transform.rotation, this);
        explosion.SetScale(scale);
        if (overrideColor)
            explosion.SetColor(color);
    }

    private void DeployShuttles()
    {
        for (int i = 0; i < shuttleMines.Length; i++)
        {
            if (shuttleMines[i].shuttle == null || shuttleMines[i].pivot == null)
                continue;
            DamageBody shuttle = EnemySpawner.Spawn(shuttleMines[i].shuttle, shuttleMines[i].pivot.position).Body;
            if (shuttle == null)
                continue;
            shuttle.transform.up = shuttleMines[i].pivot.up;
        }
    }

    public void DeathExplosion() => Call(new DeathContext());

    private void Start()
    {
        if (!hasExplosion && SceneStatics.SceneCore != null)
            SceneStatics.SceneCore.GetComponent<ExplosionHandler>()?.PreloadExplosion(_deathExplosionType);
    }

    private void SpawnLegacyExplosion()
    {
        if (SceneStatics.SceneCore != null)
            SceneStatics.SceneCore.GetComponent<ExplosionHandler>()?.SpawnExplosion(transform.position, _deathExplosionType);
    }

    [System.Serializable]
    private struct ShuttleMine
    {
        public DamageBody shuttle;
        public Transform pivot;
    }
}

public struct DeathContext
{
    public Vector3 velocity;
    public DamageTag damageTag;
    public int overdamage;
    public bool wasStunned;
}
