using UnityEngine;

public class EnvironmentBelt : MonoBehaviour
{
    [SerializeField] private bool useDefaultDB = true;
    [SerializeField] private EnvironmentDB customDB;
    [SerializeField] private Vector2 minMaxRadius = new Vector2(10f, 13f);
    [SerializeField] private Vector2Int minMaxCount = new Vector2Int(10, 20);
    [SerializeField] private Vector2 minMaxParallax = new Vector2(0.3f, 0.5f);
    [SerializeField] private Vector2 minMaxRotationSpeed = new Vector2(0f, 10f);

    private bool _spawned;

    private void OnEnable() {
        EnvironmentSpawner.Initialized += OnEnvironmentSpawnerInitialized;

        if (EnvironmentSpawner.IsInitialized)
        {
            OnEnvironmentSpawnerInitialized();
        }
    }

    void OnDisable()
    {
        EnvironmentSpawner.Initialized -= OnEnvironmentSpawnerInitialized;
    }

    private void OnEnvironmentSpawnerInitialized()
    {
        BeltSpawn();
    }

    private void BeltSpawn()
    {
        if (_spawned) return;

        EnvironmentSpawner es = FindObjectOfType<EnvironmentSpawner>();
        if (es == null) return;

        EnvironmentDB database = useDefaultDB ? es.DefaultDB : customDB;
        if (database == null)
        {
            Debug.LogWarning("EnvironmentBelt: не назначена база окружения.", this);
            return;
        }

        int count = Random.Range(minMaxCount.x, minMaxCount.y);

        for (int i = 0; i < count; i++)
        {
            GameObject environmentObject = es.SpawnRandom(database,
                CrucibleBelt.GetBeltPosition(minMaxRadius.x, minMaxRadius.y),
                new Vector3(0f, 0f, Random.Range(0f, 360f)), 0f);
            if (environmentObject == null) break;

            CameraObjects co = environmentObject.AddComponent<CameraObjects>();

            co.SetupParallax(Random.Range(minMaxParallax.x, minMaxParallax.y));

            ParticleShleif ps = co.GetComponent<ParticleShleif>();
            if (ps != null)
            {
                ps.Toggle(false);
            }

            Rotation r = co.gameObject.AddComponent<Rotation>();
            r.Setup(Random.Range(minMaxRotationSpeed.x, minMaxRotationSpeed.y));
        }

        _spawned = true;
    }
}
