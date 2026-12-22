using System.Collections.Generic;
using UnityEngine;
using DamageSystem;

public class ReflectorHandler : MonoBehaviour
{
    public delegate void reflectHandler();
    public static event reflectHandler PlayerReflected;
    public static event reflectHandler EnemyReflected;

    [SerializeField] private AttackObject[] _reflectedProjectiles;

    private static readonly List<AttackObject> ReflectingSamples = new List<AttackObject>();

    public void Initialize()
    {
        ReflectingSamples.Clear();

        for (int i = 0; i < _reflectedProjectiles.Length; i++)
        {
            ReflectingSamples.Add(_reflectedProjectiles[i]);
        }
    }

    public static AttackObject GetReflectedProjectile(int id, DamageKey newDamageKey, bool isPlayerReflected = true, Component source = null)
    {
        if (isPlayerReflected)
        {
            PlayerReflected?.Invoke();
        } else
        {
            EnemyReflected?.Invoke();
        }

        AttackObject result = Pool.Spawn(ReflectingSamples[id], source);

        result.ChangeDamageKey(newDamageKey);

        return result;
    }
}
