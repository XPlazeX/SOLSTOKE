using UnityEngine;

[CreateAssetMenu(fileName = "SpawnCard", menuName = "SpawnCard", order = 0)]
public class SpawnCard : ScriptableObject 
{
    [Tooltip("Стоимость для бюджета Директора")]
    [SerializeField] private float budgetCost = 1f;
    [Tooltip("Минимальный этап Прогрессии уровня, чтобы эта карта попала в пул выбора")]
    [SerializeField][Range(0, 5)] private int minProgressionStep = 0;
    [Tooltip("Вес выбора этой карты")]
    [SerializeField] private float selectionWeight = 1f;
    [Tooltip("Время ожидания перед разыгрыванием карты")]
    [SerializeField] private float waitTime = 0f;
    [Tooltip("Формация врагов, которая будет создаваться")]
    [SerializeField] private EnemySpawnFormation enemySpawnFormationPrefab;
    [Tooltip("Сколько раз формация врагов будет создаваться за разыгрывание")]
    [SerializeField] private int spawnCycles = 1;
    [Tooltip("Время между спаунами формаций, а также время ожидания после спауна последней формации")]
    [SerializeField] private float cooldownAfterSpawn = 1f;

    public float BudgetCost { get => budgetCost;}
    public int MinProgressionStep { get => minProgressionStep;}
    public float WaitTime { get => waitTime;}
    public EnemySpawnFormation EnemySpawnFormation { get => enemySpawnFormationPrefab;}
    public int SpawnCycles { get => spawnCycles;}
    public float CooldownAfterSpawn { get => cooldownAfterSpawn;}
    public float SelectionWeight { get => selectionWeight;}
}