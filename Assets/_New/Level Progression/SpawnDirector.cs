using UnityEngine;

public class SpawnDirector : MonoBehaviour
{
    public event System.Action EliteSpawned;

    [SerializeField] private float baseBudgetGrowthSpeed = 0.2f;
    [SerializeField] private float baseSpawnedWeightCap = 5f;
    [SerializeField] private float initialTime = 3f;
    [SerializeField] private float budgetCostRandomizing = 1.2f;
    [SerializeField] private bool debug = true;
    [SerializeField] private SpawnCardPool debugSpawnCardPool;
    [SerializeField] private SpawnCardPool debugEliteSpawnCardPool;
    
    private SpawnCardPool _spawnCardPool;
    private SpawnCardPool _eliteSpawnCardPool;
    private float _currentBudget;
    private float _budgetGrowthSpeed;
    private float _spawnedWeightBorder;

    private float _targetBudget;
    private SpawnCard _nextPlayingSpawnCard;
    private SpawnRequest _playingSpawnRequest;
    private float _spawnCooldown;
    private int _playingSpawnRequestCycle;
    private int _progressionStep;
    private bool _stopped;
    private bool _nextElite;
    private bool _isSelectedEliteCard;

    private int GetProgressionStep() => _progressionStep;

    void Start()
    {
        if (debug) Setup(debugSpawnCardPool, debugEliteSpawnCardPool);
    }

    void OnEnable()
    {
        Crucible.StarCompletedEvent += Stop;
    }

    void OnDisable()
    {
        Crucible.StarCompletedEvent -= Stop;
    }

    public void Setup(SpawnCardPool cardPool, SpawnCardPool eliteCardPool)
    {
        _spawnCardPool = debug ? debugSpawnCardPool : cardPool;
        _eliteSpawnCardPool = debug ? debugEliteSpawnCardPool : eliteCardPool;
        _currentBudget = 0;
        _spawnCooldown = initialTime;
        SelectNextSpawnCard();
        SetProgressionDifficulty(0, 1f, 1f, false);
    }

    public void Stop()
    {
        _stopped = true;
    }

    public void SetProgressionDifficulty(int progressionStep, float budgetGrowthSpeedMultiplier, float spawnedWeightCapMultiplier, bool pickElite)
    {
        _progressionStep = progressionStep;
        _budgetGrowthSpeed = baseBudgetGrowthSpeed * budgetGrowthSpeedMultiplier;
        _spawnedWeightBorder = baseSpawnedWeightCap * spawnedWeightCapMultiplier;
        if (pickElite) _nextElite = true;
    }

    void Update()
    {
        if (_stopped) return;
        Tick(Time.deltaTime);
    }

    private void Tick(float dt)
    {
        _spawnCooldown -= dt;
        _currentBudget = Mathf.Clamp(_currentBudget + _budgetGrowthSpeed * dt, 0, _targetBudget);

        if (_playingSpawnRequest != null)
        {
            TickSpawning(dt);
            return;
        }

        if (EnemySpawner.CurrentWeight >= _spawnedWeightBorder) return;

        if (_currentBudget >= _targetBudget)
        {
            _playingSpawnRequest = new SpawnRequest(_nextPlayingSpawnCard, _isSelectedEliteCard);
            if (_isSelectedEliteCard)
            {
                EliteSpawned?.Invoke();
                _isSelectedEliteCard = false;
            }
            SelectNextSpawnCard();
            _currentBudget = 0;
        }
    }

    private void TickSpawning(float dt)
    {
        if (_spawnCooldown > 0f || _playingSpawnRequest.enemySpawnFormation == null) return;

        bool jointSpawn = _playingSpawnRequest.cooldown <= 0f;
        int cycles = jointSpawn ? _playingSpawnRequest.cycles : 1;

        for (int i = 0; i < cycles; i++)
        {
            SpawnEnemyFormation(_playingSpawnRequest.enemySpawnFormation, _playingSpawnRequest.isElite);
        }

        _spawnCooldown = _playingSpawnRequest.cooldown;

        if (jointSpawn)
        {
            _playingSpawnRequest = null;
        } else
        {
            _playingSpawnRequestCycle ++;
            if (_playingSpawnRequestCycle == _playingSpawnRequest.cycles)
            {
                _playingSpawnRequest = null;
                _playingSpawnRequestCycle = 0;
            }
        }
    }

    private void SelectNextSpawnCard()
    {
        SpawnCard card = null;
        if (_nextElite)
        {
            card = _eliteSpawnCardPool.GetRandomSpawnCard(GetProgressionStep());
            _nextElite = false;
            _isSelectedEliteCard = true;
        } else
        {
            card = _spawnCardPool.GetRandomSpawnCard(GetProgressionStep());
        }
        
        _nextPlayingSpawnCard = card;
        _targetBudget = card.BudgetCost * Random.Range(1f / budgetCostRandomizing, 1f * budgetCostRandomizing);
    }

    private float SpawnEnemyFormation(EnemySpawnFormation enemySpawnFormation, bool isElite)
    {
        float totalWeight = 0f;

        EnemySpawnFormation formation = Instantiate(enemySpawnFormation, GetSpawnPosition(), Quaternion.identity);

        for (int i = 0; i < formation.Bodies.Length; i++)
        {
            totalWeight += EnemySpawner.ValidatePrespawnedDamageBody(formation.Bodies[i], isElite).weight;
        }

        return totalWeight;
    }

    private Vector3 GetSpawnPosition()
    {
        return Arena.GetRandomEnemySpawnPosition();
    }

    private class SpawnRequest
    {
        public EnemySpawnFormation enemySpawnFormation;
        public int cycles;
        public float cooldown;
        public bool isElite;

        public SpawnRequest(SpawnCard spawnCard, bool isElite)
        {
            enemySpawnFormation = spawnCard.EnemySpawnFormation;
            cycles = spawnCard.SpawnCycles;
            cooldown = spawnCard.CooldownAfterSpawn;
            this.isElite = isElite;
        }
    }
}
