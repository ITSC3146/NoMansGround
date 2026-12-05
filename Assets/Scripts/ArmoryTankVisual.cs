using System.Collections.Generic;
using UnityEngine;

// Visual-only prototype geometry; gameplay remains on the owning armory and tank.
public class ArmoryTankVisual : MonoBehaviour
{
    private readonly List<Material> materials = new List<Material>();
    private Transform turret;

    public void BuildArmory()
    {
        Renderer original = GetComponent<Renderer>();
        if (original != null) original.enabled = false;
        if (VisualPrefabLibrary.InstantiateVisual("Armory", transform) != null) return;
        Material wood = MakeMaterial(new Color(0.30f, 0.21f, 0.13f));
        Material canvas = MakeMaterial(new Color(0.42f, 0.43f, 0.31f));
        Material steel = MakeMaterial(new Color(0.20f, 0.23f, 0.20f));
        Material pale = MakeMaterial(new Color(0.72f, 0.70f, 0.55f));

        // The armory root is scaled to its four-by-four-cell footprint.
        Part("Workshop foundation", transform, new Vector3(0f, 0.05f, 0f), new Vector3(0.94f, 0.10f, 0.94f), wood);
        Part("Workshop walls", transform, new Vector3(0f, 0.36f, -0.08f), new Vector3(0.78f, 0.55f, 0.65f), canvas);
        Part("Workshop roof", transform, new Vector3(0f, 0.68f, -0.08f), new Vector3(0.88f, 0.12f, 0.75f), wood);
        Part("Garage entrance", transform, new Vector3(0f, 0.32f, 0.255f), new Vector3(0.38f, 0.43f, 0.025f), steel);
        for (int i = -1; i <= 1; i++)
            Part("Door slat", transform, new Vector3(i * 0.11f, 0.32f, 0.275f), new Vector3(0.015f, 0.4f, 0.01f), pale);
        Part("Workshop sign", transform, new Vector3(0f, 0.67f, 0.315f), new Vector3(0.33f, 0.12f, 0.025f), pale);
        Part("Supply crate left", transform, new Vector3(-0.34f, 0.18f, 0.32f), new Vector3(0.16f, 0.22f, 0.14f), wood);
        Part("Supply crate right", transform, new Vector3(0.34f, 0.18f, 0.32f), new Vector3(0.16f, 0.22f, 0.14f), wood);
        Part("Service chimney", transform, new Vector3(0.28f, 0.82f, -0.27f), new Vector3(0.08f, 0.30f, 0.08f), steel);
    }

    public void BuildTank()
    {
        GameObject prefabVisual = VisualPrefabLibrary.InstantiateVisual("Tank", transform);
        if (prefabVisual != null)
        {
            turret = prefabVisual.transform.Find("Turret pivot");
            if (turret == null) Debug.LogWarning("Tank prefab is missing its Turret pivot.", this);
            return;
        }
        Material armor = MakeMaterial(new Color(0.30f, 0.36f, 0.23f));
        Material darkArmor = MakeMaterial(new Color(0.21f, 0.27f, 0.18f));
        Material tracks = MakeMaterial(new Color(0.14f, 0.15f, 0.13f));
        Material metal = MakeMaterial(new Color(0.18f, 0.20f, 0.17f));

        // The tank root is positioned half a unit above the ground and remains unscaled.
        Part("Tank hull", transform, new Vector3(0f, -0.10f, 0f), new Vector3(0.62f, 0.30f, 0.82f), armor);
        Part("Front glacis", transform, new Vector3(0f, 0.02f, 0.25f), new Vector3(0.54f, 0.18f, 0.32f), darkArmor);
        for (int side = -1; side <= 1; side += 2)
        {
            Part("Track housing", transform, new Vector3(side * 0.35f, -0.18f, 0f), new Vector3(0.17f, 0.34f, 0.88f), tracks);
            for (int i = -2; i <= 2; i++)
                Part("Track plate", transform, new Vector3(side * 0.445f, -0.17f, i * 0.15f), new Vector3(0.025f, 0.23f, 0.08f), metal);
        }
        GameObject turretObject = new GameObject("Turret pivot");
        turretObject.transform.SetParent(transform, false);
        turretObject.transform.localPosition = new Vector3(0f, 0.10f, -0.05f);
        turret = turretObject.transform;
        Part("Turret", turret, new Vector3(0f, 0.08f, 0f), new Vector3(0.42f, 0.20f, 0.38f), darkArmor);
        Part("Commander hatch", turret, new Vector3(0f, 0.20f, -0.07f), new Vector3(0.19f, 0.05f, 0.16f), metal);
        Part("Cannon", turret, new Vector3(0f, 0.08f, 0.35f), new Vector3(0.09f, 0.09f, 0.48f), metal);
    }

    public void AimTurret(Vector3 target)
    {
        if (turret == null) return;
        Vector3 direction = target - turret.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f) turret.rotation = Quaternion.LookRotation(direction);
    }

    private Material MakeMaterial(Color color)
    {
        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = color };
        materials.Add(material);
        return material;
    }

    private static void Part(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
    }

    private void OnDestroy() { foreach (Material material in materials) if (material != null) Destroy(material); }
}
