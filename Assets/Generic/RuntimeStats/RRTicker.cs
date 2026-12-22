using UnityEngine;

[DefaultExecutionOrder(-9000)]
public class RRTicker : MonoBehaviour
{
    [SerializeField] private bool useUnscaledTime;
    private static RRTicker _instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void DomainReset() => _instance = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void EnsureExists()
    {
        if (_instance == null)
            new GameObject("RR Runtime Stats").AddComponent<RRTicker>();
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            enabled = false;
            Destroy(this);
            return;
        }
        _instance = this;
        if (transform.parent == null)
            DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (_instance == this)
            RR.Tick(useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
    }

    private void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
    }
}
