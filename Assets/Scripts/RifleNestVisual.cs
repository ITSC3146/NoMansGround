using System.Collections.Generic;
using UnityEngine;

// Small, grid-sized prototype model. The root retains its original collider and gameplay scripts.
public class RifleNestVisual : MonoBehaviour
{
    private readonly List<Material> materials = new List<Material>();
    private Transform riflePivot;
    public Vector3 MuzzlePosition => riflePivot != null ? riflePivot.TransformPoint(0.1f, 0.22f, 0.48f) : transform.position + Vector3.up * 0.65f;

    private void Awake()
    {
        Renderer original = GetComponent<Renderer>();
        if (original != null) original.enabled = false;

        GameObject prefabVisual = VisualPrefabLibrary.InstantiateVisual("Rifle", transform);
        if (prefabVisual != null)
        {
            riflePivot = prefabVisual.transform.Find("Rifle and soldier");
            if (riflePivot == null) Debug.LogWarning("Rifle prefab is missing its Rifle and soldier pivot.", this);
            return;
        }

        Material sand = MakeMaterial(new Color(0.53f, 0.47f, 0.32f));
        Material sandLight = MakeMaterial(new Color(0.64f, 0.57f, 0.39f));
        Material wood = MakeMaterial(new Color(0.29f, 0.19f, 0.11f));
        Material steel = MakeMaterial(new Color(0.14f, 0.16f, 0.14f));
        Material uniform = MakeMaterial(new Color(0.32f, 0.35f, 0.22f));
        Material skin = MakeMaterial(new Color(0.67f, 0.52f, 0.38f));

        Piece("Duckboard", PrimitiveType.Cube, transform, new Vector3(0, 0.06f, 0), new Vector3(0.84f, 0.12f, 0.8f), wood);
        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 0.28f;
            Piece("Front sandbag", PrimitiveType.Cube, transform, new Vector3(x, 0.16f, 0.34f), new Vector3(0.27f, 0.19f, 0.21f), i == 1 ? sandLight : sand);
            Piece("Upper sandbag", PrimitiveType.Cube, transform, new Vector3(x, 0.34f, 0.34f), new Vector3(0.27f, 0.17f, 0.21f), i == 1 ? sand : sandLight);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 2; i++)
                Piece("Side sandbag", PrimitiveType.Cube, transform, new Vector3(side * 0.35f, 0.16f, -0.1f + i * 0.25f), new Vector3(0.2f, 0.19f, 0.24f), sand);
        }

        GameObject pivot = new GameObject("Rifle and soldier");
        pivot.transform.SetParent(transform, false);
        pivot.transform.localPosition = new Vector3(0f, 0.35f, -0.05f);
        riflePivot = pivot.transform;
        Piece("Soldier torso", PrimitiveType.Cube, riflePivot, new Vector3(0f, 0.17f, -0.12f), new Vector3(0.25f, 0.28f, 0.18f), uniform);
        Piece("Head", PrimitiveType.Cube, riflePivot, new Vector3(0f, 0.37f, -0.1f), new Vector3(0.15f, 0.15f, 0.15f), skin);
        Piece("Helmet brim", PrimitiveType.Cube, riflePivot, new Vector3(0f, 0.45f, -0.1f), new Vector3(0.22f, 0.045f, 0.2f), steel);
        Piece("Helmet", PrimitiveType.Cube, riflePivot, new Vector3(0f, 0.49f, -0.1f), new Vector3(0.16f, 0.06f, 0.15f), uniform);
        Piece("Rifle stock", PrimitiveType.Cube, riflePivot, new Vector3(0.1f, 0.19f, 0.02f), new Vector3(0.08f, 0.09f, 0.35f), wood);
        Piece("Rifle barrel", PrimitiveType.Cube, riflePivot, new Vector3(0.1f, 0.22f, 0.3f), new Vector3(0.035f, 0.035f, 0.36f), steel);
    }

    public void AimAt(Vector3 worldPosition)
    {
        if (riflePivot == null) return;
        Vector3 direction = worldPosition - riflePivot.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
            riflePivot.rotation = Quaternion.LookRotation(direction);
    }

    private Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material material = new Material(shader) { color = color };
        materials.Add(material);
        return material;
    }

    private static void Piece(string name, PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject piece = GameObject.CreatePrimitive(type);
        piece.name = name;
        piece.transform.SetParent(parent, false);
        piece.transform.localPosition = position;
        piece.transform.localScale = scale;
        piece.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = piece.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
    }

    private void OnDestroy()
    {
        foreach (Material material in materials) if (material != null) Destroy(material);
    }
}
