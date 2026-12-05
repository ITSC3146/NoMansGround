using System.Collections.Generic;
using UnityEngine;

public class SupportBuildingVisual : MonoBehaviour
{
    private readonly List<Material> materials = new List<Material>();

    public void Build(TowerType type)
    {
        Renderer original = GetComponent<Renderer>();
        if (original != null) original.enabled = false;
        if (VisualPrefabLibrary.InstantiateVisual(type.ToString(), transform) != null) return;
        Material wood = MaterialFor(new Color(0.3f, 0.2f, 0.12f));
        Material canvas = MaterialFor(new Color(0.46f, 0.47f, 0.32f));
        Material metal = MaterialFor(new Color(0.18f, 0.2f, 0.18f));
        Material pale = MaterialFor(new Color(0.85f, 0.82f, 0.67f));
        Material red = MaterialFor(new Color(0.68f, 0.16f, 0.12f));

        if (type == TowerType.Searchlight)
        {
            Part("Base", new Vector3(0f, 0.08f, 0f), new Vector3(0.65f, 0.16f, 0.65f), wood);
            Part("Tripod post", new Vector3(0f, 0.38f, 0f), new Vector3(0.12f, 0.6f, 0.12f), metal);
            Part("Lamp housing", new Vector3(0f, 0.7f, 0.05f), new Vector3(0.38f, 0.32f, 0.35f), metal);
            Part("Lamp lens", new Vector3(0f, 0.7f, 0.24f), new Vector3(0.29f, 0.24f, 0.03f), pale);
            return;
        }

        Part("Platform", new Vector3(0f, 0.08f, 0f), new Vector3(0.9f, 0.16f, 0.9f), wood);
        Part("Canvas shelter", new Vector3(0f, 0.42f, 0f), new Vector3(0.7f, 0.6f, 0.65f), canvas);
        Part("Roof", new Vector3(0f, 0.76f, 0f), new Vector3(0.83f, 0.12f, 0.78f), wood);
        Part("Entrance", new Vector3(0f, 0.35f, 0.335f), new Vector3(0.24f, 0.4f, 0.025f), metal);

        if (type == TowerType.Medic)
        {
            Part("Medical sign", new Vector3(0f, 0.70f, 0.405f), new Vector3(0.3f, 0.23f, 0.035f), pale);
            Part("Cross vertical", new Vector3(0f, 0.70f, 0.43f), new Vector3(0.055f, 0.17f, 0.02f), red);
            Part("Cross horizontal", new Vector3(0f, 0.70f, 0.43f), new Vector3(0.17f, 0.055f, 0.02f), red);
        }
        else if (type == TowerType.RecruitmentCenter)
        {
            Part("Flag pole", new Vector3(-0.38f, 0.65f, -0.32f), new Vector3(0.035f, 1.2f, 0.035f), wood);
            Part("Recruitment flag", new Vector3(-0.26f, 1.08f, -0.32f), new Vector3(0.25f, 0.22f, 0.025f), pale);
        }
        else if (type == TowerType.EngineeringStation)
        {
            Part("Work bench", new Vector3(0.3f, 0.28f, 0.25f), new Vector3(0.25f, 0.12f, 0.35f), wood);
            Part("Tool", new Vector3(0.3f, 0.38f, 0.25f), new Vector3(0.035f, 0.1f, 0.25f), metal);
        }
        else if (type == TowerType.SupplyCenter)
        {
            Part("Supply crate left", new Vector3(-0.3f, 0.23f, 0.29f), new Vector3(0.22f, 0.24f, 0.22f), wood);
            Part("Supply crate right", new Vector3(0.3f, 0.23f, 0.29f), new Vector3(0.22f, 0.24f, 0.22f), wood);
            Part("Supply marking", new Vector3(0f, 0.7f, 0.405f), new Vector3(0.22f, 0.12f, 0.03f), pale);
        }
    }

    private Material MaterialFor(Color color)
    {
        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color = color };
        materials.Add(material);
        return material;
    }

    private void Part(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(transform, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
    }

    private void OnDestroy() { foreach (Material material in materials) if (material != null) Destroy(material); }
}
