using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(DamageBody))]
public class EnemyHandle : MonoBehaviour
{
    public event Action<EnemyHandle> DiedCallback;
    public event Action<EnemyHandle> RemovedCallback;

    public float weight;
    [NonSerialized] public bool isBoss;
    [NonSerialized] public bool isElite;

    public DamageBody Body { get; private set; }
    public EnemyHealthBar HealthBar { get; internal set; }
    public bool IsDead { get; private set; }

    public void Bind(DamageBody damageBody)
    {
        if (Body == damageBody)
            return;

        if (Body != null)
            Body.Deathed -= OnDeathed;

        Body = damageBody;
        IsDead = false;
        if (Body != null)
            Body.Deathed += OnDeathed;
    }

    public void OnDeathed()
    {
        if (IsDead)
            return;

        IsDead = true;
        DiedCallback?.Invoke(this);
    }

    private void OnEnable()
    {
        IsDead = false;
    }

    private void OnDisable()
    {
        RemovedCallback?.Invoke(this);
    }

    private void OnDestroy()
    {
        if (Body != null)
            Body.Deathed -= OnDeathed;
    }
}
