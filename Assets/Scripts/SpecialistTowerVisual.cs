using System.Collections.Generic;
using UnityEngine;

// Runtime prototype visuals, kept separate from the tower's targeting and damage logic.
public class SpecialistTowerVisual : MonoBehaviour
{
    private readonly List<Material> materials = new List<Material>();
    private Transform weaponPivot;
    private Vector3 muzzleOffset;
    public Vector3 MuzzlePosition => weaponPivot != null ? weaponPivot.TransformPoint(muzzleOffset) : transform.position + Vector3.up * 0.65f;

    public void Build(TowerType type)
    {
        Renderer original = GetComponent<Renderer>();
        if (original != null) original.enabled = false;
        GameObject prefabVisual = VisualPrefabLibrary.InstantiateVisual(type.ToString(), transform);
        if (prefabVisual != null)
        {
            weaponPivot = prefabVisual.transform.Find("Weapon mount");
            muzzleOffset = type switch
            {
                TowerType.Sniper => new Vector3(0.1f, 0.16f, 0.55f),
                TowerType.MachineGun => new Vector3(0f, 0.15f, 0.55f),
                TowerType.Flamethrower => new Vector3(0.1f, 0.14f, 0.42f),
                TowerType.Grenade => new Vector3(0f, 0.27f, 0.39f),
                TowerType.Mortar => new Vector3(0f, 0.32f, 0.28f),
                _ => Vector3.zero
            };
            if (weaponPivot == null) Debug.LogWarning($"{type} prefab is missing its Weapon mount pivot.", this);
            return;
        }
        Material sand = NewMaterial(new Color(0.53f, 0.47f, 0.32f));
        Material wood = NewMaterial(new Color(0.29f, 0.19f, 0.11f));
        Material metal = NewMaterial(new Color(0.14f, 0.16f, 0.14f));
        Material uniform = NewMaterial(new Color(0.32f, 0.35f, 0.22f));
        Material accent = NewMaterial(type == TowerType.Flamethrower ? new Color(0.58f, 0.18f, 0.10f) : new Color(0.35f, 0.38f, 0.25f));

        Part("Duckboards", transform, new Vector3(0f, 0.06f, 0f), new Vector3(0.84f, 0.12f, 0.82f), wood);
        for (int i = -1; i <= 1; i++)
        {
            Part("Front sandbag", transform, new Vector3(i * 0.28f, 0.16f, 0.35f), new Vector3(0.27f, 0.19f, 0.2f), sand);
            Part("Upper sandbag", transform, new Vector3(i * 0.28f, 0.34f, 0.35f), new Vector3(0.27f, 0.17f, 0.2f), sand);
        }
        for (int side = -1; side <= 1; side += 2)
            Part("Side sandbag", transform, new Vector3(side * 0.36f, 0.16f, -0.05f), new Vector3(0.18f, 0.19f, 0.6f), sand);

        GameObject pivot = new GameObject("Weapon mount");
        pivot.transform.SetParent(transform, false);
        pivot.transform.localPosition = new Vector3(0f, 0.38f, 0f);
        weaponPivot = pivot.transform;
        Part("Operator torso", weaponPivot, new Vector3(0f, 0.12f, -0.19f), new Vector3(0.24f, 0.26f, 0.18f), uniform);
        Part("Helmet", weaponPivot, new Vector3(0f, 0.36f, -0.19f), new Vector3(0.2f, 0.07f, 0.18f), metal);
        Part("Head", weaponPivot, new Vector3(0f, 0.27f, -0.19f), new Vector3(0.14f, 0.14f, 0.14f), NewMaterial(new Color(0.67f, 0.52f, 0.38f)));

        switch (type)
        {
            case TowerType.Sniper:
                Part("Rifle stock", weaponPivot, new Vector3(0.1f, 0.12f, 0.01f), new Vector3(0.07f, 0.08f, 0.38f), wood);
                Part("Long rifle barrel", weaponPivot, new Vector3(0.1f, 0.16f, 0.32f), new Vector3(0.035f, 0.035f, 0.46f), metal);
                Part("Scope", weaponPivot, new Vector3(0.1f, 0.22f, 0.16f), new Vector3(0.06f, 0.06f, 0.22f), metal);
                muzzleOffset = new Vector3(0.1f, 0.16f, 0.55f);
                break;
            case TowerType.MachineGun:
                Part("Gun mount", weaponPivot, new Vector3(0f, -0.04f, 0.08f), new Vector3(0.12f, 0.24f, 0.12f), metal);
                Part("Machine-gun receiver", weaponPivot, new Vector3(0f, 0.14f, 0.09f), new Vector3(0.17f, 0.14f, 0.34f), metal);
                Part("Machine-gun barrel", weaponPivot, new Vector3(0f, 0.15f, 0.37f), new Vector3(0.07f, 0.07f, 0.35f), metal);
                Part("Ammo box", weaponPivot, new Vector3(0.18f, 0.08f, 0.02f), new Vector3(0.16f, 0.15f, 0.18f), accent);
                muzzleOffset = new Vector3(0f, 0.15f, 0.55f);
                break;
            case TowerType.Flamethrower:
                Part("Fuel tank left", weaponPivot, new Vector3(-0.12f, 0.14f, -0.32f), new Vector3(0.15f, 0.28f, 0.14f), accent);
                Part("Fuel tank right", weaponPivot, new Vector3(0.12f, 0.14f, -0.32f), new Vector3(0.15f, 0.28f, 0.14f), accent);
                Part("Flame projector", weaponPivot, new Vector3(0.1f, 0.14f, 0.18f), new Vector3(0.09f, 0.09f, 0.48f), metal);
                muzzleOffset = new Vector3(0.1f, 0.14f, 0.42f);
                break;
            case TowerType.Grenade:
                Part("Grenade crate", transform, new Vector3(0.28f, 0.14f, -0.22f), new Vector3(0.25f, 0.24f, 0.25f), wood);
                Part("Launcher mount", weaponPivot, new Vector3(0f, -0.02f, 0.1f), new Vector3(0.16f, 0.24f, 0.16f), metal);
                GameObject launcher = Part("Grenade launcher", weaponPivot, new Vector3(0f, 0.17f, 0.17f), new Vector3(0.14f, 0.14f, 0.48f), metal);
                launcher.transform.localRotation = Quaternion.Euler(-25f, 0f, 0f);
                muzzleOffset = new Vector3(0f, 0.27f, 0.39f);
                break;
            case TowerType.Mortar:
                Part("Mortar baseplate", weaponPivot, new Vector3(0f, -0.20f, 0.12f), new Vector3(0.42f, 0.08f, 0.42f), metal);
                GameObject tube = Part("Mortar tube", weaponPivot, new Vector3(0f, 0.09f, 0.12f), new Vector3(0.16f, 0.55f, 0.16f), metal);
                tube.transform.localRotation = Quaternion.Euler(35f, 0f, 0f);
                Part("Shell crate", transform, new Vector3(0.28f, 0.14f, -0.23f), new Vector3(0.22f, 0.24f, 0.25f), wood);
                muzzleOffset = new Vector3(0f, 0.32f, 0.28f);
                break;
        }
    }

    public void AimAt(Vector3 target)
    {
        if (weaponPivot == null) return;
        Vector3 direction = target - weaponPivot.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f) weaponPivot.rotation = Quaternion.LookRotation(direction);
    }

    private Material NewMaterial(Color color)
    {
        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = color };
        materials.Add(material);
        return material;
    }

    private static GameObject Part(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
        return obj;
    }

    private void OnDestroy() { foreach (Material material in materials) if (material != null) Destroy(material); }
}
