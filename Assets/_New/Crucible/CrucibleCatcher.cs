using UnityEngine;

[DefaultExecutionOrder(100)] // Read the visuals after their LateUpdate.
public class CrucibleCatcher : MonoBehaviour
{
    private const PlayerController.LockCause LOCK_CAUSE = PlayerController.LockCause.Catch;

    public event System.Action Catched;
    public event System.Action Released;
    private event System.Action CatchRequestCompleted;

    [SerializeField] private CrucibleCatchersVisualAdapter _visualAdapter;
    [SerializeField] private PlayerTargetCursor _cursor;
    [Header("Catch")]
    [SerializeField] private float _catchDistance;
    [SerializeField] private float _catchSpeed;
    [SerializeField, Min(0f)] private float _catchStopDistance = 0.1f;

    private enum CatchState { Idle, Awaiting, Catching, VisualCatching, Caught }

    private CatchState _catchState = CatchState.Idle;
    private Vector3 _tensionStartOffset;

    private void Start() {
        _cursor.SetVisible(_catchState == CatchState.Awaiting);
    }

    public bool TryRequestCatch(System.Action onCompleted)
    {
        if (_catchState != CatchState.Idle)
        {
            return false;
        }
        CatchRequestCompleted += onCompleted;
        _cursor.SetVisible(true);
        _catchState = CatchState.Awaiting;
        return true;
    }

    void Update()
    {
        #if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (_catchState == CatchState.Idle) TryRequestCatch(null);
            else if (_catchState == CatchState.Caught) TryReleaseCatch();
        }
        #endif

        if (_catchState == CatchState.Idle) return;

        if (_catchState == CatchState.Awaiting && Player.Healthy)
        {
            if ((Player.PlayerTransform.position - transform.position).sqrMagnitude < _catchDistance * _catchDistance)
            {
                StartCatching();
            }
        }
        else if (_catchState == CatchState.Catching)
        {
            Vector3 offset = Player.PlayerTransform.position - transform.position;
            Vector3 stopPosition = transform.position + Vector3.ClampMagnitude(offset, _catchStopDistance);
            Player.PlayerTransform.position = Vector3.MoveTowards(
                Player.PlayerTransform.position, stopPosition, _catchSpeed * Time.deltaTime);
            if (Player.PlayerTransform.position == stopPosition && _visualAdapter.IsIdle)
            {
                _tensionStartOffset = Player.PlayerTransform.position - transform.position;
                _catchState = CatchState.VisualCatching;
                _visualAdapter.Catch();
            }
        }
    }

    private void LateUpdate()
    {
        if (_catchState == CatchState.VisualCatching)
        {
            Player.PlayerTransform.position = transform.position
                + _tensionStartOffset * (1f - _visualAdapter.TensionProgress);
            if (_visualAdapter.IsCaught)
            {
                Player.PlayerTransform.position = transform.position;
                Catch();
            }
        }
        else if (_catchState == CatchState.Caught)
        {
            Player.PlayerTransform.position = transform.position;
        }
    }

    private void StartCatching()
    {
        _catchState = CatchState.Catching;
        _cursor.SetVisible(false);
        PlayerController.LockControl(LOCK_CAUSE);
    }

    private void Catch()
    {
        _catchState = CatchState.Caught;
        var onCompleted = CatchRequestCompleted;
        CatchRequestCompleted = null;
        onCompleted?.Invoke();
        Catched?.Invoke();
    }

    public bool TryReleaseCatch()
    {
        if (_catchState != CatchState.Caught) return false;
        _catchState = CatchState.Idle;
        _visualAdapter.Release();
        PlayerController.UnlockControl(LOCK_CAUSE);
        Released?.Invoke();
        return true;
    }

}
