using UnityEngine;

[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public class PlayerInput : MonoBehaviour
{
    public static bool MainDown {get; private set;}
    public static bool MainPressed {get; private set;}
    public static bool MainUp {get; private set;}
    public static bool MainDragging {get; private set;}
    public static Vector2 MainDragDelta {get; private set;}
    public static Vector2 MainPosition {get; private set;}
    public static bool SecondaryDown {get; private set;}
    public static bool SecondaryPressed {get; private set;}
    public static bool SecondaryUp {get; private set;}

    private static PlayerInput _instance;
    private int _mainFingerId = -1;
    private Vector2 _previousPosition;
    private bool _usingTouch;
    private bool _hasFocus = true;
    private bool _paused;

    private void Update()
    {
        if (_instance != this || !_hasFocus || _paused)
            return;

        bool mainPressed = false;
        bool secondaryPressed = false;
        bool pointerChanged = false;
        Vector2 position = MainPosition;

        // Include the last touch frame so an emulated mouse cannot take over on release.
        if (Input.touchCount > 0 || _usingTouch)
        {
            int activeTouches = 0;
            bool foundMain = false;
            Touch firstTouch = default(Touch);
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    continue;

                if (activeTouches == 0)
                    firstTouch = touch;
                activeTouches++;
                if (_usingTouch && touch.fingerId == _mainFingerId)
                {
                    position = touch.position;
                    foundMain = true;
                }
            }

            mainPressed = activeTouches > 0;
            secondaryPressed = activeTouches > 1;
            if (mainPressed && !foundMain)
            {
                _mainFingerId = firstTouch.fingerId;
                position = firstTouch.position;
                pointerChanged = true;
            }

            _usingTouch = mainPressed;
            if (!mainPressed)
                _mainFingerId = -1;
        }
        else
        {
            mainPressed = Input.GetMouseButton(0);
            secondaryPressed = Input.GetMouseButton(1);
            position = Input.mousePosition;
        }

        MainDown = mainPressed && !MainPressed;
        MainUp = !mainPressed && MainPressed;
        SecondaryDown = secondaryPressed && !SecondaryPressed;
        SecondaryUp = !secondaryPressed && SecondaryPressed;
        MainPressed = mainPressed;
        SecondaryPressed = secondaryPressed;
        MainPosition = position;

        // Screen-space displacement, consumed once by PlayerController (no deltaTime).
        MainDragDelta = mainPressed && !MainDown && !pointerChanged
            ? position - _previousPosition
            : Vector2.zero;
        MainDragging = mainPressed && (MainDragging || MainDragDelta.sqrMagnitude > 0f);
        _previousPosition = position;
    }

    private void ResetInput()
    {
        MainDown = MainPressed = MainUp = MainDragging = false;
        SecondaryDown = SecondaryPressed = SecondaryUp = false;
        MainDragDelta = Vector2.zero;
        MainPosition = _previousPosition = Vector2.zero;
        _mainFingerId = -1;
        _usingTouch = false;
    }

    private void OnEnable()
    {
        // These flags are shared: a second poll would erase Down/Up in the same frame.
        if (_instance != null && _instance != this)
        {
            enabled = false;
            return;
        }

        _instance = this;
        ResetInput();
    }

    private void OnDisable()
    {
        if (_instance != this)
            return;

        ResetInput();
        _instance = null;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (_instance != this)
            return;

        _hasFocus = hasFocus;
        if (!hasFocus)
            ResetInput();
    }

    private void OnApplicationPause(bool paused)
    {
        if (_instance != this)
            return;

        _paused = paused;
        if (paused)
            ResetInput();
    }
}
