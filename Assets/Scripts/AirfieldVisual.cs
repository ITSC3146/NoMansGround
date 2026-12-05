using UnityEngine;

public class AirfieldVisual : MonoBehaviour
{
    private Transform propeller;
    public void BuildRunway()
    {
        Renderer original = GetComponent<Renderer>();
        if (original != null) original.enabled = false;
        VisualPrefabLibrary.InstantiateVisual("Airfield", transform);
    }
    public void BuildAircraft()
    {
        GameObject visual = VisualPrefabLibrary.InstantiateVisual("Aircraft", transform);
        if (visual == null) return;
        propeller = visual.transform.Find("Propeller pivot");
        if (propeller == null) Debug.LogWarning("Aircraft prefab is missing its Propeller pivot.", this);
    }
    private void Update()
    {
        if (propeller != null) propeller.Rotate(0f, 0f, 900f * Time.deltaTime, Space.Self);
    }
}
