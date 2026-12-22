using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class ModuleDataPlayerCollection
{
    [SerializeField] private List<string> moduleDataPickHistory = new List<string>();

    private ModuleDataDatabase _database;
    private bool _dirty;
    public bool Actual => !_dirty;
    public List<string> PickHistory => moduleDataPickHistory;
    
    public List<string> ImplantsSorted {get; private set;} = new List<string>();
    public List<string> MutationsAndEvolutionsSorted {get; private set;} = new List<string>();
    public List<string> MutationsSorted {get; private set;} = new List<string>();
    public List<string> EvolutionsSorted {get; private set;} = new List<string>();

    public ModuleDataPlayerCollection (ModuleDataDatabase database)
    {
        _database = database;
        moduleDataPickHistory = new List<string>();
        _dirty = false;
    }
    public ModuleDataPlayerCollection (ModuleDataDatabase database, string[] pickHistory)
    {
        _database = database;
        moduleDataPickHistory = new List<string>(pickHistory);
        _dirty = true;
        UpdateCollection();
    }
    public ModuleDataPlayerCollection (ModuleDataDatabase database, List<string> pickHistory)
    {
        _database = database;
        moduleDataPickHistory = new List<string>(pickHistory);
        _dirty = true;
        UpdateCollection();
    }

    public void SetDatabase(ModuleDataDatabase database)
    {
        _database = database;
        _dirty = true;
        UpdateCollection();
    }

    public ImplantsSnapshot GetImplantsSnapshot()
    {
        if (_database == null) throw new System.Exception("Коллекция не содержит ссылки на ModuleDataDatabase");
        if (_dirty) UpdateCollection();

        List<ModuleData> implants = ImplantsSorted
            .Select(id => _database.GetModuleData(id))
            .ToList();

        ImplantsSnapshot implantsSnapshot = new ImplantsSnapshot();
        for (int i = 0; i < implants.Count; i++)
        {
            switch (implants[i].ImplantSlot)
            {
                case ImplantSlot.Stinger:
                    implantsSnapshot.stingerId = implants[i].Id;
                break;
                case ImplantSlot.Shell:
                    implantsSnapshot.shellId = implants[i].Id;
                break;
                case ImplantSlot.Gills:
                    implantsSnapshot.gillsId = implants[i].Id;
                break;
                case ImplantSlot.Pusher:
                    implantsSnapshot.pusherId = implants[i].Id;
                break;
                case ImplantSlot.Dynamomicelium:
                    implantsSnapshot.dynamomiceliumId = implants[i].Id;
                break;
                case ImplantSlot.Neuromicelium:
                    implantsSnapshot.neuromiceliumId = implants[i].Id;
                break;
                default:
                    throw new System.Exception($"Неизвестный слот импланта: {implants[i].ImplantSlot}");
            }
        }

        return implantsSnapshot;
    }

    public List<string> GetAllSorted()
    {
        if (_database == null) throw new System.Exception("Коллекция не содержит ссылки на ModuleDataDatabase");
        if (_dirty) UpdateCollection();

        List<string> allSorted = new List<string>(ImplantsSorted);
        allSorted.AddRange(MutationsAndEvolutionsSorted);

        return allSorted;
    }

    public void AddPickedModuleId(string id)
    {
        if (_database == null) throw new System.Exception("Коллекция не содержит ссылки на ModuleDataDatabase");
        
        moduleDataPickHistory.Add(id);
        _dirty = true;
        UpdateCollection();
    }

    private void UpdateCollection()
    {
        if (!_dirty || _database == null) return;

        MutationsAndEvolutionsSorted = moduleDataPickHistory
            .Where(id =>
            {
                if (id == null) return false;
                ModuleData m = _database.GetModuleData(id);
                return m != null && m.Type != ModuleType.Implant;
            })
            .ToList();

        ImplantsSorted = moduleDataPickHistory
            .Where(id => id != null)
            .Select(id => _database.GetModuleData(id))
            .Where(module => module != null && module.Type == ModuleType.Implant)
            .GroupBy(module => module.ImplantSlot)
            .Select(group => group.Last())
            .OrderBy(module => module.ImplantSlot)
            .Select(module => module.Id)
            .ToList();

        MutationsSorted = MutationsAndEvolutionsSorted
            .Where(id => id != null)
            .Select(id => _database.GetModuleData(id))
            .Where(module => module != null && module.Type == ModuleType.Mutation)
            .Select(module => module.Id)
            .ToList();

        EvolutionsSorted = MutationsAndEvolutionsSorted
            .Where(id => !MutationsSorted.Contains(id))
            .ToList();

        _dirty = false;

    }
}
