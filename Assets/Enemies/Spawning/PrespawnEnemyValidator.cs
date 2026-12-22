using UnityEngine;

public class PrespawnEnemyValidator : MonoBehaviour
{
    public static event System.Action PrespawnedValidated;

    private void Start() {
        ValidatePrespawnedEnemies();
    }

    public void ValidatePrespawnedEnemies()
    {
        DamageBody[] dbs = FindObjectsOfType<DamageBody>();

        for (int i = 0; i < dbs.Length; i++)
        {
            if (dbs[i] is PlayerDamageBody || dbs[i] is AsteroidBody || dbs[i].KeyDamage != DamageSystem.DamageKey.Enemy)
                continue;

            EnemySpawner.ValidatePrespawnedDamageBody(dbs[i]);
        }

        PrespawnedValidated?.Invoke();
    }
}
