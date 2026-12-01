using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 20f;
    public int reward = 10;
    public float CurrentHealth { get; private set; }
    private float burnUntil;
    private float burnDamagePerSecond;
    private GameObject burnIndicator;
    private float markUntil;
    private GameObject markIndicator;

    private void Awake() => CurrentHealth = maxHealth;

    public void Configure(float health, int killReward)
    {
        maxHealth = health;
        reward = killReward;
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (CurrentHealth <= 0f) return;
        CurrentHealth -= damage * (Time.time < markUntil ? 1.25f : 1f);
        if (CurrentHealth <= 0f)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.AddMoney(reward);
            Destroy(gameObject);
        }
    }

    public void ApplyMark(float duration)
    {
        markUntil = Time.time + duration;
        if (markIndicator != null) return;
        markIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
        markIndicator.name = "Searchlight Mark";
        markIndicator.transform.SetParent(transform, false);
        markIndicator.transform.localPosition = new Vector3(0.45f, 1.35f, 0f);
        markIndicator.transform.localScale = Vector3.one * 0.25f;
        markIndicator.GetComponent<Renderer>().material.color = Color.yellow;
        Destroy(markIndicator.GetComponent<Collider>());
    }

    public void ApplyBurn(float damagePerSecond, float duration)
    {
        burnDamagePerSecond = Mathf.Max(burnDamagePerSecond, damagePerSecond);
        burnUntil = Time.time + duration;
        if (burnIndicator == null)
        {
            burnIndicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            burnIndicator.name = "Burn Indicator";
            burnIndicator.transform.SetParent(transform, false);
            burnIndicator.transform.localPosition = new Vector3(0f, 1.35f, 0f);
            burnIndicator.transform.localScale = new Vector3(0.32f, 0.5f, 0.32f);
            burnIndicator.GetComponent<Renderer>().material.color = new Color(1f, 0.32f, 0.02f);
            Destroy(burnIndicator.GetComponent<Collider>());
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver) return;
        if (Time.time >= markUntil && markIndicator != null) Destroy(markIndicator);
        if (Time.time < burnUntil)
            TakeDamage(burnDamagePerSecond * Mathf.Min(Time.deltaTime, burnUntil - (Time.time - Time.deltaTime)));
        else
        {
            burnDamagePerSecond = 0f;
            if (burnIndicator != null) Destroy(burnIndicator);
        }
    }

    private void OnGUI()
    {
        if (Camera.main == null || CurrentHealth <= 0f || CurrentHealth >= maxHealth) return;
        Vector3 screen = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.15f);
        if (screen.z <= 0f) return;

        const float width = 38f;
        const float height = 6f;
        float x = screen.x - width / 2f;
        float y = Screen.height - screen.y;
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(x - 1f, y - 1f, width + 2f, height + 2f), Texture2D.whiteTexture);
        GUI.color = Color.Lerp(Color.red, Color.green, CurrentHealth / maxHealth);
        GUI.DrawTexture(new Rect(x, y, width * Mathf.Clamp01(CurrentHealth / maxHealth), height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
