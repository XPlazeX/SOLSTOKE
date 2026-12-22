using UnityEngine;

[CreateAssetMenu(fileName = "EnvironmentDB", menuName = "Teleplane2/EnvironmentDB", order = 0)]
public class EnvironmentDB : ScriptableObject {
    [SerializeField] private EnvironmentObject[] _environmentObjects;
    [Header("Информация только для просмотра. Изменения не будут учтены.")]
    [SerializeField] private AnimationCurve _selectionCurve;

    private float _maxTime;

    public EnvironmentObject[] Objects => _environmentObjects;

    private void OnEnable()
    {
        BuildSelectionCurve();
    }

    private void OnValidate()
    {
        BuildSelectionCurve();
    }

    public void BuildSelectionCurve()
    {
        _selectionCurve = new AnimationCurve();
        _maxTime = 0f;

        if (_environmentObjects == null) return;

        for (int i = 0; i < _environmentObjects.Length; i++)
        {
            EnvironmentObject environmentObject = _environmentObjects[i];
            if (environmentObject == null || environmentObject.Sample == null || environmentObject.Chance <= 0f)
                continue;

            // Each object occupies an interval whose length equals its weight.
            _selectionCurve.AddKey(new Keyframe(_maxTime, i, float.PositiveInfinity, float.PositiveInfinity));
            _maxTime += environmentObject.Chance;
        }
    }

    public PullableObject PickRandom()
    {
        if (_selectionCurve == null)
            BuildSelectionCurve();

        if (_maxTime <= 0f) return null;

        int selectedIndex = Mathf.RoundToInt(_selectionCurve.Evaluate(Random.Range(0f, _maxTime)));
        return _environmentObjects[selectedIndex].Sample;
    }
}

[System.Serializable]
public class EnvironmentObject
{
    [SerializeField] private PullableObject _sample;
    [SerializeField][Range(0.01f, 1000f)] private float _chance;

    public PullableObject Sample => _sample;
    public float Chance => _chance;
}
