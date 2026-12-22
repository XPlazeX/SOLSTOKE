using UnityEngine;

public class PlayerHealthState : MonoBehaviour
{
    public event System.Action<int> HealthChanged;
    public event System.Action HealthEnded;
    public event System.Action HealthFullyRestored;

    private int _maxHp;
    private int _currentHp;
    private bool _restoringCycle;

    public int MaxHP => _maxHp;
    public int CurrentHP => _currentHp;
    public bool IsRestoringCycle => _restoringCycle;

    public void Setup(int maxHp, int currentHp)
    {
        _maxHp = Mathf.Max(1, maxHp);
        SetHP(currentHp);
    }

    private void SetHP(int hp)
    {
        if (hp == _currentHp) return;
        _currentHp = Mathf.Clamp(hp, 0, _maxHp);
        HealthChanged?.Invoke(_currentHp);

        if (_currentHp <= 0 && !_restoringCycle)
        {
            _restoringCycle = true;
            HealthEnded?.Invoke();
        }
        else if (_currentHp >= _maxHp && _restoringCycle)
        {
            _restoringCycle = false;
            HealthFullyRestored?.Invoke();
        }
    }

    public void AddMaxHP(int hp)
    {
        if (hp <= 0) return;
        _maxHp += hp;
        SetHP(CurrentHP + hp);
    }

    public void LoseMaxHP(int hp)
    {
        if (hp <= 0) return;
        _maxHp = Mathf.Max(_maxHp - hp, 1);
        SetHP(Mathf.Clamp(CurrentHP, 1, _maxHp));
    }

    public void AddMaxHP(float part) => AddMaxHP(Mathf.CeilToInt(part * _maxHp));
    public void LoseMaxHP(float part) => LoseMaxHP(Mathf.CeilToInt(part * _maxHp));

    public void LoseHP(int hp)
    {
        SetHP(_currentHp - hp);
    }

    public void RestoreHP(int hp)
    {
        SetHP(_currentHp + hp);
    }
}
