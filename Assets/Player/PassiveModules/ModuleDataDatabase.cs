using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ModuleDataDatabase : MonoBehaviour
{
    [SerializeField] private ModuleData[] gameTotalModuleDatas;

    public ModuleData[] TotalModuleDatas => gameTotalModuleDatas;

    private Dictionary<string, ModuleData> _searchDictionary;

    public ModuleData GetModuleData(string id)
    {
        if (_searchDictionary == null) RebuildSearchDictionary();

        if (!_searchDictionary.ContainsKey(id)) 
            throw new System.ArgumentException($"Неизвестный Id ModuleData: {id}");
        return _searchDictionary[id];
    }

    private void RebuildSearchDictionary()
    {
        _searchDictionary = new Dictionary<string, ModuleData>();
        for (int i = 0; i < gameTotalModuleDatas.Length; i++)
        {
            _searchDictionary[gameTotalModuleDatas[i].Id] = gameTotalModuleDatas[i];
        }
    }

    public List<ModuleData> GetModuleDataChoice(ModuleType type, int count, bool legendaryImplants, List<string> obtainedModules)
    {
        List<ModuleData> choiceModules = new List<ModuleData>();
        if (count <= 0) return choiceModules;

        HashSet<string> obtainedIds = obtainedModules != null
            ? new HashSet<string>(obtainedModules)
            : new HashSet<string>();

        List<ModuleData> selectionPool = gameTotalModuleDatas
            .Where(module => module != null && !string.IsNullOrEmpty(module.Id))
            .Where(module => module.Type == type)
            .Where(module => type != ModuleType.Implant || module.IsLegendary == legendaryImplants)
            .Where(module => module.ChoiceWeight > 0f && !float.IsInfinity(module.ChoiceWeight))
            .Where(module => !obtainedIds.Contains(module.Id))
            .GroupBy(module => module.Id)
            .Select(group => group.First())
            .ToList();

        for (int i = 0; i < count && selectionPool.Count > 0; i++)
        {
            // После удаления выбранного модуля сумма весов изменяется.
            double totalWeight = 0;
            for (int j = 0; j < selectionPool.Count; j++)
                totalWeight += selectionPool[j].ChoiceWeight;

            double randomWeight = Random.value * totalWeight;
            double cumulativeWeight = 0;
            // Random.value может вернуть 1: в этом случае выбираем последний модуль.
            int selectedIndex = selectionPool.Count - 1;

            for (int j = 0; j < selectionPool.Count; j++)
            {
                cumulativeWeight += selectionPool[j].ChoiceWeight;
                if (randomWeight < cumulativeWeight)
                {
                    selectedIndex = j;
                    break;
                }
            }

            choiceModules.Add(selectionPool[selectedIndex]);
            selectionPool.RemoveAt(selectedIndex);
        }

        return choiceModules;
    }
}
