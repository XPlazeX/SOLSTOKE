using UnityEngine;

[CreateAssetMenu(fileName = "LevelThreatProgressionData", menuName = "LevelThreatProgressionData", order = 0)]
public class LevelThreatProgressionData : ScriptableObject 
{
    [SerializeField] private LevelThreatStep[] levelThreatSteps = new LevelThreatStep[6];

    public int GetThreatStepIndex(float accumulatedThreat)
    {
        int result = 0;

        for (int i = 0; i < levelThreatSteps.Length; i++)
        {
            if (levelThreatSteps[i].requiringThreat > result) return result;

            result++;
        }

        return Mathf.Max(result, levelThreatSteps.Length - 1);
    }

    public LevelThreatStep GetThreatStep(int index) => levelThreatSteps[Mathf.Clamp(index, 0, levelThreatSteps.Length - 1)];

    public float GetLastMaxThreat() => levelThreatSteps[levelThreatSteps.Length - 1].requiringThreat;

    public int MaxThreatStep => levelThreatSteps.Length - 1;
}

[System.Serializable]
public struct LevelThreatStep
{
    public float requiringThreat;
    public float budgetGrowthMultiplier;
    public float maxWeightMultiplier;
}