using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ModuleCore : MonoBehaviour
{
    public const string MODULES_PATH = "ModulePrefabs/";
    
    public static event System.Action PlayerModulesUpdated;
    
    [SerializeField] private ModuleDataDatabase moduleDatabase;
    [SerializeField] private bool testMode = true;
    [SerializeField] private AttackPattern testWeaponPattern;
    [SerializeField] private Device testDevice;
    [SerializeField] private Module[] testLoadingModules;
    [SerializeField] private ModuleDataPlayerCollection debugModuleCollection;

    private ModuleDataPlayerCollection _playerModulesCollection;
    private List<string> _spawnedPlayerModuleIds = new List<string>();

    public ModuleDataPlayerCollection PlayerModulesCollection => _playerModulesCollection;
    public ModuleDataDatabase ModulesDatabase => moduleDatabase;

    public void Initialize() {
        GameSessionSave save = GameSessionInfoHandler.GetSessionSave();
        _playerModulesCollection = testMode ? debugModuleCollection : new ModuleDataPlayerCollection(
            moduleDatabase, save != null ? save.ModulePickHistory : new List<string>());
        _playerModulesCollection.SetDatabase(moduleDatabase);
        
        UpdatePlayerModules(_playerModulesCollection);
        if (testMode) TestLoadModules();
    }

    private void TestLoadModules()
    {
        SpawnModule(testWeaponPattern, Player.PlayerTransform);
        SpawnModule(testDevice, Player.PlayerTransform);

        for (int i = 0; i < testLoadingModules.Length; i++)
        {
            SpawnModule(testLoadingModules[i], Player.PlayerTransform);
            print($"Загружен тестовый модуль NUM={i}");
        }
    }

    public void AddPickedModuleId(string moduleDataId)
    {
        _playerModulesCollection.AddPickedModuleId(moduleDataId);
        UpdatePlayerModules(_playerModulesCollection);

        if (!testMode)
        {
            GameSessionSave save = GameSessionInfoHandler.GetSessionSave();
            if (save != null)
            {
                save.ModulePickHistory = new List<string>(_playerModulesCollection.PickHistory);
                GameSessionInfoHandler.RewriteSessionSave(save);
            }
        }
    }

    public void UpdatePlayerModules(ModuleDataPlayerCollection playerModulesCollection)
    {
        if (moduleDatabase == null) throw new System.Exception("ModuleDataDatabase is null");
        if (!playerModulesCollection.Actual) throw new System.Exception("Not actual ModuleDataPlayerCollection");

        List<string> modulesToSpawn = playerModulesCollection
            .GetAllSorted()
            .Skip(_spawnedPlayerModuleIds.Count)
            .ToList();

        List<Module> modulesToLoad = new List<Module>();

        for (int i = 0; i < modulesToSpawn.Count; i++)
        {
            ModuleData md = moduleDatabase.GetModuleData(modulesToSpawn[i]);
            if (md == null)
            {
                Debug.LogError($"ModuleData with id: {modulesToSpawn[i]} is null");
                continue;
            }

            modulesToLoad.AddRange(SpawnModulesFromData(md, Player.PlayerTransform, false));
            _spawnedPlayerModuleIds.Add(md.Id);
        }

        for (int i = 0; i < modulesToLoad.Count; i++)
        {
            modulesToLoad[i].Load();
        }

        PlayerModulesUpdated?.Invoke();
    }

    public static List<Module> SpawnModulesFromData(ModuleData moduleData, Transform parent = null, bool autoLoad = true)
    {
        List<Module> spawnedModules = new List<Module>();

        foreach (string modulePath in moduleData.ResourcesAddresses)
        {
            string path = MODULES_PATH + modulePath;
            Module modulePrefab = Resources.Load<Module>(path);
            if (modulePrefab == null)
            {
                Debug.LogError($"Не найден префаб модуля по пути: {path}");
                continue;
            }
            spawnedModules.AddRange(SpawnModule(modulePrefab, parent, false));
        }
        
        if (autoLoad)
        {
            for (int i = 0; i < spawnedModules.Count; i++){spawnedModules[i].Load();}
        }

        return spawnedModules;
    }

    public static List<Module> SpawnModule(Module modulePrefab, Transform parent = null, bool autoLoad = true, Component source = null)
    {
        List<Module> spawnedModules = new List<Module>();

        Module m = Instantiate(modulePrefab);
        if (parent != null)
        {
            m.transform.position = parent.position;
            m.transform.SetParent(parent);
        }

        if (source != null)
            CombatTags.Assign(m, CombatTags.OnObject(m).Union(CombatTags.FromSource(source)));

        print($"Spawn module : {m.gameObject.name}");

        spawnedModules.Add(m);
        spawnedModules.AddRange(m.GetComponents<Module>().Where(module => module != m));

        foreach (Module module in spawnedModules)
            CombatObjectRegistry.Current.Register(module);

        if (autoLoad)
        {
            for (int i = 0; i < spawnedModules.Count; i++)
            {
                spawnedModules[i].Load();
            }
        }

        return spawnedModules;
    }

}



