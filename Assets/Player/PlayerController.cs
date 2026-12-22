using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    private const int EDITOR_BASE_Y_RESOLUTION = 2960;

    public delegate void dragEvent();
    public delegate void drag(Vector3 deltaPosition);
    public static event dragEvent BeginDrag;
    public static event dragEvent EndDrag;
    public static event drag Dragging;

    [SerializeField] private float _sensivity = 1f;
    [SerializeField] private float _sensivityYmultiplier = 1.3f;
    [SerializeField] private float _forceDecelerration = 1f;
    [SerializeField] private float _maxSpeed = 20f;
    [SerializeField, Min(0f), Tooltip("Maximum change of the inertia velocity per second when the player is not healthy.")]
    private float _acceleration = 20f;
    [SerializeField, Min(1f), Tooltip("Acceleration multiplier when braking or opposing the current inertia.")]
    private float _brakingMultiplier = 1.5f;
    [SerializeField] private TrailRenderer _trailForce;
    [SerializeField] private float _trailTimeMultiplier = 1f;

    private static PlayerController instance;
    private static Transform _player;
    private static Rigidbody2D _playerRb;
    private static Vector2 _previousFixedPosition;
    private static Vector3 _fixedDeltaPosition;
    private Vector2 _pendingDragDelta;
    private Vector2 _desiredVelocity;
    private Vector2 _inertiaVelocity;
    private static float _screenSensivityMultiplier;
    private static HashSet<LockCause> _lockCauses = new HashSet<LockCause>();

    public float MaxSpeed => _maxSpeed * RR.Get(RuntimeStat.PlayerMovementMaxSpeedMultiplier);

    public static bool CanControl => _lockCauses.Count == 0 && Player.Alive;
    public static Vector3 DefaultForce { get; set; } = Vector3.zero;
    public static Vector3 AdditiveForce { get; private set; } = Vector3.zero;
    public static bool IsControlling { get; private set; }
    public static Vector3 FixedDeltaPosition => _fixedDeltaPosition;

    public static void Initialize()
    {
        _lockCauses.Clear();
        BindTimeControls();
        ReplacePlayer(Player.PlayerTransform);
    }

    private void Awake()
    {
        // RequireComponent does not update components already saved in a scene.
        if (GetComponent<PlayerInput>() == null)
            gameObject.AddComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        instance = this;
        BindTimeControls();
        ChangeSensivity(1f);
    }

    private static void BindTimeControls()
    {
        BeginDrag -= TimeHandler.Recover;
        EndDrag -= TimeHandler.SlowDown;
        BeginDrag += TimeHandler.Recover;
        EndDrag += TimeHandler.SlowDown;
    }

    private void Update()
    {
        _desiredVelocity = Vector2.zero;
        if (Time.timeScale <= 0f || !CanControl || !Player.Alive)
        {
            _pendingDragDelta = Vector2.zero;
            EndControl();
            return;
        }

        if (!PlayerInput.MainDragging)
        {
            EndControl();
            return;
        }

        if (!IsControlling)
        {
            IsControlling = true;
            BeginDrag?.Invoke();
        }

        if (PlayerInput.MainDragDelta.sqrMagnitude > 0f)
            ApplyDrag(PlayerInput.MainPosition, PlayerInput.MainDragDelta);
    }

    private void FixedUpdate()
    {
        if (_player == null || _playerRb == null || !Player.Alive || Time.timeScale <= 0f)
        {
            ResetMovement();
            _fixedDeltaPosition = Vector3.zero;
            return;
        }

        Vector2 currentPosition = _playerRb.position;
        _fixedDeltaPosition = currentPosition - _previousFixedPosition;
        _previousFixedPosition = currentPosition;

        AdditiveForce = Vector3.Lerp(AdditiveForce, Vector3.zero, _forceDecelerration * Time.fixedDeltaTime);
        if (AdditiveForce.sqrMagnitude < 0.03f * 0.03f)
            AdditiveForce = Vector3.zero;

        float deltaTime = Time.fixedDeltaTime;
        float maxSpeed = Mathf.Max(0f, MaxSpeed);
        Vector2 controlMovement = GetControlMovement(Player.Healthy, deltaTime, maxSpeed);
        Vector2 movement = (Vector2)(DefaultForce + AdditiveForce) * deltaTime + controlMovement;
        movement = Vector2.ClampMagnitude(movement, maxSpeed * deltaTime);
        Vector2 nextPosition = currentPosition + movement;
        Vector2 clampedPosition = ClampPosition(nextPosition);

        if (clampedPosition.x != nextPosition.x)
            _inertiaVelocity.x = 0f;
        if (clampedPosition.y != nextPosition.y)
            _inertiaVelocity.y = 0f;

        _playerRb.MovePosition(clampedPosition);
    }

    private Vector2 GetControlMovement(bool healthy, float deltaTime, float maxSpeed)
    {
        Vector2 controlMovement = CanControl ? _pendingDragDelta : Vector2.zero;
        if (healthy)
        {
            // Keep direct drag movement and remember its velocity if health is lost.
            _inertiaVelocity = Vector2.ClampMagnitude(controlMovement / deltaTime, maxSpeed);
        }
        else
        {
            UpdateInertia(deltaTime, maxSpeed);
            controlMovement = _inertiaVelocity * deltaTime;
        }
        _pendingDragDelta = Vector2.zero;
        return controlMovement;
    }

    private void UpdateInertia(float deltaTime, float maxSpeed)
    {
        Vector2 desiredVelocity = CanControl && IsControlling
            ? Vector2.ClampMagnitude(_desiredVelocity, maxSpeed)
            : Vector2.zero;
        Vector2 velocityChange = desiredVelocity - _inertiaVelocity;
        bool isBraking = Vector2.Dot(_inertiaVelocity, velocityChange) < 0f;
        float acceleration = _acceleration * (isBraking ? _brakingMultiplier : 1f);
        _inertiaVelocity = Vector2.ClampMagnitude(
            Vector2.MoveTowards(_inertiaVelocity, desiredVelocity, acceleration * deltaTime), maxSpeed);
    }

    private void LateUpdate()
    {
        if (_player == null || _trailForce == null)
            return;
        Vector3 totalForce = DefaultForce + AdditiveForce;
        _trailForce.gameObject.SetActive(totalForce.sqrMagnitude > 0f && Player.Alive);
        _trailForce.time = _trailTimeMultiplier * totalForce.magnitude;
        _trailForce.transform.position = _player.position;
    }

    public static void AddImpulse(Vector2 direction, float forceScale)
    {
        AdditiveForce += new Vector3(direction.x, direction.y, 0f) * forceScale;
    }

    public void ChangeSensivity(float value)
    {
        // _screenSensivityMultiplier = (float)EDITOR_BASE_Y_RESOLUTION / Screen.height;
        _sensivity = value;
        
    }

    private void EndControl()
    {
        _desiredVelocity = Vector2.zero;
        if (!IsControlling)
            return;
        IsControlling = false;
        EndDrag?.Invoke();
    }

    private void ApplyDrag(Vector2 pointerPosition, Vector2 pointerDelta)
    {
        if (_playerRb == null)
            return;
        Camera camera = CameraController.instance != null
            ? CameraController.instance.ControllingCamera
            : Camera.main;
        if (camera == null)
            return;

        float depth = camera.WorldToScreenPoint(_playerRb.position).z;
        Vector2 previousPointerPosition = pointerPosition - pointerDelta;
        Vector3 currentPosition = camera.ScreenToWorldPoint(new Vector3(pointerPosition.x, pointerPosition.y, depth));
        Vector3 previousPosition = camera.ScreenToWorldPoint(new Vector3(previousPointerPosition.x, previousPointerPosition.y, depth));
        // Pointer delta is already a displacement. Accumulate it once, without a time multiplier.
        Vector2 dragDelta = (currentPosition - previousPosition) * _sensivity;
        dragDelta = new Vector2(dragDelta.x, dragDelta.y * _sensivityYmultiplier);
        Dragging?.Invoke(dragDelta);
        if (CanControl && Time.timeScale > 0f && _playerRb != null)
        {
            _pendingDragDelta += dragDelta;
            // Sample input velocity in Update; physics steps reuse it until the next frame.
            _desiredVelocity = Time.deltaTime > 0f ? dragDelta / Time.deltaTime : Vector2.zero;
        }
    }

    public static void ReplacePlayer(Transform newPlayer)
    {
        _player = newPlayer;
        _playerRb = newPlayer != null ? Rigidbody2DMotion.Configure(newPlayer) : null;
        if (_playerRb != null)
        {
            Rigidbody2DMotion.Synchronize(_playerRb);
            _previousFixedPosition = _playerRb.position;
        }
        _fixedDeltaPosition = Vector3.zero;
        if (instance != null)
            instance.ResetMovement();
    }

    private static Vector2 ClampPosition(Vector2 position)
    {
        return new Vector2(
            Mathf.Clamp(position.x, Arena.XBorders.x, Arena.XBorders.y),
            Mathf.Clamp(position.y, Arena.YBorders.x, Arena.YBorders.y));
    }

    public void ClampPosition()
    {
        if (_playerRb == null)
            return;
        _playerRb.position = ClampPosition(_playerRb.position);
        _previousFixedPosition = _playerRb.position;
        _fixedDeltaPosition = Vector3.zero;
        ResetMovement();
    }

    private void ResetMovement()
    {
        _pendingDragDelta = Vector2.zero;
        _desiredVelocity = Vector2.zero;
        _inertiaVelocity = Vector2.zero;
    }

    private void ResetInput()
    {
        ResetMovement();
        EndControl();
        if (_playerRb != null)
        {
            _playerRb.velocity = Vector2.zero;
            _playerRb.angularVelocity = 0f;
        }
        _fixedDeltaPosition = Vector3.zero;
    }

    public static void LockControl(LockCause cause)
    {
        _lockCauses.Add(cause);
    }

    public static void UnlockControl(LockCause cause)
    {
        _lockCauses.Remove(cause);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            ResetInput();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
            ResetInput();
    }

    private void OnDisable()
    {
        ResetInput();
        BeginDrag -= TimeHandler.Recover;
        EndDrag -= TimeHandler.SlowDown;
        if (instance == this)
            instance = null;
    }

    public enum LockCause
    {
        None,
        PauseMenu,
        Death,
        Catch

    }
}