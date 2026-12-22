
using UnityEngine;

public class ChoiceModuleDataEntryUI : ModuleDataEntryUI
{
    [SerializeField] private GameObject highlight;
    private ModuleChoiceUI _moduleChoiceUI;

    public virtual void SetupChoiceData(ModuleData moduleData, ModuleDataDisplayUI moduleDataDisplayUI, ModuleChoiceUI moduleChoiceUI)
    {
        base.SetupData(moduleData, moduleDataDisplayUI);
        _moduleChoiceUI = moduleChoiceUI;
        Deselect();
        if (_button != null) _button.onClick.AddListener(Select);
    }

    public void Select()
    {
        _moduleChoiceUI.SelectChoiceEntry(handledModuleData);
        highlight.SetActive(true);
    }

    public void Deselect()
    {
        highlight.SetActive(false);
    }
}
