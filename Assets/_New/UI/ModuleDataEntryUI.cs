using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ModuleDataEntryUI : MonoBehaviour
{
    [SerializeField] private Image moduleIcon;
    [Header("Удерживаемый в рантайме модуль")]
    [SerializeField] protected ModuleData handledModuleData;

    private ModuleDataDisplayUI _moduleDataDisplay;
    protected Button _button;

    public virtual void SetupData(ModuleData moduleData, ModuleDataDisplayUI moduleDataDisplayUI)
    {
        handledModuleData = moduleData;
        moduleIcon.sprite = moduleData.Icon;
        _moduleDataDisplay = moduleDataDisplayUI;
        
        _button = GetComponent<Button>();
        if (_button == null) return;
        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(DisplayInfo);
    }

    public void DisplayInfo()
    {
        if (_moduleDataDisplay != null) _moduleDataDisplay.DisplayModuleData(handledModuleData);
    }
}
