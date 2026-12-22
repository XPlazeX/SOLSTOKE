using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StarProfile", menuName = "StarProfile", order = 0)]
public class StarProfile : ScriptableObject 
{
    [SerializeField] private string starId = "_star";
    [SerializeField] private Star starPrefab;
    [SerializeField] private int maxHeat = 1000;
    [SerializeField] private int startHeat = 100;
    [Header("Crucible")]
    [SerializeField] private int[] heatProgressionSteps = new int[2] {200, 500};
    [SerializeField] private List<CrucibleArea> crucibleAreas = new List<CrucibleArea>();
    [SerializeField] private Vector2 coronaSizeProgression = new Vector2(3f, 5f);
    [SerializeField] private float baseCoronaRegenReload = 0.2f;
    [Header("Size")]
    [SerializeField] private Vector2 radiusRange = new Vector2(0.16f, 1f);
    [SerializeField] private float completedSize = 2.5f;
    [Header("Main Color")]
    [SerializeField] private Gradient tintProgression;
    [SerializeField] private Vector2 temperatureRange = new Vector2(1000f, 2200f);
    [SerializeField] private Vector2 brightnessRange = new Vector2(1f, 2f);
    [SerializeField] private float completedBrightness = 3f;
    [Header("Corona")]
    [SerializeField] private Vector2 coronaThicknessRange = new Vector2(0.09f, 0.3f);
    [SerializeField] private Vector2 glowSizeRange = new Vector2(0.4f, 2f);
    [SerializeField] private Gradient glowGradient;
    [Header("Star Wind")]
    [SerializeField] private Gradient starwindGradient;
    [SerializeField] private Vector2 starwindLifetimeRange = new Vector2(0.5f, 4f);
    [SerializeField] private Vector2 starwindEmissionRange = new Vector2(10f, 60f);

    public string StarId { get => starId; set => starId = value; }
    public Star StarPrefab { get => starPrefab; set => starPrefab = value; }
    public int MaxHeat { get => maxHeat; set => maxHeat = value; }
    public int StartHeat { get => startHeat; set => startHeat = value; }
    public Vector2 RadiusRange { get => radiusRange; set => radiusRange = value; }
    public Gradient TintProgression { get => tintProgression; set => tintProgression = value; }
    public Vector2 TemperatureRange { get => temperatureRange; set => temperatureRange = value; }
    public Vector2 BrightnessRange { get => brightnessRange; set => brightnessRange = value; }
    public Vector2 CoronaThicknessRange { get => coronaThicknessRange; set => coronaThicknessRange = value; }
    public Vector2 GlowSizeRange { get => glowSizeRange; set => glowSizeRange = value; }
    public Gradient GlowGradient { get => glowGradient; set => glowGradient = value; }
    public Gradient StarwindGradient { get => starwindGradient; set => starwindGradient = value; }
    public Vector2 StarwindLifetimeRange { get => starwindLifetimeRange; set => starwindLifetimeRange = value; }
    public Vector2 StarwindEmissionRange { get => starwindEmissionRange; set => starwindEmissionRange = value; }
    public float CompletedBrightness { get => completedBrightness; set => completedBrightness = value; }
    public float CompletedSize { get => completedSize; set => completedSize = value; }
    public int[] HeatProgressionSteps { get => heatProgressionSteps; set => heatProgressionSteps = value; }
    public Vector2 CoronaSizeProgression { get => coronaSizeProgression; set => coronaSizeProgression = value; }
    public float BaseCoronaRegenReload { get => baseCoronaRegenReload; set => baseCoronaRegenReload = value; }
    public List<CrucibleArea> CrucibleAreas { get => crucibleAreas; set => crucibleAreas = value; }
}