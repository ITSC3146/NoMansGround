using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Economy")]
    public int startingMoney = 150;
    public int towerCost = 25;
    public int sniperCost = 50;
    public int barricadeCost = 10;
    public int Money { get; private set; }
    public TowerType SelectedTowerType { get; private set; } = TowerType.Rifle;
    public int SelectedTowerCost => SelectedTowerType switch
    {
        TowerType.Sniper => sniperCost,
        TowerType.Barricade => barricadeCost,
        _ => towerCost
    };

    [Header("Headquarters")]
    public int startingHeadquartersHealth = 10;
    public int HeadquartersHealth { get; private set; }
    public bool IsGameOver { get; private set; }
    public int CurrentWave { get; private set; }

    private NewGridSystem gridSystem;
    private bool waveActive;
    private string endMessage;
    private string hint;
    private float hintExpiresAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (FindFirstObjectByType<GameManager>() == null)
            new GameObject("Game Manager").AddComponent<GameManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Money = startingMoney;
        HeadquartersHealth = startingHeadquartersHealth;
    }

    private IEnumerator Start()
    {
        yield return null;
        gridSystem = FindFirstObjectByType<NewGridSystem>();
        if (gridSystem == null)
        {
            endMessage = "No NewGridSystem found in this scene.";
            IsGameOver = true;
            yield break;
        }
        CreateHeadquartersMarker();
        foreach (EnemyAi oldTestEnemy in FindObjectsByType<EnemyAi>(FindObjectsSortMode.None))
            if (oldTestEnemy.GetComponent<EnemyHealth>() == null)
                Destroy(oldTestEnemy.gameObject);
    }

    public bool TrySpend(int amount)
    {
        if (IsGameOver || Money < amount) return false;
        Money -= amount;
        return true;
    }

    public void Refund(int amount) => Money += amount;
    public void AddMoney(int amount) => Money += amount;

    public void ShowHint(string message)
    {
        hint = message;
        hintExpiresAt = Time.time + 2.5f;
    }

    public void DamageHeadquarters()
    {
        if (IsGameOver) return;
        HeadquartersHealth--;
        if (HeadquartersHealth <= 0)
            EndGame("Headquarters overrun");
    }

    public void StartNextWave()
    {
        if (IsGameOver || waveActive) return;
        StartCoroutine(SpawnWave(++CurrentWave));
    }

    private IEnumerator SpawnWave(int wave)
    {
        waveActive = true;
        int count = 5 + wave * 2;
        for (int i = 0; i < count && !IsGameOver; i++)
        {
            SpawnEnemy(wave);
            yield return new WaitForSeconds(Mathf.Max(0.35f, 0.9f - wave * 0.04f));
        }
        while (!IsGameOver && FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None).Length > 0)
            yield return null;
        waveActive = false;
        if (wave >= 5 && !IsGameOver)
            EndGame("You held the line!");
    }

    private void SpawnEnemy(int wave)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Zombie";
        enemy.transform.position = gridSystem.CellToWorld(gridSystem.spawnCell) + Vector3.up;
        enemy.GetComponent<Renderer>().material.color = new Color(0.3f, 0.7f, 0.25f);
        EnemyAi ai = enemy.AddComponent<EnemyAi>();
        ai.gridSystem = gridSystem;
        ai.MaxSpeed = 2.1f + wave * 0.12f;
        EnemyHealth health = enemy.AddComponent<EnemyHealth>();
        health.Configure(18f + wave * 5f, 10 + wave * 2);
    }

    private void CreateHeadquartersMarker()
    {
        GameObject hq = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hq.name = "Headquarters";
        hq.transform.position = gridSystem.CellToWorld(gridSystem.goalCell) + Vector3.up * 0.5f;
        hq.transform.localScale = new Vector3(1.4f, 1f, 1.4f);
        hq.GetComponent<Renderer>().material.color = new Color(0.15f, 0.35f, 0.9f);

        GameObject radio = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        radio.name = "HQ Radio Mast";
        radio.transform.SetParent(hq.transform);
        radio.transform.localPosition = new Vector3(0f, 1f, 0f);
        radio.transform.localScale = new Vector3(0.18f, 0.7f, 0.18f);
        radio.GetComponent<Renderer>().material.color = Color.white;
        Destroy(radio.GetComponent<Collider>());
    }

    private void EndGame(string message)
    {
        IsGameOver = true;
        endMessage = message;
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(12, 12, 390, 200), "NO MAN'S GROUND");
        GUI.Label(new Rect(28, 42, 300, 22), $"HQ: {HeadquartersHealth}    Supplies: {Money}");
        GUI.Label(new Rect(28, 66, 300, 22), $"Wave: {CurrentWave}    Building: {SelectedTowerType}");
        if (!IsGameOver && GUI.Button(new Rect(28, 88, 105, 22), $"Rifle ({towerCost})"))
            SelectedTowerType = TowerType.Rifle;
        if (!IsGameOver && GUI.Button(new Rect(140, 88, 115, 22), $"Sniper ({sniperCost})"))
            SelectedTowerType = TowerType.Sniper;
        if (!IsGameOver && GUI.Button(new Rect(262, 88, 110, 22), $"Barricade ({barricadeCost})"))
            SelectedTowerType = TowerType.Barricade;
        GUI.Label(new Rect(28, 112, 350, 36), gridSystem != null ? gridSystem.PlacementStatus : "Loading battlefield...");
        if (!IsGameOver && GUI.Button(new Rect(28, 150, 130, 22), waveActive ? "Wave in progress" : "Start next wave"))
            StartNextWave();

        if (Time.time < hintExpiresAt)
        {
            GUI.color = new Color(1f, 0.85f, 0.2f);
            GUI.Label(new Rect(28, 176, 360, 22), hint);
            GUI.color = Color.white;
        }

        if (IsGameOver)
        {
            GUI.Box(new Rect(Screen.width / 2 - 140, Screen.height / 2 - 52, 280, 104), endMessage);
            if (GUI.Button(new Rect(Screen.width / 2 - 70, Screen.height / 2 + 8, 140, 26), "Restart"))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
