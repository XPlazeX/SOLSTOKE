using UnityEngine;

public class CrucibleProgressObserverer : MonoBehaviour
{
    void OnEnable()
    {
       EnemySpawner.EnemyDied += OnEnemyDied; 
    }

    void OnDisable()
    {
        EnemySpawner.EnemyDied -= OnEnemyDied;
    }

    private void OnEnemyDied(EnemyHandle enemyHandle)
    {
        if (enemyHandle == null || enemyHandle.Body == null)
            return;

        // Debug.Log("CrucibleProgressObserverer: Enemy died: " + enemyHandle.Body.name + " with maxHP: " + enemyHandle.Body.MaxHP);

        // Crucible crucible = FindObjectOfType<Crucible>();
        // if (crucible == null)
        //     return;

        // DamageBundle damageBundle = new DamageBundle
        // {
        //     damageKey = DamageKey.Everything,
        //     damageValue = enemyHandle.Body.HitPoints,
        //     ignoreOneShotProtection = true
        // };

        // crucible.TakeDamage(damageBundle);
    }
}
