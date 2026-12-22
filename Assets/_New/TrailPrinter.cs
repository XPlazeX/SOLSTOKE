using UnityEngine;

public class TrailPrinter : MonoBehaviour
{
    private GameObject _trailObject;
    private float _trailTime;
    private GameObject _copy;
    private TrailRenderer _trailRenderer;
    private TrailRenderer _copyRenderer;

    private void OnEnable() {
        InitializeTrail();
    }

    private void InitializeTrail()
    {
        if (_trailRenderer == null)
        {
            TrailRenderer tr = GetComponentInChildren<TrailRenderer>(true);

            if (tr != null)
            {
                _trailRenderer = tr;
                _trailTime = tr.time;
                _trailObject = tr.gameObject;
                _trailObject.SetActive(false);
            }
        }
    }

    public void SetTrailColor(Gradient gradient)
    {
        InitializeTrail();
        if (_trailRenderer == null) return;

        _trailRenderer.colorGradient = gradient;
        if (_copyRenderer != null)
            _copyRenderer.colorGradient = gradient;
    }

    public void SetTrailLifetime(float lifetime)
    {
        InitializeTrail();
        if (_trailRenderer == null) return;

        _trailTime = lifetime;
        _trailRenderer.time = lifetime;
        if (_copyRenderer != null)
            _copyRenderer.time = lifetime;
    }

    private void LateUpdate() {
        if (_trailObject == null)
            return;

        // Pool objects can be briefly enabled before their final spawn position is set.
        // Creating the trail here prevents it from recording that temporary position.
        if (_copy == null)
            Print();
        else
            _copy.transform.position = transform.position;
    }

    void OnDisable()
    {
        if (_copy != null)
        {
            SelfDestruct selfDestruct = _copy.AddComponent<SelfDestruct>();
            selfDestruct.SetTimer(_trailTime);
            _copy = null;
            _copyRenderer = null;
        }
    }

    private void Print()
    {
        _copy = Instantiate(_trailObject, transform.position, Quaternion.identity);
        _copyRenderer = _copy.GetComponent<TrailRenderer>();
        _copy.SetActive(true);
    }
}
