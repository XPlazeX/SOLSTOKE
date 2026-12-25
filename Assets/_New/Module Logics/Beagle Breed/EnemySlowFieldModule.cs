using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemySlowFieldModule : Module
{
    private const float AlphaTransitionTime = 0.1f;

    [SerializeField] private float slowingMultiplier;
    [SerializeField] private Transform scalingField;
    [SerializeField] private SpriteRenderer auraVisual;
    [SerializeField] private float baseAlpha = 0.2f;
    [SerializeField] private float activeAlpha = 0.3f;
    [SerializeField] private float blinkAlpha = 0.4f;
    [SerializeField] private float blinkTime = 0.25f;

    private readonly HashSet<Collider2D> _enemiesInField = new HashSet<Collider2D>();
    private float _activeBlend;
    private float _blinkStartedAt = float.NegativeInfinity;
    private float TargetActiveBlend => _enemiesInField.Count > 0 ? 1f : 0f;

    private void OnEnable()
    {
        _activeBlend = TargetActiveBlend;
        UpdateAuraAlpha();
    }

    private void OnDisable()
    {
        _blinkStartedAt = float.NegativeInfinity;
        if (!gameObject.activeInHierarchy)
            _enemiesInField.Clear();
        _activeBlend = TargetActiveBlend;
        UpdateAuraAlpha();
    }

    private void LateUpdate()
    {
        _enemiesInField.RemoveWhere(collider =>
            collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy);
        _activeBlend = Mathf.MoveTowards(_activeBlend, TargetActiveBlend, Time.deltaTime / AlphaTransitionTime);
        UpdateAuraAlpha();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy")) return;
        EnemyAIRoot enemyAI = collision.GetComponent<EnemyAIRoot>();
        if (enemyAI == null) return;

        _enemiesInField.Add(collision);
        enemyAI.LocalMultiplyMobility(slowingMultiplier);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        _enemiesInField.Remove(collision);
        if (!collision.CompareTag("Enemy")) return;
        EnemyAIRoot enemyAI = collision.GetComponent<EnemyAIRoot>();
        if (enemyAI == null) return;

        enemyAI.LocalMultiplyMobility(1f / slowingMultiplier);
    }

    public void MultiplySlowingMultiplier(float m)
    {
        slowingMultiplier *= m;
    }

    public void MultiplyScale(float m)
    {
        Vector3 fieldScale = scalingField.localScale;
        scalingField.localScale = fieldScale * m;
    }

    public void Blink()
    {
        if (!isActiveAndEnabled) return;

        _blinkStartedAt = Time.time;
        UpdateAuraAlpha();
    }

    private void UpdateAuraAlpha()
    {
        if (auraVisual == null) return;

        float normalAlpha = Mathf.Lerp(baseAlpha, activeAlpha, _activeBlend);
        float blinkElapsed = Time.time - _blinkStartedAt;
        Color color = auraVisual.color;
        color.a = blinkElapsed < blinkTime
            ? Mathf.Lerp(blinkAlpha, normalAlpha, blinkElapsed / blinkTime)
            : normalAlpha;
        auraVisual.color = color;
    }
}
