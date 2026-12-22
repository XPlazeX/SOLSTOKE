using System.Collections.Generic;
using UnityEngine;

public class UpgradesUI : MonoBehaviour
{
    private const string UPGRADES_PAUSE_CODE = "Upgrades";

    [SerializeField] private GameObject upgradesPanel;
    [SerializeField] private ModuleCore moduleCore;
    [SerializeField] private ModuleChoiceUI moduleChoiceUI;
    [SerializeField] private ModuleDataDisplayUI moduleDataDisplayUI;
    [SerializeField] private ColorFilterUI colorFilter;
    [SerializeField] private Color standardFilterColor;
    [SerializeField] private CrucibleCatcher crucibleCatcher;

    public void OpenPanel(UpgradeStageType upgradeStageType)
    {
        TimeHandler.PauseRequest(UPGRADES_PAUSE_CODE);
        moduleDataDisplayUI.Hide();
        upgradesPanel.SetActive(true);
        colorFilter.TransitionTo(standardFilterColor, true);
        
        List<ModuleData> choicingModules = GetChoicingModulas(upgradeStageType);
        moduleChoiceUI.DrawNewChoice(choicingModules);

        moduleChoiceUI.ModuleDataPicked += OnModuleDataPicked;
        moduleChoiceUI.Choiced += OnChoiced;
    }

    public void ClosePanel()
    {
        TimeHandler.ResumeRequest(UPGRADES_PAUSE_CODE);
        upgradesPanel.SetActive(false);
        colorFilter.Clear();
        crucibleCatcher.TryReleaseCatch();

        moduleChoiceUI.ModuleDataPicked -= OnModuleDataPicked;
        moduleChoiceUI.Choiced -= OnChoiced;
    }

    private List<ModuleData> GetChoicingModulas(UpgradeStageType upgradeStageType)
    {
        switch (upgradeStageType)
        {
            case UpgradeStageType.MutationsChoice:
                return moduleCore.ModulesDatabase.GetModuleDataChoice(
                    ModuleType.Mutation, 2, false, moduleCore.PlayerModulesCollection.PickHistory);

            default:
                return moduleCore.ModulesDatabase.GetModuleDataChoice(
                    ModuleType.Mutation, 2, false, moduleCore.PlayerModulesCollection.PickHistory);
        }
    }

    private void OnModuleDataPicked(ModuleData moduleData)
    {
        moduleCore.AddPickedModuleId(moduleData.Id);
    }

    private void OnChoiced()
    {
        ClosePanel();
    }
}

public enum UpgradeStageType
{
    MutationsChoice,
    ImplantsChoice,
    EvolutionsChoice,
    LegendaryChoice
}