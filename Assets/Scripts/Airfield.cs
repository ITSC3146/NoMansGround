using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Airfield : MonoBehaviour
{
    public int Number { get; private set; }
    public string CustomName { get; set; } = "";
    public string DisplayName => string.IsNullOrWhiteSpace(CustomName) ? $"Airfield {Number}" : $"Airfield {Number}: {CustomName}";
    public void SetNumber(int number) { Number = number; gameObject.name = $"Airfield {number}"; }

    private void OnGUI()
    {
        if (Camera.main == null || Number == 0) return;
        Vector3 screen = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.25f);
        if (screen.z <= 0f) return;
        GUIStyle style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(screen.x - 125f, Screen.height - screen.y - 24f, 250f, 22f), DisplayName, style);
    }
    public float launchRange = 18f;
    public float flightSpeed = 4f;
    public float flightAltitude = 4f;
    public float gunRange = 4.5f;
    public float gunDamage = 8f;
    public float gunShotsPerSecond = 1.5f;
    public float bombDamage = 25f;
    public float bombRadius = 3f;
    public float refuelTime = 5f;
    public float launchInterval = 2f;
    private float nextLaunchAt;
    private class PlaneSlot { public bool flying; public float readyAt; }
    private readonly List<PlaneSlot> fleet = new List<PlaneSlot> { new PlaneSlot() };
    private readonly List<GameObject> activePlanes = new List<GameObject>();
    public int FleetSize => fleet.Count;
    public bool ClusterBomb { get; private set; }
    public bool MachineGun { get; private set; }
    public bool ExpertMechanics { get; private set; }

    public bool BuyPlane() { if (fleet.Count >= 4 || !GameManager.Instance.TrySpend(200)) return false; fleet.Add(new PlaneSlot()); return true; }
    public bool BuyClusterBomb() { if (ClusterBomb || !GameManager.Instance.TrySpend(500)) return false; ClusterBomb = true; return true; }
    public bool BuyMachineGun() { if (MachineGun || !GameManager.Instance.TrySpend(1000)) return false; MachineGun = true; return true; }
    public bool BuyMechanics() { if (ExpertMechanics || !GameManager.Instance.TrySpend(1000)) return false; ExpertMechanics = true; return true; }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver || Time.time < nextLaunchAt) return;
        EnemyHealth target = FindEnemy(transform.position, launchRange);
        if (target == null) return;
        foreach (PlaneSlot slot in fleet)
        {
            if (slot.flying || Time.time < slot.readyAt) continue;
            nextLaunchAt = Time.time + Mathf.Max(0f, launchInterval);
            StartCoroutine(FlySortie(target, slot));
            break;
        }
    }

    private IEnumerator FlySortie(EnemyHealth target, PlaneSlot slot)
    {
        slot.flying = true;
        GameObject plane = CreatePlane();
        Vector3 basePosition = transform.position + Vector3.up * flightAltitude;
        plane.transform.position = basePosition;
        Vector3 destination = target.transform.position;
        destination.y = flightAltitude;
        float nextShot = 0f;
        float spin = 0f;

        while (plane != null && GameManager.Instance != null && !GameManager.Instance.IsGameOver && Vector3.Distance(plane.transform.position, destination) > 0.1f)
        {
            if (target != null && target.CurrentHealth > 0f)
            {
                destination = target.transform.position;
                destination.y = flightAltitude;
            }
            MovePlane(plane, destination);
            FireGun(plane, ref nextShot, ref spin);
            yield return null;
        }

        if (plane != null && GameManager.Instance != null && !GameManager.Instance.IsGameOver)
        {
            if (ClusterBomb)
            {
                GrenadeProjectile.Launch(plane.transform.position, destination + new Vector3(0f, 0f, 1.5f), bombDamage, bombRadius, 1f);
                GrenadeProjectile.Launch(plane.transform.position, destination + new Vector3(-1.3f, 0f, -0.75f), bombDamage, bombRadius, 1f);
                GrenadeProjectile.Launch(plane.transform.position, destination + new Vector3(1.3f, 0f, -0.75f), bombDamage, bombRadius, 1f);
            }
            else GrenadeProjectile.Launch(plane.transform.position, destination, bombDamage, bombRadius, 1f);
            Vector3 returnStart = plane.transform.position;
            Vector3 outbound = returnStart - basePosition;
            outbound.y = 0f;
            Vector3 side = outbound.sqrMagnitude > 0.01f ? Vector3.Cross(Vector3.up, outbound.normalized) : Vector3.right;
            Vector3 control = (returnStart + basePosition) * 0.5f + side * Mathf.Max(4f, outbound.magnitude * 0.6f);
            float curveLength = Vector3.Distance(returnStart, control) + Vector3.Distance(control, basePosition);
            float elapsed = 0f;
            float duration = Mathf.Max(0.01f, curveLength / Mathf.Max(0.01f, flightSpeed));
            while (plane != null && GameManager.Instance != null && !GameManager.Instance.IsGameOver && elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                Vector3 next = (1f - t) * (1f - t) * returnStart + 2f * (1f - t) * t * control + t * t * basePosition;
                Vector3 direction = next - plane.transform.position;
                if (direction.sqrMagnitude > 0.001f) plane.transform.rotation = Quaternion.LookRotation(direction);
                plane.transform.position = next;
                FireGun(plane, ref nextShot, ref spin);
                yield return null;
            }
        }
        if (plane != null)
        {
            activePlanes.Remove(plane);
            Destroy(plane);
        }
        slot.readyAt = Time.time + Mathf.Max(0f, refuelTime - (ExpertMechanics ? 2f : 0f));
        slot.flying = false;
    }

    private void MovePlane(GameObject plane, Vector3 destination)
    {
        Vector3 direction = destination - plane.transform.position;
        if (direction.sqrMagnitude > 0.001f) plane.transform.rotation = Quaternion.LookRotation(direction);
        plane.transform.position = Vector3.MoveTowards(plane.transform.position, destination, flightSpeed * Time.deltaTime);
    }

    private void FireGun(GameObject plane, ref float nextShot, ref float spin)
    {
        EnemyHealth enemy = FindEnemy(plane.transform.position, gunRange);
        if (MachineGun) spin = Mathf.MoveTowards(spin, enemy != null ? 1f : 0f, Time.deltaTime / (enemy != null ? 2f : 1f));
        if (Time.time < nextShot) return;
        if (enemy == null) return;
        nextShot = Time.time + 1f / (MachineGun ? Mathf.Lerp(1f, 5f, spin) : Mathf.Max(0.01f, gunShotsPerSecond));
        Vector3 hitPosition = enemy.transform.position;
        enemy.TakeDamage(MachineGun ? 4f : gunDamage);
        StartCoroutine(ShowTracer(plane.transform.position, hitPosition));
    }

    private IEnumerator ShowTracer(Vector3 origin, Vector3 target)
    {
        GameObject tracer = new GameObject("Aircraft Tracer");
        tracer.transform.SetParent(transform, true);
        LineRenderer line = tracer.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, origin);
        line.SetPosition(1, target);
        line.startWidth = 0.06f;
        line.endWidth = 0.02f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = Color.yellow;
        line.endColor = Color.white;
        yield return new WaitForSeconds(0.1f);
        if (line != null) Destroy(line.material);
        if (tracer != null) Destroy(tracer);
    }

    private static EnemyHealth FindEnemy(Vector3 position, float radius)
    {
        EnemyHealth nearest = null;
        float best = radius * radius;
        foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (enemy.CurrentHealth <= 0f) continue;
            Vector3 offset = enemy.transform.position - position;
            offset.y = 0f;
            float distance = offset.sqrMagnitude;
            if (distance <= best) { best = distance; nearest = enemy; }
        }
        return nearest;
    }

    private GameObject CreatePlane()
    {
        GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plane.name = "Airfield Plane";
        plane.transform.localScale = new Vector3(0.35f, 0.2f, 1.2f);
        activePlanes.Add(plane);
        plane.GetComponent<Renderer>().material.color = new Color(0.3f, 0.38f, 0.25f);
        Destroy(plane.GetComponent<Collider>());
        GameObject wings = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wings.name = "Wings";
        wings.transform.SetParent(plane.transform, false);
        wings.transform.localScale = new Vector3(5f, 0.6f, 0.35f);
        wings.GetComponent<Renderer>().material.color = new Color(0.3f, 0.38f, 0.25f);
        Destroy(wings.GetComponent<Collider>());
        return plane;
    }

    private void OnDestroy()
    {
        foreach (GameObject plane in activePlanes)
            if (plane != null) Destroy(plane);
        activePlanes.Clear();
    }
}
