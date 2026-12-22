using UnityEngine;

using System.Collections.Generic;

public class DepthmeterUI : MonoBehaviour
{
    [SerializeField] private RectTransform pivotTransform;
    [SerializeField] private RectTransform handTransform;
    [SerializeField] private float maxMoveRange = 5f;
    [SerializeField] private RectTransform enemyHandPrefab;
    [SerializeField, Range(3f, 5f)] private float enemyUpdatesPerSecond = 4f;

    private readonly Dictionary<EnemyHandle, RectTransform> _enemyHands = new Dictionary<EnemyHandle, RectTransform>();
    private readonly List<EnemyHandle> _removedEnemies = new List<EnemyHandle>();
    private float _nextEnemyUpdateTime;

    private void Awake()
    {
        // A scene object can also serve as the template without showing an extra hand.
        if (enemyHandPrefab != null && enemyHandPrefab.gameObject.scene.IsValid())
            enemyHandPrefab.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        _nextEnemyUpdateTime = 0f;
    }

    void LateUpdate()
    {
        if (pivotTransform == null || handTransform == null) return;

        if (Player.PlayerTransform != null)
            handTransform.anchoredPosition = GetHandPosition(Player.PlayerTransform.position);

        if (Time.unscaledTime < _nextEnemyUpdateTime) return;

        _nextEnemyUpdateTime = Time.unscaledTime + 1f / Mathf.Clamp(enemyUpdatesPerSecond, 3f, 5f);
        UpdateEnemyHands();
    }

    private Vector2 GetHandPosition(Vector3 worldPosition)
    {
        float relativeY = worldPosition.y - Arena.PivotPosition.y;
        float height = Arena.YBorders.y - Arena.YBorders.x;
        float depthNormalized = Mathf.Clamp01(Mathf.Approximately(height, 0f) ? 0f : (relativeY - Arena.YBorders.x) / height);

        return pivotTransform.anchoredPosition + new Vector2(0f, maxMoveRange * depthNormalized);
    }

    private void UpdateEnemyHands()
    {
        _removedEnemies.Clear();
        foreach (var pair in _enemyHands)
        {
            if (pair.Key == null || !pair.Key.isActiveAndEnabled || pair.Key.IsDead)
            {
                DestroyHand(pair.Value);
                _removedEnemies.Add(pair.Key);
            }
        }

        foreach (EnemyHandle enemy in _removedEnemies)
            _enemyHands.Remove(enemy);
        _removedEnemies.Clear();

        if (enemyHandPrefab == null) return;

        foreach (EnemyHandle enemy in FindObjectsOfType<EnemyHandle>())
        {
            if (!enemy.isActiveAndEnabled || enemy.IsDead) continue;

            RectTransform enemyHand;
            if (!_enemyHands.TryGetValue(enemy, out enemyHand) || enemyHand == null)
            {
                enemyHand = Instantiate(enemyHandPrefab, handTransform.parent, false);
                enemyHand.anchorMin = handTransform.anchorMin;
                enemyHand.anchorMax = handTransform.anchorMax;
                enemyHand.pivot = handTransform.pivot;
                _enemyHands[enemy] = enemyHand;
                enemyHand.gameObject.SetActive(true);
            }

            enemyHand.anchoredPosition = GetHandPosition(enemy.transform.position);
        }
    }

    private void OnDisable()
    {
        foreach (RectTransform enemyHand in _enemyHands.Values)
            DestroyHand(enemyHand);
        _enemyHands.Clear();
        _removedEnemies.Clear();
    }

    private void DestroyHand(RectTransform enemyHand)
    {
        if (enemyHand == null) return;

        enemyHand.gameObject.SetActive(false);
        Destroy(enemyHand.gameObject);
    }
}
