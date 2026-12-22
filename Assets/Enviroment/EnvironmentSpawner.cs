using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvironmentSpawner : MonoBehaviour
{
    public static event System.Action Initialized;

    [SerializeField] private float _averageReload;
    [SerializeField] private float _minSpawnAngle = 150f;
    [SerializeField] private float _maxSpawnAngle = 210f;
    [SerializeField] private float _waitTime = 3f;
    [SerializeField] private float defaultSpeed = 2f;
    [SerializeField] private EnvironmentDB _defaultDB;
    [SerializeField] private bool _autoStart = false;

    private Dictionary<PullableObject, PullForObjects> EnvironmentsPools = new Dictionary<PullableObject, PullForObjects>();
    private bool _stopped = false;

    public float AverageReload {get; private set;}
    public float WindAngle {get; set;} = 0f;
    public float ReloadMultiplier {get; set;} = 1f;
    public EnvironmentDB DefaultDB => _defaultDB;

    public static bool IsInitialized {get; private set;}

    private void Start() {
        if (_autoStart)
            Initialize();
    }

    public void Initialize() 
    {
        AverageReload = _averageReload;

        StartCoroutine(Spawning());

        // VictoryHandler.LevelVictored += OnLevelVictory;
        Crucible.StarCompletedEvent += OnLevelVictory;
        IsInitialized = true;
        Initialized?.Invoke();
    }

    private void OnDisable() {
        if (!IsInitialized) return;
        Crucible.StarCompletedEvent -= OnLevelVictory;
        IsInitialized = false;
    }

    public void Stop()
    {
        _stopped = true;
    }

    private IEnumerator Spawning()
    {
        yield return new WaitForSeconds(_waitTime);
        while (!_stopped)
        {
            SpawnRandom();
            yield return new WaitForSeconds(SceneStatics.MultiplyByChaos(AverageReload * ReloadMultiplier));
        }
    }

    public GameObject SpawnRandom()
    {
        return SpawnRandom(
            Quaternion.Euler(0, 0, WindAngle) * Arena.GetRandomArenaPosition(1.25f, 1.25f, 2f),
            new Vector3(0, 0, Random.Range(_minSpawnAngle, _maxSpawnAngle) + WindAngle),
            defaultSpeed);
    }

    public GameObject SpawnRandom(Vector3 position, Vector3 eulerAngles, float speed)
    {
        return SpawnRandom(_defaultDB, position, eulerAngles, speed);
    }

    public GameObject SpawnRandom(EnvironmentDB database, Vector3 position, Vector3 eulerAngles, float speed)
    {
        if (database == null) return null;

        return SpawnObject(database.PickRandom(), position, eulerAngles, speed);
    }

    private GameObject SpawnObject(PullableObject sample, Vector3 position, Vector3 eulerAngles, float speed)
    {
        if (sample == null) return null;

        var environmentObject = GetEnvironmentObject(sample);

        environmentObject.transform.position = position;

        environmentObject.transform.eulerAngles = eulerAngles;
        AsteroidBody asteroidBody = environmentObject.GetComponent<AsteroidBody>();
        if (asteroidBody != null)
        {
            asteroidBody.SetMotion(asteroidBody.transform.up, speed);
        }

        environmentObject.SetActive(true);
        return environmentObject.gameObject;
    }

    private void OnLevelVictory()
    {
        StopAllCoroutines();
    }

    private GameObject GetEnvironmentObject(PullableObject sample)
    {
        if (!EnvironmentsPools.TryGetValue(sample, out PullForObjects pool))
        {
            pool = new PullForObjects(sample);
            EnvironmentsPools.Add(sample, pool);
        }

        return pool.GetGameObject(false);
    }
}
