#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Makes editable visual snapshots without replacing the gameplay components used at runtime.
[InitializeOnLoad]
public static class GenerateVisualPrefabs
{
    private const string PendingKey = "NoMansGround.GenerateVisualPrefabs";
    private const string Output = "Assets/GeneratedVisualPrefabs";

    static GenerateVisualPrefabs()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Tools/No Man's Ground/Generate Visual Prefabs")]
    public static void Generate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Stop Play mode before generating visual prefabs.");
            return;
        }
        if (!EditorSceneManagerSavePrompt()) return;
        SessionState.SetBool(PendingKey, true);
        EditorApplication.isPlaying = true;
    }

    private static bool EditorSceneManagerSavePrompt()
    {
        return UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(PendingKey, false)) return;
        SessionState.EraseBool(PendingKey);
        try
        {
            CreateFolder("Assets", "GeneratedVisualPrefabs");
            CreateFolder(Output, "Materials");
            GenerateAll();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Visual prefabs created in " + Output + ". These are editable visual snapshots used by the runtime prefab library.");
        }
        catch (Exception exception) { Debug.LogException(exception); }
        finally { EditorApplication.isPlaying = false; }
    }

    private static void CreateFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }

    private static void GenerateAll()
    {
        Save("RifleNest", root => root.AddComponent<RifleNestVisual>());
        foreach (TowerType type in new[] { TowerType.Sniper, TowerType.Grenade, TowerType.Flamethrower, TowerType.MachineGun, TowerType.Mortar })
            Save(type.ToString(), root => root.AddComponent<SpecialistTowerVisual>().Build(type));
        foreach (TowerType type in new[] { TowerType.Searchlight, TowerType.Medic, TowerType.RecruitmentCenter, TowerType.EngineeringStation, TowerType.SupplyCenter })
            Save(type.ToString(), root => root.AddComponent<SupportBuildingVisual>().Build(type));
        Save("Barricade", root => root.AddComponent<FieldDefenseVisual>().BuildBarricade());
        Save("BarbedWire", root => root.AddComponent<FieldDefenseVisual>().BuildWire());
        Save("Airfield", root => { root.transform.localScale = new Vector3(1f, 1f, 5f); root.AddComponent<AirfieldVisual>().BuildRunway(); });
        Save("Aircraft", root => root.AddComponent<AirfieldVisual>().BuildAircraft());
        Save("Armory", root => { root.transform.localScale = new Vector3(4f, 1f, 4f); root.AddComponent<ArmoryTankVisual>().BuildArmory(); });
        Save("Tank", root => root.AddComponent<ArmoryTankVisual>().BuildTank());
        Save("Headquarters", root => { root.transform.localScale = new Vector3(1.4f, 1f, 1.4f); root.AddComponent<HeadquartersVisual>(); });
        Save("Zombie", root => root.AddComponent<ZombieVisual>());
    }

    private static void Save(string name, Action<GameObject> build)
    {
        string prefabPath = Output + "/" + name + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
        {
            Debug.LogWarning("Skipped existing prefab: " + prefabPath);
            return;
        }

        GameObject root = new GameObject(name);
        try
        {
            build(root);
            if (root.transform.childCount == 0)
                throw new InvalidOperationException("Cannot generate " + name + ": its source visual prefab is missing. Restore the prefab instead.");
            var copies = new Dictionary<Material, Material>();
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                Material original = renderer.sharedMaterial;
                if (original == null) continue;
                if (!copies.TryGetValue(original, out Material persistent))
                {
                    persistent = new Material(original);
                    string path = AssetDatabase.GenerateUniqueAssetPath(Output + "/Materials/" + name + "_" + copies.Count + ".mat");
                    AssetDatabase.CreateAsset(persistent, path);
                    copies.Add(original, persistent);
                }
                renderer.sharedMaterial = persistent;
            }
            foreach (Collider collider in root.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(collider);
            foreach (MonoBehaviour component in root.GetComponents<MonoBehaviour>()) UnityEngine.Object.DestroyImmediate(component);
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }
}
#endif
