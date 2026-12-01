using UnityEngine;

public class StructureHealth : MonoBehaviour
{
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }
    public bool Repairable { get; private set; }
    public TowerType Type { get; private set; }
    public Vector2Int FootprintSize { get; private set; }
    private int purchaseCost;
    private bool usedInWave;
    private NewGridSystem grid;
    private Vector2Int cell;
    private TankUnit tank;

    public void Initialize(NewGridSystem owner, Vector2Int occupiedCell, float maxHealth, bool repairable, TowerType type, Vector2Int footprintSize, int cost, bool builtDuringWave)
    {
        grid = owner;
        cell = occupiedCell;
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;
        Repairable = repairable;
        Type = type;
        FootprintSize = footprintSize;
        purchaseCost = cost;
        usedInWave = builtDuringWave;
    }

    public void MarkWaveSurvived() => usedInWave = true;

    public int RemovalRefund => Mathf.FloorToInt(purchaseCost * (usedInWave ? 0.6f : 1f) * Mathf.Clamp01(CurrentHealth / MaxHealth));

    public void RemoveByPlayer()
    {
        if (CurrentHealth <= 0f) return;
        if (tank != null) { GameManager.Instance.ShowHint("Use Recall in the armory menu to return a tank."); return; }
        int refund = RemovalRefund;
        grid.RemoveStructure(cell, this);
        CurrentHealth = 0f;
        GameManager.Instance.Refund(refund);
        GameManager.Instance.ShowHint($"Removed structure. Refunded {refund} supplies.");
        Destroy(gameObject);
    }

    public void TakeDamage(float damage)
    {
        if (CurrentHealth <= 0f) return;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - Mathf.Max(0f, damage));
        if (CurrentHealth <= 0f)
        {
            if (tank != null) { tank.DestroyedInBattle(); return; }
            grid.RemoveStructure(cell, this);
            Destroy(gameObject);
        }
    }

    public void InitializeTank(NewGridSystem owner, Vector2Int location, TankUnit tankUnit, float health)
    {
        grid = owner; cell = location; tank = tankUnit;
        MaxHealth = tankUnit.MaxHealth; CurrentHealth = health; Repairable = false; Type = TowerType.Tank; FootprintSize = Vector2Int.one;
    }

    public void Repair(float amount)
    {
        if (Repairable && CurrentHealth > 0f)
            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + Mathf.Max(0f, amount));
    }

    private void OnGUI()
    {
        if (tank != null || Camera.main == null || CurrentHealth <= 0f || CurrentHealth >= MaxHealth) return;
        Vector3 point = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.2f);
        if (point.z <= 0f) return;
        float fraction = CurrentHealth / MaxHealth;
        Color previous = GUI.color;
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(point.x - 20f, Screen.height - point.y - 1f, 40f, 8f), Texture2D.whiteTexture);
        GUI.color = Color.Lerp(Color.red, Color.green, fraction);
        GUI.DrawTexture(new Rect(point.x - 19f, Screen.height - point.y, 38f * fraction, 6f), Texture2D.whiteTexture);
        GUI.color = previous;
    }
}
