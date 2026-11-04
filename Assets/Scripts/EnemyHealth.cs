using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 20f;
    public int reward = 10;
    public float CurrentHealth { get; private set; }

    private void Awake() => CurrentHealth = maxHealth;

    public void Configure(float health, int killReward)
    {
        maxHealth = health;
        reward = killReward;
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth <= 0f)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.AddMoney(reward);
            Destroy(gameObject);
        }
    }

    private void OnGUI()
    {
        if (Camera.main == null || CurrentHealth <= 0f) return;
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
