using UnityEngine;

public class Phantom : MonoBehaviour
{
    [SerializeField] private float _foresight = 0f;
    [SerializeField] private float _moveSpeed = 50f;

    private void Update()
    {
        Vector3 targetPosition = Player.GetPlayerPosition(_foresight);
        float blend = _moveSpeed > 0f ? 1f - Mathf.Exp(-_moveSpeed * Time.deltaTime) : 1f;
        transform.position = Vector3.Lerp(transform.position, targetPosition, blend);
    }
}
