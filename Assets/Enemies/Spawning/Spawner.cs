using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ElitizerManager))]
public class Spawner : MonoBehaviour
{
    public delegate void damageBodyOperationHandler(DamageBody db);
    public delegate void damageBodyEvent();
    public static event damageBodyOperationHandler DamageBodySpawned;
    public static event damageBodyEvent DamageBodyDeathed;

    [SerializeField] private EnemyHealthBar _enemyHealthBar;
    [SerializeField] private Text _waveIndexLabel;
    [SerializeField] private EnemyCountUI _enemyCountUI;

    private static ElitizerManager _elitizerManager;

    public static int EnemyCount => EnemySpawner.EnemyCount;

    static Spawner()
    {
        EnemySpawner.DamageBodySpawned += OnDamageBodySpawned;
        EnemySpawner.EnemyDied += OnEnemyDied;
    }

    public static void InitializeHPBars(EnemyHealthBar ehb)
    {
        EnemySpawner.Configure(ehb);
    }

    public void Initialize()
    {
        PrintCountUI(0);
        PrintBonusCountUI(0);
        _elitizerManager = GetComponent<ElitizerManager>();
        EnemySpawner.Configure(_enemyHealthBar, _elitizerManager);
    }

    public static DamageBody SpawnDamageBody(DamageBody dbSample, Vector3 spawnPosition = default(Vector3), bool eliteSpawn = false)
    {
        if (dbSample == null)
            return null;

        Vector3 spawningPosition = spawnPosition;
        if (spawnPosition == default(Vector3))
        {
            spawningPosition = Arena.GetRandomArenaPosition(1.15f, 1.15f, -2f);
        }

        bool elite = eliteSpawn || (_elitizerManager != null && _elitizerManager.WillElitize());
        return EnemySpawner.Spawn(dbSample, spawningPosition, elite).Body;
    }

    public static void InitializeHPBar(DamageBody targetBody, bool elite = false)
    {
        EnemySpawner.ValidatePrespawnedDamageBody(targetBody, elite);
    }

    private static void OnDamageBodySpawned(DamageBody body)
    {
        DamageBodySpawned?.Invoke(body);
    }

    private static void OnEnemyDied(EnemyHandle handle)
    {
        DamageBodyDeathed?.Invoke();
    }

    public void HideAll()
    {
        _waveIndexLabel.color = Color.clear;
        _enemyCountUI.Clear();
    }
    public void PrintProgressUI(string text) => _waveIndexLabel.text = text;
    public void PrintCountUI(int count) => _enemyCountUI.SetCount(count);
    public void PrintBonusCountUI(int count) => _enemyCountUI.SetBonusCount(count);
    public void HideLabel() => _enemyCountUI.HideHead();
    public void SetWaveHeadText(string text) => _enemyCountUI.SetHead(text);
    public void ShowReinforcementUI() => _enemyCountUI.ShowReinforcements();
    public void SetReinforcementDelay(int secs) => _enemyCountUI.SetReinforcementsDelay(secs);
}
