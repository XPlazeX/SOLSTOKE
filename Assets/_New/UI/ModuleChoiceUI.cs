using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ModuleChoiceUI : MonoBehaviour
{
    public event System.Action Choiced;
    public event System.Action<ModuleData> ModuleDataPicked;

    [SerializeField] private ModuleDataDisplayUI moduleDataDisplayUI;
    [SerializeField] private Transform placingParentTransform;
    [SerializeField] private ChoiceModuleDataEntryUI mutationEntrySample;
    [SerializeField] private ChoiceModuleDataEntryUI evolutionEntrySample;
    [SerializeField] private ChoiceModuleDataEntryUI implantEntrySample;
    [SerializeField] private ChoiceModuleDataEntryUI legendaryImplantEntrySample;
    [SerializeField] private TMP_Text choiceLabel;
    [SerializeField] private LocalizedString localizedSelect = new LocalizedString("Modules/UI_CHOICE_GROWTH");
    [SerializeField] private LocalizedString localizedConfirm = new LocalizedString("Modules/UI_COMPLETE_CHOICE");

    private List<ModuleData> _activeChoice = new List<ModuleData>();
    private ModuleData _choicedModule;
    private List<ChoiceModuleDataEntryUI> _spawnedEntries = new List<ChoiceModuleDataEntryUI>();
    private bool _choiced;

    private void OnEnable() {
        moduleDataDisplayUI.InfoUpdated += OnDisplayInfoUpdated;
    }

    void OnDisable()
    {
        moduleDataDisplayUI.InfoUpdated -= OnDisplayInfoUpdated;
    }

    public void Clear()
    {
        ClearEntries();
        _activeChoice.Clear();
        _choicedModule = null;
        if (mutationEntrySample != null) mutationEntrySample.gameObject.SetActive(false);
        if (evolutionEntrySample != null) evolutionEntrySample.gameObject.SetActive(false);
        if (implantEntrySample != null) implantEntrySample.gameObject.SetActive(false);
        if (legendaryImplantEntrySample != null) legendaryImplantEntrySample.gameObject.SetActive(false);
        choiceLabel.text = localizedSelect;
        _choiced = false;
    }

    public void DrawNewChoice(List<ModuleData> moduleDatas)
    {
        Clear();
        _activeChoice.AddRange(moduleDatas);
        
        for (int i = 0; i < _activeChoice.Count; i++)
        {
            ChoiceModuleDataEntryUI choiceEntry = null;
            switch (_activeChoice[i].Type)
            {
                case ModuleType.Mutation:
                    choiceEntry = Instantiate(mutationEntrySample, placingParentTransform, false);
                break;
                case ModuleType.Evolution:
                    choiceEntry = Instantiate(evolutionEntrySample, placingParentTransform, false);
                break;
                case ModuleType.Implant:
                    if (_activeChoice[i].IsLegendary)
                        choiceEntry = Instantiate(legendaryImplantEntrySample, placingParentTransform, false);
                    else
                        choiceEntry = Instantiate(implantEntrySample, placingParentTransform, false);
                break;
                default:
                    break;
            }

            _spawnedEntries.Add(choiceEntry);
            choiceEntry.gameObject.SetActive(true);
            choiceEntry.SetupChoiceData(_activeChoice[i], moduleDataDisplayUI, this);
        }
    }

    public void SelectChoiceEntry(ModuleData moduleData)
    {
        if (_choiced) return;
        if (_choicedModule == null || moduleData != _choicedModule)
        {
            _choicedModule = moduleData;
            choiceLabel.text = localizedConfirm;
            return;
        } 
        _choiced = true;
        ModuleDataPicked?.Invoke(moduleData);
        Choiced?.Invoke();
    }

    private void Deselect()
    {
        for (int i = 0; i < _spawnedEntries.Count; i++)
        {
            _spawnedEntries[i].Deselect();
        }

        choiceLabel.text = localizedSelect;
    }

    private void ClearEntries()
    {
        for (int i = 0; i < _spawnedEntries.Count; i++)
        {
            _spawnedEntries[i].gameObject.SetActive(false);
            Destroy(_spawnedEntries[i]);
        }
        _spawnedEntries.Clear();
    }

    private void OnDisplayInfoUpdated(ModuleData moduleData)
    {
        if (_activeChoice.Contains(moduleData))
        {
            Deselect();
        }
    }
}
