using UnityEngine;

public class GrenadeProjectile : MonoBehaviour
{
    private Vector3 start;
    private Vector3 destination;
    private float damage;
    private float radius;
    private float duration;
    private float elapsed;

    public static void Launch(Vector3 origin, Vector3 target, float damage, float radius, float travelTime)
    {
        GameObject grenade = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        grenade.name = "Grenade Projectile";
        grenade.transform.position = origin;
        grenade.transform.localScale = Vector3.one * 0.25f;
        grenade.GetComponent<Renderer>().material.color = new Color(0.2f, 0.25f, 0.1f);
        Object.Destroy(grenade.GetComponent<Collider>());
        GrenadeProjectile projectile = grenade.AddComponent<GrenadeProjectile>();
        projectile.start = origin;
        projectile.destination = new Vector3(target.x, 0.1f, target.z);
        projectile.damage = damage;
        projectile.radius = radius;
        projectile.duration = Mathf.Max(0.01f, travelTime);
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
        {
            Destroy(gameObject);
            return;
        }
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        transform.position = Vector3.Lerp(start, destination, t) + Vector3.up * (4f * t * (1f - t) * 2f);
        if (t < 1f) return;

        Explode();
    }

    private void Explode()
    {
        foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            Vector3 offset = enemy.transform.position - destination;
            offset.y = 0f;
            if (offset.sqrMagnitude <= radius * radius)
                enemy.TakeDamage(damage);
        }
        GameObject blast = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        blast.name = "Grenade Explosion";
        blast.transform.position = destination;
        blast.transform.localScale = new Vector3(radius * 2f, 0.15f, radius * 2f);
        blast.GetComponent<Renderer>().material.color = new Color(1f, 0.45f, 0.05f);
        Destroy(blast.GetComponent<Collider>());
        Destroy(blast, 0.25f);
        Destroy(gameObject);
    }
}
