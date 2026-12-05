using System.Collections.Generic;
using UnityEngine;

// Prototype geometry for the two placeable field defenses. No colliders are added to gameplay.
public class FieldDefenseVisual : MonoBehaviour
{
    private readonly List<Material> materials = new List<Material>();

    public void BuildBarricade()
    {
        if (VisualPrefabLibrary.InstantiateVisual("Barricade", transform) != null) return;
        Material wood = MaterialFor(new Color(0.28f, 0.17f, 0.09f));
        Material lightWood = MaterialFor(new Color(0.42f, 0.29f, 0.16f));
        Material metal = MaterialFor(new Color(0.18f, 0.19f, 0.17f));
        for (int side = -1; side <= 1; side += 2)
        {
            Piece("Upright stake", new Vector3(side * 0.34f, 0.36f, 0), new Vector3(0.12f, 0.72f, 0.13f), Quaternion.Euler(0, 0, side * -6f), wood);
            Piece("Rear brace", new Vector3(side * 0.3f, 0.20f, -0.19f), new Vector3(0.10f, 0.55f, 0.10f), Quaternion.Euler(-35f, 0, side * -5f), wood);
        }
        for (int i = 0; i < 3; i++)
        {
            Piece("Rough plank", new Vector3(0, 0.20f + i * 0.19f, 0.06f), new Vector3(0.9f, 0.15f, 0.11f), Quaternion.Euler(0, 0, i == 1 ? 3f : -2f), i == 1 ? lightWood : wood);
            for (int side = -1; side <= 1; side += 2)
                Piece("Iron nail", new Vector3(side * 0.31f, 0.20f + i * 0.19f, 0.12f), new Vector3(0.035f, 0.035f, 0.015f), Quaternion.identity, metal);
        }
    }

    public void BuildWire()
    {
        if (VisualPrefabLibrary.InstantiateVisual("BarbedWire", transform) != null) return;
        Material wood = MaterialFor(new Color(0.30f, 0.20f, 0.12f));
        Material metal = MaterialFor(new Color(0.26f, 0.28f, 0.26f));
        for (int side = -1; side <= 1; side += 2)
        {
            Piece("Wire stake", new Vector3(side * 0.38f, 0.28f, 0), new Vector3(0.09f, 0.56f, 0.09f), Quaternion.Euler(0, 0, side * -5f), wood);
        }
        for (int row = 0; row < 3; row++)
        {
            float height = 0.14f + row * 0.15f;
            Piece("Wire strand", new Vector3(0, height, 0), new Vector3(0.82f, 0.025f, 0.025f), Quaternion.identity, metal);
            for (int i = -1; i <= 1; i++)
            {
                float x = i * 0.22f + (row % 2 == 0 ? 0f : 0.08f);
                Piece("Wire barb", new Vector3(x, height, 0), new Vector3(0.11f, 0.018f, 0.018f), Quaternion.Euler(0, 0, 55f), metal);
                Piece("Wire barb", new Vector3(x, height, 0), new Vector3(0.11f, 0.018f, 0.018f), Quaternion.Euler(0, 0, -55f), metal);
            }
        }
    }

    private Material MaterialFor(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material material = new Material(shader) { color = color };
        materials.Add(material);
        return material;
    }

    private void Piece(string name, Vector3 position, Vector3 scale, Quaternion rotation, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(transform, false);
        part.transform.localPosition = position;
        part.transform.localRotation = rotation;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
    }

    private void OnDestroy()
    {
        foreach (Material material in materials) if (material != null) Destroy(material);
    }
}
