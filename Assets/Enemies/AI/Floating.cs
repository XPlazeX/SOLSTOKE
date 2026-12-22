using UnityEngine;

public class Floating : MonoBehaviour
{
    [Tooltip("Moving reference for the floating motion. If empty, uses the object's parent. Assign a separate transform, not this object.")]
    [SerializeField] private Transform _pivot;

    [Tooltip("Maximum position offset on each local axis, in Unity units.")]
    [SerializeField] private Vector3 _amplitude = new Vector3(0.1f, 0.15f, 0f);

    [Tooltip("Oscillations per second on each local axis. Set an axis to zero to disable it.")]
    [SerializeField] private Vector3 _frequency = new Vector3(0.35f, 0.5f, 0.25f);

    private Transform _referenceTransform;
    private Vector3 _initialPosition;
    private Vector3 _phase;

    private void OnEnable()
    {
        _referenceTransform = _pivot != null && _pivot != transform ? _pivot : transform.parent;
        _initialPosition = _referenceTransform != null
            ? _referenceTransform.InverseTransformPoint(transform.position)
            : transform.position;
        _phase = Vector3.zero + new Vector3(
            Random.Range(0f, Mathf.PI * 2f),
            Random.Range(0f, Mathf.PI * 2f),
            Random.Range(0f, Mathf.PI * 2f));
    }

    private void LateUpdate()
    {
        _phase += _frequency * (Time.deltaTime * Mathf.PI * 2f);

        Vector3 offset = new Vector3(
            _amplitude.x * Mathf.Sin(_phase.x),
            _amplitude.y * Mathf.Sin(_phase.y),
            _amplitude.z * Mathf.Sin(_phase.z));

        SetPosition(offset);
    }

    private void OnDisable()
    {
        SetPosition(Vector3.zero);
    }

    private void SetPosition(Vector3 offset)
    {
        Vector3 position = _initialPosition + offset;
        transform.position = _referenceTransform != null
            ? _referenceTransform.TransformPoint(position)
            : position;
    }
}
