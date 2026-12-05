using System.Collections.Generic;
using UnityEngine;

public class HeadquartersVisual : MonoBehaviour
{
    private readonly List<Material> materials = new List<Material>();

    private void Awake()
    {
        Renderer original = GetComponent<Renderer>();
        if (original != null) original.enabled = false;
        if (VisualPrefabLibrary.InstantiateVisual("Headquarters", transform) != null) return;
        Material sand = MakeMaterial(new Color(0.55f, 0.49f, 0.34f));
        Material wood = MakeMaterial(new Color(0.29f, 0.20f, 0.13f));
        Material canvas = MakeMaterial(new Color(0.38f, 0.43f, 0.31f));
        Material steel = MakeMaterial(new Color(0.19f, 0.22f, 0.20f));
        Material blue = MakeMaterial(new Color(0.18f, 0.38f, 0.72f));
        Material pale = MakeMaterial(new Color(0.8f, 0.78f, 0.65f));

        // The root remains the existing 1.4 x 1.4 HQ marker and retains its collider.
        Part("Command platform", new Vector3(0f, -0.42f, 0f), new Vector3(0.92f, 0.16f, 0.92f), wood);
        Part("Command bunker", new Vector3(0f, -0.08f, -0.08f), new Vector3(0.68f, 0.58f, 0.63f), canvas);
        Part("Bunker roof", new Vector3(0f, 0.25f, -0.08f), new Vector3(0.8f, 0.12f, 0.75f), wood);
        Part("Entrance", new Vector3(0f, -0.17f, 0.25f), new Vector3(0.25f, 0.38f, 0.04f), steel);
        for (int i = -1; i <= 1; i++)
        {
            Part("Front sandbag", new Vector3(i * 0.27f, -0.28f, 0.37f), new Vector3(0.25f, 0.2f, 0.18f), sand);
            Part("Back sandbag", new Vector3(i * 0.27f, -0.28f, -0.40f), new Vector3(0.25f, 0.2f, 0.16f), sand);
        }
        Part("Radio mast", new Vector3(-0.30f, 0.65f, -0.3f), new Vector3(0.04f, 0.95f, 0.04f), steel);
        Part("Radio crossbar", new Vector3(-0.30f, 1.02f, -0.3f), new Vector3(0.23f, 0.035f, 0.035f), steel);
        Part("HQ flag pole", new Vector3(0.30f, 0.59f, -0.3f), new Vector3(0.035f, 0.8f, 0.035f), wood);
        Part("HQ blue flag", new Vector3(0.20f, 0.86f, -0.3f), new Vector3(0.22f, 0.19f, 0.025f), blue);
        Part("Command marking", new Vector3(0f, 0.21f, 0.305f), new Vector3(0.22f, 0.10f, 0.025f), pale);
    }

    private Material MakeMaterial(Color color)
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
