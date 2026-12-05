using UnityEngine;

// References the editable visual prefabs so Unity includes them in player builds.
public class VisualPrefabLibrary : ScriptableObject
{
    public GameObject rifle, sniper, grenade, flamethrower, machineGun, mortar;
    public GameObject searchlight, medic, recruitment, engineering, supply;
    public GameObject barricade, barbedWire, airfield, aircraft, armory, tank, headquarters, zombie;

    private static VisualPrefabLibrary cached;
    private static VisualPrefabLibrary Instance
    {
        get
        {
            if (cached == null) cached = Resources.Load<VisualPrefabLibrary>("VisualPrefabLibrary");
            return cached;
        }
    }

    public static GameObject InstantiateVisual(string key, Transform parent)
    {
        VisualPrefabLibrary library = Instance;
        if (library == null) { Debug.LogWarning("Visual prefab library missing; visual cannot be created."); return null; }
        GameObject prefab = key switch
        {
            "Rifle" => library.rifle, "Sniper" => library.sniper, "Grenade" => library.grenade,
            "Flamethrower" => library.flamethrower, "MachineGun" => library.machineGun, "Mortar" => library.mortar,
            "Searchlight" => library.searchlight, "Medic" => library.medic, "RecruitmentCenter" => library.recruitment,
            "EngineeringStation" => library.engineering, "SupplyCenter" => library.supply,
            "Barricade" => library.barricade, "BarbedWire" => library.barbedWire, "Airfield" => library.airfield,
            "Aircraft" => library.aircraft, "Armory" => library.armory, "Tank" => library.tank,
            "Headquarters" => library.headquarters, "Zombie" => library.zombie, _ => null
        };
        if (prefab == null) { Debug.LogWarning($"Visual prefab missing for {key}; visual cannot be created."); return null; }
#if UNITY_EDITOR
        // Keep the source-prefab connection visible in the Editor hierarchy during play.
        GameObject instance = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, parent);
#else
        GameObject instance = Instantiate(prefab, parent, false);
#endif
        instance.name = key + " Visual";
        // Large prefab snapshots include their display scale. Gameplay roots already provide it.
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one;
        return instance;
    }
}
