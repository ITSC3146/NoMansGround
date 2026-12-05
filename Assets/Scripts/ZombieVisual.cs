using UnityEngine;

// A simple battlefield-readable silhouette; movement and collision stay on the original enemy.
public class ZombieVisual : MonoBehaviour
{
    private static Material uniform, trousers, skin, boots, helmet, straps;
    private Transform leftLeg, rightLeg, leftArm, rightArm;
    private Vector3 lastPosition;
    private float step;

    private void Awake()
    {
        Renderer original = GetComponent<Renderer>();
        if (original != null) original.enabled = false;
        GameObject prefabVisual = VisualPrefabLibrary.InstantiateVisual("Zombie", transform);
        if (prefabVisual != null)
        {
            leftLeg = prefabVisual.transform.Find("Left leg");
            rightLeg = prefabVisual.transform.Find("Right leg");
            leftArm = prefabVisual.transform.Find("Left arm");
            rightArm = prefabVisual.transform.Find("Right arm");
            lastPosition = transform.position;
            if (leftLeg == null || rightLeg == null || leftArm == null || rightArm == null)
                Debug.LogWarning("Zombie prefab is missing one or more limb pivots.", this);
            return;
        }
        EnsureMaterials();

        Piece("Tattered coat", transform, new Vector3(0f, 0.02f, 0f), new Vector3(0.48f, 0.62f, 0.27f), uniform);
        Piece("Webbing belt", transform, new Vector3(0f, -0.20f, 0f), new Vector3(0.50f, 0.075f, 0.29f), straps);
        Piece("Head", transform, new Vector3(0f, 0.49f, 0.01f), new Vector3(0.29f, 0.31f, 0.25f), skin);
        Piece("Helmet brim", transform, new Vector3(0f, 0.68f, 0.01f), new Vector3(0.38f, 0.065f, 0.34f), helmet);
        Piece("Helmet crown", transform, new Vector3(0f, 0.74f, 0.01f), new Vector3(0.27f, 0.08f, 0.25f), helmet);
        Piece("Left eye", transform, new Vector3(-0.075f, 0.52f, 0.145f), new Vector3(0.055f, 0.035f, 0.018f), straps);
        Piece("Right eye", transform, new Vector3(0.075f, 0.52f, 0.145f), new Vector3(0.055f, 0.035f, 0.018f), straps);

        leftLeg = Limb("Left leg", new Vector3(-0.13f, -0.30f, 0f), new Vector3(0f, -0.25f, 0f), new Vector3(0.18f, 0.50f, 0.20f), trousers);
        rightLeg = Limb("Right leg", new Vector3(0.13f, -0.30f, 0f), new Vector3(0f, -0.25f, 0f), new Vector3(0.18f, 0.50f, 0.20f), trousers);
        Piece("Left boot", leftLeg, new Vector3(0f, -0.48f, 0.06f), new Vector3(0.19f, 0.12f, 0.32f), boots);
        Piece("Right boot", rightLeg, new Vector3(0f, -0.48f, 0.06f), new Vector3(0.19f, 0.12f, 0.32f), boots);
        leftArm = Limb("Left arm", new Vector3(-0.31f, 0.22f, 0.03f), new Vector3(0f, -0.18f, 0.10f), new Vector3(0.16f, 0.43f, 0.17f), uniform);
        rightArm = Limb("Right arm", new Vector3(0.31f, 0.22f, 0.03f), new Vector3(0f, -0.18f, 0.10f), new Vector3(0.16f, 0.43f, 0.17f), uniform);
        Piece("Left hand", leftArm, new Vector3(0f, -0.40f, 0.12f), new Vector3(0.14f, 0.14f, 0.14f), skin);
        Piece("Right hand", rightArm, new Vector3(0f, -0.40f, 0.12f), new Vector3(0.14f, 0.14f, 0.14f), skin);
        lastPosition = transform.position;
    }

    private void LateUpdate()
    {
        if (leftLeg == null || rightLeg == null || leftArm == null || rightArm == null) return;
        float moved = Vector3.Distance(transform.position, lastPosition);
        lastPosition = transform.position;
        if (moved > 0.0001f) step += moved * 8f;
        float swing = moved > 0.0001f ? Mathf.Sin(step) * 24f : 0f;
        leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
        leftArm.localRotation = Quaternion.Euler(-35f - swing * 0.5f, 0f, 8f);
        rightArm.localRotation = Quaternion.Euler(-35f + swing * 0.5f, 0f, -8f);
    }

    private Transform Limb(string name, Vector3 origin, Vector3 position, Vector3 scale, Material material)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(transform, false);
        pivot.transform.localPosition = origin;
        Piece(name + " mesh", pivot.transform, position, scale, material);
        return pivot.transform;
    }

    private static void Piece(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) { collider.enabled = false; Destroy(collider); }
    }

    private static void EnsureMaterials()
    {
        if (uniform != null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        uniform = NewMaterial(shader, new Color(0.32f, 0.37f, 0.24f));
        trousers = NewMaterial(shader, new Color(0.25f, 0.29f, 0.20f));
        skin = NewMaterial(shader, new Color(0.46f, 0.58f, 0.36f));
        boots = NewMaterial(shader, new Color(0.15f, 0.13f, 0.10f));
        helmet = NewMaterial(shader, new Color(0.22f, 0.25f, 0.19f));
        straps = NewMaterial(shader, new Color(0.18f, 0.15f, 0.10f));
    }

    private static Material NewMaterial(Shader shader, Color color) => new Material(shader) { color = color };
}
