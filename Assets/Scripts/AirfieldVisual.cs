using System.Collections.Generic;
using UnityEngine;

// Prototype geometry is visual-only; the existing airfield owns flight and collision behavior.
public class AirfieldVisual : MonoBehaviour
{
    private readonly List<Material> materials = new List<Material>();
    private Transform propeller;

    public void BuildRunway()
    {
        Renderer original = GetComponent<Renderer>();
        if (original != null) original.enabled = false;
        if (VisualPrefabLibrary.InstantiateVisual("Airfield", transform) != null) return;
        Material earth = MakeMaterial(new Color(0.32f, 0.28f, 0.20f));
        Material wood = MakeMaterial(new Color(0.40f, 0.29f, 0.17f));
        Material canvas = MakeMaterial(new Color(0.46f, 0.47f, 0.32f));
        Material pale = MakeMaterial(new Color(0.75f, 0.71f, 0.54f));

        // The parent is scaled to one cell wide and five cells long.
        Part("Packed earth strip", transform, new Vector3(0f, 0.025f, 0f), new Vector3(0.96f, 0.05f, 0.96f), earth);
        for (int i = -4; i <= 4; i++)
            Part("Runway board", transform, new Vector3(0f, 0.06f, i * 0.10f), new Vector3(0.78f, 0.035f, 0.035f), wood);
        for (int side = -1; side <= 1; side += 2)
            for (int i = -2; i <= 2; i++)
                Part("Runway marker", transform, new Vector3(side * 0.43f, 0.075f, i * 0.19f), new Vector3(0.045f, 0.08f, 0.035f), pale);
        Part("Field shelter", transform, new Vector3(-0.29f, 0.20f, -0.39f), new Vector3(0.28f, 0.3f, 0.16f), canvas);
        Part("Shelter roof", transform, new Vector3(-0.29f, 0.37f, -0.39f), new Vector3(0.32f, 0.06f, 0.19f), wood);
        Part("Supply crate", transform, new Vector3(0.29f, 0.13f, -0.4f), new Vector3(0.16f, 0.18f, 0.06f), wood);
    }

    public void BuildAircraft()
    {
        GameObject prefabVisual = VisualPrefabLibrary.InstantiateVisual("Aircraft", transform);
        if (prefabVisual != null)
        {
            propeller = prefabVisual.transform.Find("Propeller pivot");
            if (propeller == null) Debug.LogWarning("Aircraft prefab is missing its Propeller pivot.", this);
            return;
        }
        Material fabric = MakeMaterial(new Color(0.48f, 0.47f, 0.32f));
        Material dark = MakeMaterial(new Color(0.22f, 0.25f, 0.19f));
        Material wood = MakeMaterial(new Color(0.36f, 0.23f, 0.13f));
        Material pale = MakeMaterial(new Color(0.75f, 0.71f, 0.54f));
        Part("Fuselage", transform, Vector3.zero, new Vector3(0.28f, 0.24f, 1.25f), fabric);
        Part("Engine cowling", transform, new Vector3(0f, 0f, 0.53f), new Vector3(0.31f, 0.27f, 0.22f), dark);
        Part("Lower wing", transform, new Vector3(0f, -0.06f, 0.08f), new Vector3(1.7f, 0.07f, 0.38f), fabric);
        Part("Upper wing", transform, new Vector3(0f, 0.27f, 0.04f), new Vector3(1.8f, 0.07f, 0.4f), fabric);
        for (int side = -1; side <= 1; side += 2)
        {
            Part("Wing strut", transform, new Vector3(side * 0.6f, 0.1f, 0.03f), new Vector3(0.04f, 0.32f, 0.04f), wood);
            Part("Wing marking", transform, new Vector3(side * 0.66f, 0.315f, 0.04f), new Vector3(0.17f, 0.012f, 0.17f), pale);
        }
        Part("Tailplane", transform, new Vector3(0f, 0.08f, -0.52f), new Vector3(0.66f, 0.06f, 0.27f), fabric);
        Part("Tail fin", transform, new Vector3(0f, 0.24f, -0.5f), new Vector3(0.06f, 0.3f, 0.2f), dark);
        Part("Cockpit", transform, new Vector3(0f, 0.16f, -0.16f), new Vector3(0.17f, 0.08f, 0.23f), dark);
        GameObject spinner = new GameObject("Propeller pivot");
        spinner.transform.SetParent(transform, false);
        spinner.transform.localPosition = new Vector3(0f, 0f, 0.67f);
        propeller = spinner.transform;
        Part("Propeller", propeller, Vector3.zero, new Vector3(0.65f, 0.055f, 0.035f), wood);
        Part("Propeller hub", propeller, Vector3.zero, new Vector3(0.1f, 0.1f, 0.07f), dark);
    }

    private void Update()
    {
        if (propeller != null) propeller.Rotate(0f, 0f, 900f * Time.deltaTime, Space.Self);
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
