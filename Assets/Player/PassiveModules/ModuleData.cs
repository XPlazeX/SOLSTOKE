using UnityEngine;

[CreateAssetMenu(fileName = "ModuleData", menuName = "ModuleData", order = 0)]
public class ModuleData : ScriptableObject 
{
    public const float COMMON_DEFAULT_CHOICE_WEIGHT = 1f;
    public const float RARE_DEFAULT_CHOICE_WEIGHT = 0.1f;

    [SerializeField] private string id = "m_";
    [SerializeField] private string[] resourcesAddresses = new string[1] {"Mutations/"};
    [SerializeField] private LocalizedString localizedName = new LocalizedString("Modules/_NAME");
    [SerializeField] private LocalizedString localizedDescription = new LocalizedString("Modules/_DESCRIPTION");
    [SerializeField] private Sprite icon;
    [SerializeField] private ModuleRarity rarity;
    [SerializeField] private float choiceWeight = 1f;
    [SerializeField] private ModuleType type;
    // for mutations and evolutions
    [SerializeField] private string[] requiringModules;
    [SerializeField] private BreedType breedType = BreedType.None;
    // for implants
    [SerializeField] private ImplantSlot implantSlot;
    [SerializeField][Range(0, 5)] private int implantWeight = 1;
    [SerializeField] private bool isLegendary = false;

    public string Id => id;
    public string[] ResourcesAddresses => resourcesAddresses;
    public LocalizedString LocalizedName => localizedName;
    public LocalizedString LocalizedDescription => localizedDescription;
    public Sprite Icon => icon;
    public ModuleRarity Rarity => rarity;
    public float ChoiceWeight => choiceWeight;
    public ModuleType Type => type;
    public string[] RequiringModules => requiringModules;
    public BreedType BreedType => breedType;
    public ImplantSlot ImplantSlot => implantSlot;
    public int ImplantWeight => implantWeight;
    public bool IsLegendary => isLegendary;
}

public struct ImplantsSnapshot
{
    public string stingerId;
    public string shellId;
    public string gillsId;
    public string pusherId;
    public string dynamomiceliumId;
    public string neuromiceliumId;
}

public enum ModuleRarity
{
    Common,
    Rare
}

public enum ModuleType
{
    Mutation,
    Evolution,
    Implant
}

public enum ImplantSlot
{
    Stinger,
    Shell,
    Gills,
    Pusher,
    Dynamomicelium,
    Neuromicelium
}
