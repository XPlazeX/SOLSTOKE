using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModuleDataDisplayUI : MonoBehaviour
{
    public event System.Action<ModuleData> InfoUpdated;

    [SerializeField] private CanvasGroup rootCanvasGroup;
    [SerializeField] private Image moduleIcon;
    [SerializeField] private TMP_Text headerLabel;
    [SerializeField] private TMP_Text infoLabel;
    [SerializeField] private TMP_Text descriptionLabel;
    [Space()]
    [SerializeField] private Graphic[] coloringGraphics;
    [SerializeField] private Color mutationColor;
    [SerializeField] private Color evolutionColor;
    [SerializeField] private Color implantColor;
    [SerializeField] private Color legendaryImplantColor;

    public void Hide()
    {
        if (rootCanvasGroup != null) rootCanvasGroup.alpha = 0f;
    }

    public void Show()
    {
        if (rootCanvasGroup != null) rootCanvasGroup.alpha = 1f;
    }

    public void DisplayModuleData(ModuleData moduleData)
    {
        if (moduleData == null) return;

        if (moduleIcon != null) moduleIcon.sprite = moduleData.Icon;
        if (headerLabel != null) headerLabel.text = moduleData.LocalizedName;
        if (infoLabel != null) infoLabel.text = BuildInfoString(moduleData);
        if (descriptionLabel != null) descriptionLabel.text = moduleData.LocalizedDescription;

        Color actualColor = GetActualColor(moduleData);
        for (int i = 0; i < coloringGraphics.Length; i++)
        {
            if (coloringGraphics[i] != null)
            {
                float originalAlpha = coloringGraphics[i].color.a;
                coloringGraphics[i].color = new Color(actualColor.r, actualColor.g, actualColor.b, originalAlpha);
            }
        }

        if (rootCanvasGroup != null) Show();

        InfoUpdated?.Invoke(moduleData);
    }

    private string BuildInfoString(ModuleData data)
    {
        string result = "";
        switch (data.Type)
        {
            case ModuleType.Mutation:
                if (data.Rarity == ModuleRarity.Common) return new LocalizedString("Modules/MUTATION_COMMON").Value;
                else return new LocalizedString("Modules/MUTATION_RARE").Value;
            case ModuleType.Evolution:
                if (data.Rarity == ModuleRarity.Common) return new LocalizedString("Modules/EVOLUTION_COMMON").Value;
                else return new LocalizedString("Modules/EVOLUTION_RARE").Value;
            case ModuleType.Implant:
                if (data.IsLegendary) result = new LocalizedString("Modules/LEGENDARY_IMPLANT").Value + " ";
                switch (data.ImplantSlot)
                {
                    case ImplantSlot.Stinger: return result + new LocalizedString("Modules/IMPLANT_STINGER").Value;
                    case ImplantSlot.Shell: return result + new LocalizedString("Modules/IMPLANT_SHELL").Value;
                    case ImplantSlot.Gills: return result + new LocalizedString("Modules/IMPLANT_GILLS").Value;
                    case ImplantSlot.Pusher: return result + new LocalizedString("Modules/IMPLANT_PUSHER").Value;
                    case ImplantSlot.Dynamomicelium: return result + new LocalizedString("Modules/IMPLANT_DYNAMOMICELIUM").Value;
                    case ImplantSlot.Neuromicelium: return result + new LocalizedString("Modules/IMPLANT_NEUROMICELIUM").Value;
                    default:
                        return result;
                }
            default:
                return null;
        }
    }

    private Color GetActualColor(ModuleData moduleData)
    {
        switch (moduleData.Type)
        {
            case ModuleType.Mutation:
                return mutationColor;
            case ModuleType.Evolution:
                return evolutionColor;
            case ModuleType.Implant:
                if (moduleData.IsLegendary) return legendaryImplantColor;
                else return implantColor;
            default:
                return Color.white;
        }
    }
}
