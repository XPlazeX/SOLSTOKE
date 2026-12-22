using UnityEngine;
using System.Collections;

public class Chaotix : MonoBehaviour
{
    [SerializeField] private float _chaosPower;
    [SerializeField] private float _reloadRetargeting;
    [SerializeField] private float _rotationSpeed;
    private Rigidbody2D _rb;

    private Vector3 CurrentUp => _rb != null ? Rigidbody2DMotion.UpOf(_rb) : transform.up;

    private void Awake() => _rb = GetComponent<Rigidbody2D>();

    private void OnEnable() {
        StartCoroutine(ChaosDirection());
    }

    private IEnumerator ChaosDirection()
    {
        float timer;
        while (true)
        {
            timer = _reloadRetargeting;

            yield return StartCoroutine(RotatingToRandomDirerction());

            yield return new WaitForSeconds(SceneStatics.MultiplyByChaos(_reloadRetargeting));
        }
    }

    private IEnumerator RotatingToRandomDirerction()
    {
        yield return new WaitForSeconds(SceneStatics.MultiplyByChaos(_reloadRetargeting));

        float selectedAngle = SceneStatics.MultiplyByChaos(Random.Range(-_chaosPower, _chaosPower));
        Vector3 selectedDirection = Quaternion.Euler(0, 0, selectedAngle) * CurrentUp;

        while (Vector3.Angle(CurrentUp, selectedDirection) > 1f)
        {
            Vector3 nextUp = Vector3.RotateTowards(CurrentUp, selectedDirection, _rotationSpeed * Time.fixedDeltaTime, 0f);
            if (_rb != null)
                Rigidbody2DMotion.MoveUp(_rb, nextUp);
            else
                transform.up = nextUp;
            yield return new WaitForFixedUpdate();
        }
    }
}
