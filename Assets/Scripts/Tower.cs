using System.Collections;
using UnityEngine;

public enum TowerType { Rifle, Sniper, Barricade }

public class Tower : MonoBehaviour
{
    public TowerType towerType = TowerType.Rifle;
    public float range = 4.5f;
    public float damage = 8f;
    public float shotsPerSecond = 1.5f;
    private float nextShot;

    public void Configure(TowerType type)
    {
        towerType = type;
        if (type == TowerType.Sniper)
        {
            gameObject.name = "Sniper Nest";
            range = 8f;
            damage = 28f;
            shotsPerSecond = 0.55f;
        }
        else
        {
            gameObject.name = "Rifle Tower";
            range = 4.5f;
            damage = 8f;
            shotsPerSecond = 1.5f;
        }
        BuildVisual();
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver || Time.time < nextShot)
            return;

        EnemyHealth target = FindTarget();
        if (target == null)
            return;

        nextShot = Time.time + 1f / shotsPerSecond;
        target.TakeDamage(damage);
        StartCoroutine(ShowTracer(target.transform.position + Vector3.up * 0.65f));
    }

    private EnemyHealth FindTarget()
    {
        EnemyHealth best = null;
        float bestDistance = float.MaxValue;
        foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            float distance = Vector3.SqrMagnitude(enemy.transform.position - transform.position);
            bool betterTarget = towerType == TowerType.Sniper
                ? best == null || enemy.CurrentHealth > best.CurrentHealth
                : distance < bestDistance;
            if (distance <= range * range && betterTarget)
            {
                best = enemy;
                bestDistance = distance;
            }
        }
        return best;
    }

    private void BuildVisual()
    {
        Renderer baseRenderer = GetComponent<Renderer>();
        if (baseRenderer != null)
            baseRenderer.material.color = towerType == TowerType.Sniper
                ? new Color(0.18f, 0.32f, 0.52f)
                : new Color(0.38f, 0.34f, 0.24f);

        GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barrel.name = "Gun Barrel";
        barrel.transform.SetParent(transform);
        barrel.transform.localPosition = new Vector3(0f, 0.55f, towerType == TowerType.Sniper ? 0.75f : 0.45f);
        barrel.transform.localScale = new Vector3(0.14f, 0.14f, towerType == TowerType.Sniper ? 1.5f : 0.85f);
        barrel.GetComponent<Renderer>().material.color = Color.black;
        Destroy(barrel.GetComponent<Collider>());
    }

    private IEnumerator ShowTracer(Vector3 target)
    {
        GameObject tracer = new GameObject("Shot Tracer");
        LineRenderer line = tracer.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, transform.position + Vector3.up * 0.65f);
        line.SetPosition(1, target);
        line.startWidth = 0.045f;
        line.endWidth = 0.018f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = towerType == TowerType.Sniper ? Color.cyan : Color.yellow;
        line.endColor = Color.white;
        yield return new WaitForSeconds(0.07f);
        Destroy(tracer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.75f, 0f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
