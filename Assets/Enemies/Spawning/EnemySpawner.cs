using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemySpawner : MonoBehaviour
{
    public static event Action<DamageBody> DamageBodySpawned;
    public static event Action<EnemyHandle> EnemyInitialized;
    public static event Action<EnemyHandle> EnemyDied;

    [SerializeField] private EnemyHealthBar enemyHealthBar;
    [SerializeField] private ElitizerManager elitizerManager;

    private static EnemySpawner instance;
    private readonly HashSet<EnemyHandle> _enemies = new HashSet<EnemyHandle>();
    private static float _currentWeight;

    public static int EnemyCount => instance != null ? instance._enemies.Count : 0;
    public static float CurrentWeight => _currentWeight;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }
        instance = this;
    }

    public static void Configure(EnemyHealthBar healthBarPrefab, ElitizerManager eliteManager = null)
    {
        EnemySpawner spawner = GetInstance();
        if (healthBarPrefab != null)
            spawner.enemyHealthBar = healthBarPrefab;
        if (eliteManager != null)
            spawner.elitizerManager = eliteManager;

        foreach (EnemyHandle handle in spawner._enemies)
        {
            if (handle != null)
                spawner.InitializeHPBar(handle.Body, handle.isElite);
        }
    }

    public EnemyHandle SpawnDamageBody(DamageBody dbSample, Vector3 spawnPosition, bool eliteSpawn = false, float weight = 0f, bool isBoss = false)
    {
        if (dbSample == null)
            return null;

        DamageBody body = Instantiate(dbSample, spawnPosition, Quaternion.Euler(0f, 0f, 180f));
        // Inactive prefab assets must finish Awake before health is read.
        body.gameObject.SetActive(true);
        // if (eliteSpawn && elitizerManager != null)
        //     elitizerManager.Elitize(body);

        return InitializeEnemy(body, eliteSpawn, weight, isBoss);
    }

    public static EnemyHandle Spawn(DamageBody dbSample, Vector3 spawnPosition, bool eliteSpawn = false, float weight = 0f, bool isBoss = false)
    {
        if (dbSample == null)
            return null;
        return GetInstance().SpawnDamageBody(dbSample, spawnPosition, eliteSpawn, weight, isBoss);
    }

    public EnemyHandle InitializeEnemy(DamageBody body, bool elite = false, float weight = 0f, bool isBoss = false)
    {
        if (body == null)
            return null;

        EnemyHandle handle = GetHandle(body);
        handle.weight = weight;
        handle.isBoss = isBoss || body.GetComponent<Boss>() != null;
        handle.isElite = elite;
        InitializeHPBar(body, elite);

        if (body.gameObject.activeInHierarchy && !handle.IsDead && _enemies.Add(handle))
        {
            _currentWeight += handle.weight;
            handle.DiedCallback += OnEnemyDied;
            handle.RemovedCallback += OnEnemyRemoved;
            DamageBodySpawned?.Invoke(body);
            EnemyInitialized?.Invoke(handle);
        }
        return handle;
    }

    public void InitializeHPBar(DamageBody targetBody, bool elite = false)
    {
        if (targetBody == null || targetBody.GetComponent<Boss>() != null || targetBody.GetComponent<_Invisible>() != null)
            return;

        EnemyHandle handle = GetHandle(targetBody);
        handle.isElite |= elite;
        if (handle.HealthBar != null)
            return;

        if (enemyHealthBar == null)
        {
            Debug.LogWarning("Assign the enemy health bar prefab on EnemySpawner.", this);
            return;
        }

        EnemyHealthBar healthBar = Pool.Spawn(enemyHealthBar, targetBody.transform.position, Quaternion.identity);
        healthBar.Initialize(targetBody, handle.isElite);
    }

    public static EnemyHandle ValidatePrespawnedDamageBody(DamageBody body, bool elite = false)
    {
        if (body == null)
            return null;
        EnemyHandle handle = body.GetComponent<EnemyHandle>();
        return GetInstance().InitializeEnemy(
            body,
            elite || (handle != null && handle.isElite),
            handle != null ? handle.weight : 0f,
            handle != null && handle.isBoss);
    }

    private static EnemyHandle GetHandle(DamageBody body)
    {
        EnemyHandle handle = body.GetComponent<EnemyHandle>();
        if (handle == null)
            handle = body.gameObject.AddComponent<EnemyHandle>();
        handle.Bind(body);
        return handle;
    }

    private static EnemySpawner GetInstance()
    {
        if (instance == null)
            new GameObject("Enemy Spawner").AddComponent<EnemySpawner>();
        return instance;
    }

    private void OnEnemyDied(EnemyHandle handle)
    {
        OnEnemyRemoved(handle);
        EnemyDied?.Invoke(handle);
        ModuleEventBus.RaiseEnemyKilled(handle);
    }

    private void OnEnemyRemoved(EnemyHandle handle)
    {
        if (!_enemies.Remove(handle))
            return;
        _currentWeight -= handle.weight;
        handle.DiedCallback -= OnEnemyDied;
        handle.RemovedCallback -= OnEnemyRemoved;
    }

    private void OnDestroy()
    {
        foreach (EnemyHandle handle in _enemies)
        {
            if (handle == null)
                continue;
            handle.DiedCallback -= OnEnemyDied;
            handle.RemovedCallback -= OnEnemyRemoved;
        }
        _enemies.Clear();
        if (instance == this)
            instance = null;
    }
}
