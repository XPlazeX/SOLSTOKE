using UnityEngine;

public class PooledSpawnRepeater : MonoBehaviour
{
    [SerializeField] private PooledObject pooledObject;
    [SerializeField] private float repeatTime = 1f;

    private float _repeatTimer = 2f;

    private void Update()
    {
        _repeatTimer -= Time.deltaTime;

        if (_repeatTimer <= 0f)
        {
            Pool.Spawn(pooledObject, transform.position, transform.rotation, this);

            _repeatTimer = repeatTime;
        }
    }
}
