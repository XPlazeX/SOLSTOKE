using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TimeHandler : MonoBehaviour
{
    private static float normalFixedDeltaTime = 0.015f;

    public delegate void timeControl();
    public static event timeControl TimeSlow;
    public static event timeControl TimeResume;
    public static event timeControl TimePaused;
    public static event timeControl TimeNormalized;

    private static float _defaultTimeSlowing = 0.15f;
    private static float _criticalTimeSlowing = 0.05f;
    // private static float _timeScaleBeforePause = 1f;

    public static float DefaultTimeSlowing 
    {
        get { return _defaultTimeSlowing; }
        set 
        {
            _defaultTimeSlowing = Mathf.Clamp01(value);
        }
    }
    public static bool CriticalState {get; set;} = false;
    public static bool Workable {get; set;} = true;
    public static bool AffectCriticalState {get; private set;} = false;
    public static float LevelTime {get; private set;} = 0f;
    private static HashSet<string> _pauseRequests = new HashSet<string>();
    private static TimeHandler instance;

    private void Awake() {
        //_normalFixedDeltaTime = Time.fixedDeltaTime;
        instance = this;
        Workable = false;
        normalFixedDeltaTime = PlayerPrefs.GetFloat("FixedUpdateStep", 1f / 60f);
        _pauseRequests.Clear();
    }

    private void Update() 
    {
        if (Time.timeScale > 0)
            LevelTime += Time.unscaledDeltaTime;
    }

    public static void Initialize() 
    {
        ShipStats.StatChanged += ObserveStat;
        _defaultTimeSlowing = ShipStats.GetValue("TimeSlowValue");
        LevelTime = 0f;

        _criticalTimeSlowing = _defaultTimeSlowing * ShipStats.GetValue("CriticalTimeSlowMultiplier");
        print($"TimeHandler started, time slowing : {_defaultTimeSlowing}, criticalTImeSlowing : {_criticalTimeSlowing}");
    }

    private static void ObserveStat(string name, float val)
    {
        if (name == "TimeSlowValue")
            _defaultTimeSlowing = ShipStats.GetValue("TimeSlowValue");
    }

    public static void SlowDown()
    {
        if (!Workable)
            return;

        if (AffectCriticalState && CriticalState)
            SetTimeScale(_criticalTimeSlowing);
        
        else 
            SetTimeScale(DefaultTimeSlowing);

        TimeSlow?.Invoke();
        //print("time slow");
    }

    public static void Recover()
    {
        SetTimeScale(1f);
        TimeResume?.Invoke();
    }

    private static void SetTimeScale(float value)
    {
        if (!Workable)
            return;

        if (Time.timeScale == 0)
            return;
        
        if (value == 0)
            throw new System.Exception("Устанавливайте время равное 0 через метод Pause()");

        Time.timeScale = value;
        Time.fixedDeltaTime = normalFixedDeltaTime * value;
        //print("time custom set");
    }

    public static void PauseRequest(string source)
    {
        if (_pauseRequests.Contains(source)) return;

        _pauseRequests.Add(source);
            
        Time.timeScale = 0;
        TimePaused?.Invoke();
    }

    public static void ResumeRequest(string source, bool immediately = false)
    {
        if (!_pauseRequests.Contains(source) && !immediately) return;

        if (immediately) _pauseRequests.Clear();
        else 
        {
            _pauseRequests.Remove(source);
            if (_pauseRequests.Count > 0) return;
        }
        

        Time.timeScale = 1f;
        Time.fixedDeltaTime = normalFixedDeltaTime;
        TimeNormalized?.Invoke();
    }
}
