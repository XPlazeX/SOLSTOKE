using UnityEngine;

[RequireComponent(typeof(DamageBody))]
public class EnemyHPBarInitializer : MonoBehaviour
{
    private bool _started;

    private void Start()
    {
        _started = true;
        EnemySpawner.ValidatePrespawnedDamageBody(GetComponent<DamageBody>());
    }

    private void OnEnable()
    {
        if (_started)
            EnemySpawner.ValidatePrespawnedDamageBody(GetComponent<DamageBody>());
    }
}
