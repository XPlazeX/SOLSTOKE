using UnityEngine;
using UnityEngine.Serialization;

public class CrucibleCatcherVisual : MonoBehaviour
{
    [Header("Transforms")]
    [SerializeField] private Transform hookPivotTransform;
    [SerializeField] private Transform catchPivotTransform;
    [SerializeField] private Transform rangingTransform;
    [SerializeField] private Transform hookLeaderTransform;
    [SerializeField] private Transform hookFollowerTransform;
    [SerializeField] private Transform reelTransform;

    [Header("String")]
    [SerializeField] private LineRenderer stringLineRenderer;
    [SerializeField] private Gradient stringTensionGradient;
    [SerializeField] private float stringRangeToAngles = 360f;
    [SerializeField] private Vector3 reelLocalAxis = Vector3.forward;

    [Header("Range")]
    [SerializeField] private float range = 1f;
    [SerializeField, Min(0f)] private float rangeAnimationTime = 0.2f;

    [Header("Animation")]
    [SerializeField, Min(0f)] private float tensionRange = 0.2f;
    [SerializeField, Min(0f)] private float catchAnimationTime = 0.2f;
    [SerializeField, Min(0f)] private float tensionAnimationTime = 0.2f;
    [FormerlySerializedAs("releaseAniamtionTime")]
    [SerializeField, Min(0f)] private float releaseAnimationTime = 1f;
    // t squared: starts slowly and accelerates towards full tension.
    [SerializeField] private AnimationCurve tensionCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 1f, 2f, 2f));

    private enum AnimationState { Idle, Casting, Tensioning, Caught, Releasing }

    private AnimationState _state;
    private float _animationElapsed;
    private float _followerOffset;
    private Vector3 _releaseStartPosition;
    private float _releaseStartFollowerOffset;
    private float _rangeStart;
    private float _rangeElapsed;
    private bool _changingRange;
    private float _previousStringLength;
    private Gradient _stringGradient;
    private readonly GradientColorKey[] _stringColorKeys = new GradientColorKey[2];
    private readonly GradientAlphaKey[] _stringAlphaKeys = new GradientAlphaKey[2];

    public float Range => range;
    public bool IsIdle => _state == AnimationState.Idle;
    public bool IsCaught => _state == AnimationState.Caught;
    public float TensionProgress { get; private set; }

    private void Awake()
    {
        _stringGradient = new Gradient();
        stringLineRenderer.useWorldSpace = true;
        stringLineRenderer.loop = false;
        stringLineRenderer.positionCount = 2;
        ApplyRange(range);
        hookLeaderTransform.position = hookPivotTransform.position;
        SetFollowerOffset(0f);
        SetStringTension(0f);
        UpdateString();
    }

    private void LateUpdate()
    {
        UpdateRange(Time.deltaTime);
        UpdateAnimation(Time.deltaTime);
        UpdateString();
    }

    public void SetRange(float value)
    {
        range = value;
        _rangeStart = rangingTransform.localPosition.y;
        _rangeElapsed = 0f;
        _changingRange = rangeAnimationTime > 0f;
        if (!_changingRange) ApplyRange(range);
    }

    public void Catch()
    {
        if (_state != AnimationState.Idle) return;

        _state = AnimationState.Casting;
        _animationElapsed = 0f;
        TensionProgress = 0f;
        hookLeaderTransform.position = hookPivotTransform.position;
        SetFollowerOffset(0f);
        SetStringTension(0f);
    }

    public void Release()
    {
        if (_state == AnimationState.Idle || _state == AnimationState.Releasing) return;

        _releaseStartPosition = hookLeaderTransform.position;
        _releaseStartFollowerOffset = _followerOffset;
        _state = AnimationState.Releasing;
        _animationElapsed = 0f;
        TensionProgress = 0f;
        SetStringTension(0f);
    }

    private void UpdateRange(float deltaTime)
    {
        if (!_changingRange) return;

        _rangeElapsed += deltaTime;
        float progress = AnimationProgress(_rangeElapsed, rangeAnimationTime);
        ApplyRange(Mathf.Lerp(_rangeStart, range, progress));
        if (progress >= 1f) _changingRange = false;
    }

    private void ApplyRange(float value)
    {
        Vector3 position = rangingTransform.localPosition;
        position.y = value;
        rangingTransform.localPosition = position;
    }

    private void UpdateAnimation(float deltaTime)
    {
        _animationElapsed += deltaTime;

        if (_state == AnimationState.Casting)
        {
            float progress = AnimationProgress(_animationElapsed, catchAnimationTime);
            hookLeaderTransform.position = Vector3.Lerp(
                hookPivotTransform.position, catchPivotTransform.position, progress);
            SetFollowerOffset(0f);

            if (progress >= 1f)
            {
                _state = AnimationState.Tensioning;
                _animationElapsed = Mathf.Max(0f, _animationElapsed - Mathf.Max(0f, catchAnimationTime));
            }
        }

        if (_state == AnimationState.Tensioning)
        {
            float progress = AnimationProgress(_animationElapsed, tensionAnimationTime);
            float tension = progress >= 1f ? 1f : progress <= 0f ? 0f
                : Mathf.Clamp01(tensionCurve.Evaluate(progress));
            ApplyTension(tension);
            SetStringTension(tension);
            if (progress >= 1f) _state = AnimationState.Caught;
        }
        else if (_state == AnimationState.Caught)
        {
            // Keep the captured pose attached to the pivots if the crucible moves.
            ApplyTension(1f);
        }
        else if (_state == AnimationState.Releasing)
        {
            float hookProgress = AnimationProgress(_animationElapsed, releaseAnimationTime);
            float followerProgress = AnimationProgress(_animationElapsed, tensionAnimationTime);
            hookLeaderTransform.position = Vector3.Lerp(
                _releaseStartPosition, hookPivotTransform.position, hookProgress);
            SetFollowerOffset(Mathf.Lerp(_releaseStartFollowerOffset, 0f, followerProgress));

            // The follower may take longer to close than the leader takes to return.
            if (hookProgress >= 1f && followerProgress >= 1f) _state = AnimationState.Idle;
        }
        else if (_state == AnimationState.Idle)
        {
            hookLeaderTransform.position = hookPivotTransform.position;
            SetFollowerOffset(0f);
        }
    }

    private void ApplyTension(float tension)
    {
        TensionProgress = tension;
        Vector3 direction = (hookPivotTransform.position - catchPivotTransform.position).normalized;
        float offset = tensionRange * tension;
        hookLeaderTransform.position = catchPivotTransform.position + direction * offset;
        SetFollowerOffset(offset);
    }

    private void SetFollowerOffset(float offset)
    {
        _followerOffset = offset;
        // With the follower parented to the leader this is localPosition = (0, offset, 0).
        hookFollowerTransform.position = hookLeaderTransform.TransformPoint(Vector3.up * offset);
    }

    private void SetStringTension(float tension)
    {
        Color color = stringTensionGradient.Evaluate(tension);
        _stringColorKeys[0] = new GradientColorKey(color, 0f);
        _stringColorKeys[1] = new GradientColorKey(color, 1f);
        _stringAlphaKeys[0] = new GradientAlphaKey(color.a, 0f);
        _stringAlphaKeys[1] = new GradientAlphaKey(color.a, 1f);
        _stringGradient.SetKeys(_stringColorKeys, _stringAlphaKeys);
        stringLineRenderer.colorGradient = _stringGradient;
    }

    private void UpdateString()
    {
        Vector3 start = hookPivotTransform.position;
        Vector3 end = hookLeaderTransform.position;
        stringLineRenderer.SetPosition(0, start);
        stringLineRenderer.SetPosition(1, end);

        float length = Vector3.Distance(start, end);
        if (reelTransform != null)
            reelTransform.Rotate(reelLocalAxis, (length - _previousStringLength) * stringRangeToAngles, Space.Self);
        _previousStringLength = length;
    }

    private static float AnimationProgress(float elapsed, float duration)
    {
        return duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
    }
}
