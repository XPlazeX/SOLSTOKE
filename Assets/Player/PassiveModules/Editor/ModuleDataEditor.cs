using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ModuleData))]
[CanEditMultipleObjects]
public class ModuleDataEditor : Editor
{
    private const float ICON_SIZE = 80f;

    private SerializedProperty script;
    private SerializedProperty id;
    private SerializedProperty resourcesAddresses;
    private SerializedProperty localizedName;
    private SerializedProperty localizedDescription;
    private SerializedProperty icon;
    private SerializedProperty rarity;
    private SerializedProperty choiceWeight;
    private SerializedProperty type;
    private SerializedProperty requiringModules;
    private SerializedProperty breedType;
    private SerializedProperty implantSlot;
    private SerializedProperty implantWeight;
    private SerializedProperty isLegendary;
    private GameObject modulePrefabToAdd;

    private void OnEnable()
    {
        script = serializedObject.FindProperty("m_Script");
        id = serializedObject.FindProperty("id");
        resourcesAddresses = serializedObject.FindProperty("resourcesAddresses");
        localizedName = serializedObject.FindProperty("localizedName");
        localizedDescription = serializedObject.FindProperty("localizedDescription");
        icon = serializedObject.FindProperty("icon");
        rarity = serializedObject.FindProperty("rarity");
        choiceWeight = serializedObject.FindProperty("choiceWeight");
        type = serializedObject.FindProperty("type");
        requiringModules = serializedObject.FindProperty("requiringModules");
        breedType = serializedObject.FindProperty("breedType");
        implantSlot = serializedObject.FindProperty("implantSlot");
        implantWeight = serializedObject.FindProperty("implantWeight");
        isLegendary = serializedObject.FindProperty("isLegendary");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.PropertyField(script);
        }

        EditorGUILayout.PropertyField(id);
        DrawModulePrefabAddressField();
        EditorGUILayout.PropertyField(resourcesAddresses, true);
        EditorGUILayout.PropertyField(localizedName, true);
        EditorGUILayout.PropertyField(localizedDescription, true);
        DrawIcon();
        EditorGUILayout.Space();

        // Reset the weight only when the rarity control is changed.
        EditorGUI.BeginChangeCheck();
        EditorGUILayout.PropertyField(rarity);
        if (EditorGUI.EndChangeCheck())
        {
            choiceWeight.floatValue = rarity.intValue == (int)ModuleRarity.Rare
                ? ModuleData.RARE_DEFAULT_CHOICE_WEIGHT
                : ModuleData.COMMON_DEFAULT_CHOICE_WEIGHT;
        }

        EditorGUILayout.PropertyField(choiceWeight);
        EditorGUILayout.PropertyField(type);
        EditorGUILayout.Space();

        if (type.hasMultipleDifferentValues)
        {
            EditorGUILayout.HelpBox("Select modules of the same type to edit type-specific fields.", MessageType.Info);
        }
        else
        {
            switch ((ModuleType)type.intValue)
            {
                case ModuleType.Mutation:
                case ModuleType.Evolution:
                    EditorGUILayout.PropertyField(requiringModules, true);
                    EditorGUILayout.PropertyField(breedType);
                    break;

                case ModuleType.Implant:
                    EditorGUILayout.PropertyField(implantSlot);
                    EditorGUILayout.PropertyField(implantWeight);
                    EditorGUILayout.PropertyField(isLegendary);
                    break;
            }
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawModulePrefabAddressField()
    {
        if (targets.Length != 1)
        {
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.ObjectField("Add module prefab", null, typeof(GameObject), false);
            }

            EditorGUILayout.HelpBox("Select one ModuleData asset to add a prefab address.", MessageType.Info);
            return;
        }

        EditorGUI.BeginChangeCheck();
        GameObject selectedPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Add module prefab",
            modulePrefabToAdd,
            typeof(GameObject),
            false);

        if (!EditorGUI.EndChangeCheck()) return;

        modulePrefabToAdd = selectedPrefab;
        if (modulePrefabToAdd == null) return;

        string assetPath = AssetDatabase.GetAssetPath(modulePrefabToAdd).Replace('\\', '/');
        const string resourcesPrefix = "/Resources/ModulePrefabs/";
        int resourcesIndex = assetPath.IndexOf(resourcesPrefix, System.StringComparison.OrdinalIgnoreCase);
        if (resourcesIndex < 0 || !assetPath.EndsWith(".prefab", System.StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogWarning("Module prefab must be inside a Resources/ModulePrefabs folder.", modulePrefabToAdd);
            return;
        }

        if (modulePrefabToAdd.GetComponent<Module>() == null)
        {
            Debug.LogWarning("The selected prefab does not have a Module component.", modulePrefabToAdd);
            return;
        }

        string address = assetPath.Substring(resourcesIndex + resourcesPrefix.Length);
        address = address.Substring(0, address.Length - ".prefab".Length);

        if (HasAddress(resourcesAddresses, address)) return;

        int newIndex = resourcesAddresses.arraySize;
        resourcesAddresses.InsertArrayElementAtIndex(newIndex);
        resourcesAddresses.GetArrayElementAtIndex(newIndex).stringValue = address;
    }

    private static bool HasAddress(SerializedProperty addresses, string address)
    {
        for (int i = 0; i < addresses.arraySize; i++)
        {
            if (addresses.GetArrayElementAtIndex(i).stringValue == address)
                return true;
        }

        return false;
    }

    private void DrawIcon()
    {
        Rect row = EditorGUILayout.GetControlRect(false, ICON_SIZE);
        Rect iconRect = EditorGUI.PrefixLabel(row, new GUIContent(icon.displayName));
        iconRect.width = ICON_SIZE;

        EditorGUI.ObjectField(iconRect, icon, typeof(Sprite), GUIContent.none);
    }
}
