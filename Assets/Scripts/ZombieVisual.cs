using UnityEngine;

public class ZombieVisual : MonoBehaviour
{
    private Transform leftLeg, rightLeg, leftArm, rightArm;
    private Vector3 lastPosition;
    private float step;
    private void Awake()
    {
        Renderer original = GetComponent<Renderer>();
        if (original != null) original.enabled = false;
        GameObject visual = VisualPrefabLibrary.InstantiateVisual("Zombie", transform);
        if (visual == null) return;
        leftLeg = visual.transform.Find("Left leg");
        rightLeg = visual.transform.Find("Right leg");
        leftArm = visual.transform.Find("Left arm");
        rightArm = visual.transform.Find("Right arm");
        lastPosition = transform.position;
        if (leftLeg == null || rightLeg == null || leftArm == null || rightArm == null)
            Debug.LogWarning("Zombie prefab is missing one or more limb pivots.", this);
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
}
