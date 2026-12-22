using UnityEngine;

public class Arena : MonoBehaviour
{
    public static event System.Action BordersChanged;

    [SerializeField] private Transform pivot;
    [SerializeField] private float startYSpawnArea = 3f;
    [SerializeField] private float endYSpawnArea = 6f;
    [SerializeField] private float offsetsXSpawnArea = -2.5f;
    [SerializeField] private float propsDeadZoneOffsets = 10f;
    [SerializeField] private bool debug;
    [SerializeField] private Vector2 debugXBorders;
    [SerializeField] private Vector2 debugYBorders;

    private bool _debugSetup;

    private static Vector2 _xBorders;
    private static Vector2 _yBorders;
    private static float _startYSpawnArea;
    private static float _endYSpawnArea;
    private static float _offsetsXSpawnArea;
    private static float _propsDeadZoneOffsets;

    public static Transform Pivot {get; private set;}
    public static Vector3 PivotPosition => Pivot == null ? Vector3.zero : Pivot.position;
    public static Vector2 XBorders => _xBorders;
    public static Vector2 YBorders => _yBorders;
    public static Vector3 XRealBorders => PivotPosition + (Vector3)_xBorders;
    public static Vector3 YRealBorders => PivotPosition + (Vector3)_yBorders;
    public static float Width => -XBorders.x + XBorders.y;
    public static float Height => -YBorders.x + YBorders.y;
    public static Vector3 Center => new Vector3(XBorders.x, YBorders.x, 0f) + new Vector3(Width / 2f, Height / 2f, 0f);
    public static float PropsDeadZoneOffsets => _propsDeadZoneOffsets;

    private void Awake() {
        if (debug)
        {
            SetupBorders(debugXBorders, debugYBorders);
        }

    }

    public void SetupBorders(Vector2 xBorders, Vector2 yBorders)
    {
        if (debug)
        {
            if (_debugSetup) return;
            _debugSetup = true;
        }

        Pivot = pivot;

        _xBorders = xBorders;
        _yBorders = yBorders;
        _startYSpawnArea = startYSpawnArea;
        _endYSpawnArea = endYSpawnArea;
        _offsetsXSpawnArea = offsetsXSpawnArea;
        _propsDeadZoneOffsets = propsDeadZoneOffsets;

        BordersChanged?.Invoke();
    }

    public static Vector3 GetRandomArenaPosition(float bottomNormalized, float topNormalized, float xOffsets)
    {
        if (xOffsets < -Width / 2f)
            xOffsets = -Width / 2f;

        return new Vector3(
            Random.Range(XBorders.x - xOffsets, XBorders.y + xOffsets), 
            Random.Range(YBorders.x + bottomNormalized * Height, YBorders.x + topNormalized * Height), 
            0f);
    }

    public static Vector3 GetRandomEnemySpawnPosition() => GetRandomArenaPosition(
        (Height + _startYSpawnArea) / Height,
        (Height + _endYSpawnArea) / Height,
        _offsetsXSpawnArea
    );


    public static Vector3 GetRandomArenaPosition() => GetRandomArenaPosition(0f, 1f, 0f);

    public static bool IsPropsInDeadZone(Vector3 propPosition)
    {
        if (propPosition.x < _xBorders.x - _propsDeadZoneOffsets
            || propPosition.x > _xBorders.y + _propsDeadZoneOffsets
            || propPosition.y < _yBorders.x - _propsDeadZoneOffsets
            || propPosition.y > _yBorders.y + _propsDeadZoneOffsets) return true;

        return false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(new Vector2 (XBorders.x, YBorders.y), new Vector2 (XBorders.y, YBorders.y));
        Gizmos.DrawLine(new Vector2 (XBorders.x, YBorders.x), new Vector2 (XBorders.y, YBorders.x));
        Gizmos.DrawLine(new Vector2 (XBorders.x, YBorders.y), new Vector2 (XBorders.x, YBorders.x));
        Gizmos.DrawLine(new Vector2 (XBorders.y, YBorders.y), new Vector2 (XBorders.y, YBorders.x));
        Gizmos.DrawWireSphere(PivotPosition, 1f);
    }
}
