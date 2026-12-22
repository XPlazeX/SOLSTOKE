using TMPro;
using UnityEngine;

public class HealthLabel : MonoBehaviour
{
    [SerializeField] private PlayerShipState _playerShipState;
    [SerializeField] private TMP_Text _healthLabel;

    private void OnEnable()
    {
        if (_healthLabel == null)
            _healthLabel = GetComponent<TMP_Text>();

        if (_playerShipState == null)
            _playerShipState = FindObjectOfType<PlayerShipState>();

        if (_playerShipState == null || _healthLabel == null)
            return;

        _playerShipState.HealthChanged += OnHealthChanged;
        OnHealthChanged(_playerShipState.CurrentHealthPoints);
    }

    private void OnDisable()
    {
        if (_playerShipState != null)
            _playerShipState.HealthChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(int health)
    {
        _healthLabel.text = $"{health}";
    }
}
