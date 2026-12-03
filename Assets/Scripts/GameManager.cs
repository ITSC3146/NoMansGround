using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Unity.VisualScripting.Antlr3.Runtime.Misc;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Economy")]
    public int startingMoney = 150;
    public int towerCost = 25;
    public int sniperCost = 50;
    public int barricadeCost = 10;
    public int grenadeCost = 100;
    public int wireCost = 30;
    public int flamethrowerCost = 75;
    public int searchlightCost = 60;
    public int machineGunCost = 180;
    public int mortarCost = 200;
    public int medicCost = 100;
    public int airfieldCost = 1000;
    public int armoryCost = 2000;
    public int TowerCount { get; private set; }
    public int BarricadeCount { get; private set; }
    public int RecruitmentCount { get; private set; }
    public int EngineeringCount { get; private set; }
    public int SupplyCenterCount { get; private set; }
    public int TowerLimit => 10 + RecruitmentCount * 5;
    public int BarricadeLimit => 10 + EngineeringCount * 5;
    public int RecruitmentCost => 200 + RecruitmentCount * 100;
    public int EngineeringCost => 200 + EngineeringCount * 100;
    public int SupplyCenterCost => 500 + SupplyCenterCount * 100;
    public int Money { get; private set; }
    public TowerType SelectedTowerType { get; private set; } = TowerType.Rifle;
    public bool RemovalMode { get; private set; }
    public int SelectedTowerCost => SelectedTowerType switch
    {
        TowerType.Sniper => sniperCost,
        TowerType.Barricade => barricadeCost,
        TowerType.Grenade => grenadeCost,
        TowerType.BarbedWire => wireCost,
        TowerType.Flamethrower => flamethrowerCost,
        TowerType.Searchlight => searchlightCost,
        TowerType.MachineGun => machineGunCost,
        TowerType.Mortar => mortarCost,
        TowerType.Medic => medicCost,
        TowerType.RecruitmentCenter => RecruitmentCost,
        TowerType.EngineeringStation => EngineeringCost,
        TowerType.SupplyCenter => SupplyCenterCost,
        TowerType.Airfield => airfieldCost,
        TowerType.Armory => armoryCost,
        _ => towerCost
    };

    [Header("Headquarters")]
    public int startingHeadquartersHealth = 10;
    public int HeadquartersHealth { get; private set; }
    public bool IsGameOver { get; private set; }
    public int CurrentWave { get; private set; }

    private NewGridSystem gridSystem;
    private bool waveActive;
    public bool WaveActive => waveActive;
    private string endMessage;
    private string hint;
    private float hintExpiresAt;
    private enum BuildCategory { None, Attack, Support, Barricades, Airfield, Armory }
    private BuildCategory openCategory;
    private Airfield selectedAirfield;
    private Armory selectedArmory;
    private int nextAirfieldNumber = 1;
    private int nextArmoryNumber = 1;
    public bool IsEditingBuildingName { get; private set; }
    private TankUnit pendingTank;
    public bool SelectingTankDestination => pendingTank != null;
    private int MenuRows => openCategory == BuildCategory.Armory ? 10 : openCategory == BuildCategory.Attack || openCategory == BuildCategory.Airfield ? 4 : openCategory == BuildCategory.Support ? 3 : openCategory == BuildCategory.Barricades ? 1 : 0;
    public Rect BuildPanelRect => new Rect(12, 12, 480, 230 + MenuRows * 28);

    public void SelectAirfield(Airfield field) { if (field != null && field.Number == 0) field.SetNumber(nextAirfieldNumber++); selectedAirfield = field; }
    public void SelectArmory(Armory armory) { if (armory != null && armory.Number == 0) armory.SetNumber(nextArmoryNumber++); selectedArmory = armory; }
    public void SelectTankDestination(TankUnit tank) { pendingTank = tank; RemovalMode = false; ShowHint("Click a free destination cell for the tank."); }
    public void SetTankDestination(Vector2Int cell) { if (pendingTank != null && pendingTank.OrderDestination(cell)) { pendingTank = null; ShowHint("Tank moving to destination."); } else ShowHint("Destination unavailable or no route."); }

    public bool IsPointerOverBuildPanel(Vector2 screenPosition)
    {
        return BuildPanelRect.Contains(new Vector2(screenPosition.x, Screen.height - screenPosition.y));
    }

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
        gameObject.AddComponent<BattlefieldVisual>().Initialize(gridSystem);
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

    private static int TowerCapacityCost(TowerType type) => type switch
    {
        TowerType.Tank => 0,
        TowerType.Sniper => 2,
        TowerType.Grenade => 2,
        TowerType.Flamethrower => 3,
        TowerType.MachineGun => 3,
        TowerType.Mortar => 4,
        TowerType.Airfield => 10,
        TowerType.Armory => 10,
        _ => 1
    };

    public bool HasCapacity(TowerType type)
    {
        if (type == TowerType.RecruitmentCenter || type == TowerType.EngineeringStation) return true;
        return type == TowerType.Barricade || type == TowerType.BarbedWire
            ? BarricadeCount < BarricadeLimit : TowerCount + TowerCapacityCost(type) <= TowerLimit;
    }

    public void RegisterPlaced(TowerType type)
    {
        if (type == TowerType.Tank) return;
        if (type == TowerType.RecruitmentCenter) RecruitmentCount++;
        else if (type == TowerType.EngineeringStation) EngineeringCount++;
        else if (type == TowerType.Barricade || type == TowerType.BarbedWire) BarricadeCount++;
        else
        {
            TowerCount += TowerCapacityCost(type);
            if (type == TowerType.SupplyCenter) SupplyCenterCount++;
        }
    }

    public void RegisterRemoved(TowerType type)
    {
        if (type == TowerType.Tank) return;
        if (type == TowerType.RecruitmentCenter) RecruitmentCount = Mathf.Max(0, RecruitmentCount - 1);
        else if (type == TowerType.EngineeringStation) EngineeringCount = Mathf.Max(0, EngineeringCount - 1);
        else if (type == TowerType.Barricade || type == TowerType.BarbedWire) BarricadeCount = Mathf.Max(0, BarricadeCount - 1);
        else
        {
            TowerCount = Mathf.Max(0, TowerCount - TowerCapacityCost(type));
            if (type == TowerType.SupplyCenter) SupplyCenterCount = Mathf.Max(0, SupplyCenterCount - 1);
        }
    }

    private void Update()
    {
        if (!IsEditingBuildingName && Keyboard.current != null && Keyboard.current.f9Key.wasPressedThisFrame)
            Money = (int)System.Math.Min((long)Money + 10000000L, int.MaxValue);
    }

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
        int selection = Random.Range(1, 101);
        for (int i = 0; i < count && !IsGameOver; i++)
        {
            SpawnEnemy(wave, selection);
            yield return new WaitForSeconds(Mathf.Max(0.35f, 0.9f - wave * 0.04f));
        }
        while (!IsGameOver && FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None).Length > 0)
            yield return null;
        waveActive = false;
        if (!IsGameOver)
        {
            foreach (Armory armory in FindObjectsByType<Armory>(FindObjectsSortMode.None)) armory.CompleteWave();
            foreach (StructureHealth structure in FindObjectsByType<StructureHealth>(FindObjectsSortMode.None)) structure.MarkWaveSurvived();
            foreach (BarbedWire wire in FindObjectsByType<BarbedWire>(FindObjectsSortMode.None)) wire.MarkWaveSurvived();
        }
        if (!IsGameOver && SupplyCenterCount > 0)
        {
            int payout = SupplyCenterCount * 25;
            AddMoney(payout);
            ShowHint($"Supply centers delivered {payout} supplies.");
        }
        if (wave >= 5 && !IsGameOver)
            EndGame("You held the line!");
    }

    private void SpawnEnemy(int wave, int selection)
    {
        float speed_stat = 1f;
        float health_stat = 1.5f;
        float damage_stat = 1f;

        if (selection < 20) // 20% chance of speedy enemy
        {
            speed_stat = 2.0f;
            health_stat = 0.75f;

        }
        else if (selection < 50) // 30% chance of tanky enemy
        {
            speed_stat = 0.4f;
            health_stat = 2.5f;
        }
        else if (selection < 60) // 10% chance high damage
        {
            damage_stat = 2.5f;
        }
        // 40% chance for normal enemy

        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Zombie";
        enemy.transform.position = gridSystem.CellToWorld(gridSystem.spawnCell) + Vector3.up;
        enemy.AddComponent<ZombieVisual>();
        EnemyAi ai = enemy.AddComponent<EnemyAi>();
        ai.gridSystem = gridSystem;
        ai.MaxSpeed = (2.1f + wave * 0.12f) * speed_stat;
        ai.structureDamage *= damage_stat;
        EnemyHealth health = enemy.AddComponent<EnemyHealth>();
        health.Configure(18f + wave * 4f * health_stat, 10 + wave * 2);

    }

    private void CreateHeadquartersMarker()
    {
        GameObject hq = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hq.name = "Headquarters";
        hq.transform.position = gridSystem.CellToWorld(gridSystem.goalCell) + Vector3.up * 0.5f;
        hq.transform.localScale = new Vector3(1.4f, 1f, 1.4f);
        hq.AddComponent<HeadquartersVisual>();
    }

    private void EndGame(string message)
    {
        IsGameOver = true;
        endMessage = message;
    }

    private void OnGUI()
    {
        int extra = MenuRows * 28;
        GUI.Box(BuildPanelRect, "NO MAN'S GROUND");
        GUI.Label(new Rect(28, 42, 300, 22), $"HQ: {HeadquartersHealth}    Supplies: {Money}");
        GUI.Label(new Rect(28, 66, 320, 22), RemovalMode ? $"Wave: {CurrentWave}    Mode: Remove" : $"Wave: {CurrentWave}    Building: {SelectedTowerType}");
        if (!IsGameOver)
        {
            if (GUI.Button(new Rect(28, 90, 105, 22), "Attack")) ToggleCategory(BuildCategory.Attack);
            if (GUI.Button(new Rect(140, 90, 105, 22), "Support")) ToggleCategory(BuildCategory.Support);
            if (GUI.Button(new Rect(252, 90, 120, 22), "Barricades")) ToggleCategory(BuildCategory.Barricades);
            if (FindFirstObjectByType<Airfield>() != null && GUI.Button(new Rect(379, 90, 100, 22), "Airfield")) ToggleCategory(BuildCategory.Airfield);
            if (FindFirstObjectByType<Armory>() != null && GUI.Button(new Rect(379, 62, 100, 22), "Armory")) ToggleCategory(BuildCategory.Armory);
            if (openCategory == BuildCategory.Attack)
            {
                BuildOption(28, 118, "Rifle", towerCost, TowerType.Rifle);
                BuildOption(195, 118, "Sniper", sniperCost, TowerType.Sniper);
                BuildOption(28, 146, "Grenade", grenadeCost, TowerType.Grenade);
                BuildOption(195, 146, "Flamethrower", flamethrowerCost, TowerType.Flamethrower);
                BuildOption(28, 174, "Machine gun", machineGunCost, TowerType.MachineGun);
                BuildOption(195, 174, "Mortar", mortarCost, TowerType.Mortar);
                BuildOption(28, 202, "Airfield", airfieldCost, TowerType.Airfield);
                BuildOption(195, 202, "Armory", armoryCost, TowerType.Armory);
            }
            else if (openCategory == BuildCategory.Support)
            {
                BuildOption(28, 118, "Searchlight", searchlightCost, TowerType.Searchlight);
                BuildOption(195, 118, "Field medic", medicCost, TowerType.Medic);
                BuildOption(28, 146, "Recruitment", RecruitmentCost, TowerType.RecruitmentCenter);
                BuildOption(195, 146, "Engineering", EngineeringCost, TowerType.EngineeringStation);
                BuildOption(28, 174, "Supply center", SupplyCenterCost, TowerType.SupplyCenter);
            }
            else if (openCategory == BuildCategory.Barricades)
            {
                BuildOption(28, 118, "Barricade", barricadeCost, TowerType.Barricade);
                BuildOption(195, 118, "Barbed wire", wireCost, TowerType.BarbedWire);
            }
            else if (openCategory == BuildCategory.Airfield)
            {
                Airfield[] fields = FindObjectsByType<Airfield>(FindObjectsSortMode.InstanceID);
                if (fields.Length == 0) GUI.Label(new Rect(28, 118, 350, 22), "No airfields available.");
                else
                {
                    int index = System.Array.IndexOf(fields, selectedAirfield);
                    if (index < 0) { index = 0; selectedAirfield = fields[0]; }
                    if (GUI.Button(new Rect(28, 118, 65, 22), "Previous")) { index = (index + fields.Length - 1) % fields.Length; selectedAirfield = fields[index]; }
                    if (GUI.Button(new Rect(100, 118, 55, 22), "Next")) { index = (index + 1) % fields.Length; selectedAirfield = fields[index]; }
                    GUI.Label(new Rect(164, 118, 300, 22), selectedAirfield.DisplayName);
                    if (GUI.Button(new Rect(28, 146, 190, 22), $"Plane ({selectedAirfield.FleetSize}/4) - 200")) Upgrade(selectedAirfield.BuyPlane());
                    if (GUI.Button(new Rect(225, 146, 205, 22), selectedAirfield.ClusterBomb ? "Cluster bomb: owned" : "Cluster bomb - 500")) Upgrade(selectedAirfield.BuyClusterBomb());
                    if (GUI.Button(new Rect(28, 174, 190, 22), selectedAirfield.MachineGun ? "Machine gun: owned" : "Machine gun - 1000")) Upgrade(selectedAirfield.BuyMachineGun());
                    if (GUI.Button(new Rect(225, 174, 205, 22), selectedAirfield.ExpertMechanics ? "Mechanics: owned" : "Expert mechanics - 1000")) Upgrade(selectedAirfield.BuyMechanics());
                    GUI.Label(new Rect(28, 202, 55, 22), "Name:");
                    GUI.SetNextControlName("building-name");
                    selectedAirfield.CustomName = GUI.TextField(new Rect(85, 202, 250, 22), selectedAirfield.CustomName, 40);
                }
            }
            else if (openCategory == BuildCategory.Armory)
            {
                Armory[] armories = FindObjectsByType<Armory>(FindObjectsSortMode.InstanceID);
                if (armories.Length == 0) GUI.Label(new Rect(28, 118, 350, 22), "No armories available.");
                else
                {
                    int index = System.Array.IndexOf(armories, selectedArmory);
                    if (index < 0) { index = 0; selectedArmory = armories[0]; }
                    if (GUI.Button(new Rect(28, 118, 65, 22), "Previous")) { index = (index + armories.Length - 1) % armories.Length; selectedArmory = armories[index]; }
                    if (GUI.Button(new Rect(100, 118, 55, 22), "Next")) { index = (index + 1) % armories.Length; selectedArmory = armories[index]; }
                    GUI.Label(new Rect(164, 118, 300, 22), selectedArmory.DisplayName);
                    if (GUI.Button(new Rect(28, 146, 190, 22), $"Tank {selectedArmory.TankCount}/4: 500 | 0 cap")) Upgrade(selectedArmory.BuyTank(), "Armory");
                    if (GUI.Button(new Rect(225, 146, 210, 22), selectedArmory.Tungsten ? "Tungsten: owned" : "Tungsten rounds - 1000")) Upgrade(selectedArmory.BuyUpgrade(0), "Armory");
                    if (GUI.Button(new Rect(28, 174, 190, 22), selectedArmory.EnhancedOil ? "Enhanced tanks: owned" : "Enhanced tanks - 1000")) Upgrade(selectedArmory.BuyUpgrade(1), "Armory");
                    if (GUI.Button(new Rect(225, 174, 210, 22), selectedArmory.EnhancedTracks ? "Tracks: owned" : "Enhanced tracks - 1000")) Upgrade(selectedArmory.BuyUpgrade(2), "Armory");
                    for (int i = 0; i < selectedArmory.TankCount; i++)
                    {
                        TankUnit tank = selectedArmory.GetTank(i);
                        int y = 202 + i * 28;
                        string tankStatus = tank.RoundsRemaining > 0 ? $"{tank.Status} ({tank.RoundsRemaining} rounds left)" : tank.Status;
                        GUI.Label(new Rect(28, y, 250, 22), $"Tank {i + 1}: {tankStatus} HP {tank.HealthPercent:0}% Oil {tank.OilPercent:0}%");
                        if (GUI.Button(new Rect(280, y, 75, 22), "Move")) SelectTankDestination(tank);
                        if (GUI.Button(new Rect(360, y, 75, 22), "Recall")) tank.Recall();
                    }
                    GUI.Label(new Rect(28, 314, 55, 22), "Name:");
                    GUI.SetNextControlName("building-name");
                    selectedArmory.CustomName = GUI.TextField(new Rect(85, 314, 250, 22), selectedArmory.CustomName, 40);
                }
            }
        }
        GUI.Label(new Rect(28, 118 + extra, 350, 22), $"Towers: {TowerCount}/{TowerLimit}    Barricades: {BarricadeCount}/{BarricadeLimit}");
        GUI.Label(new Rect(28, 142 + extra, 350, 36), gridSystem != null ? gridSystem.PlacementStatus : "Loading battlefield...");
        if (!IsGameOver && GUI.Button(new Rect(28, 178 + extra, 130, 22), waveActive ? "Wave in progress" : "Start next wave"))
            StartNextWave();
        if (!IsGameOver && GUI.Button(new Rect(165, 178 + extra, 150, 22), RemovalMode ? "Cancel removal" : "Remove structure"))
            RemovalMode = !RemovalMode;

        if (Time.time < hintExpiresAt)
        {
            GUI.color = new Color(1f, 0.85f, 0.2f);
            GUI.Label(new Rect(28, 204 + extra, 360, 22), hint);
            GUI.color = Color.white;
        }

        if (IsGameOver)
        {
            GUI.Box(new Rect(Screen.width / 2 - 140, Screen.height / 2 - 52, 280, 104), endMessage);
            if (GUI.Button(new Rect(Screen.width / 2 - 70, Screen.height / 2 + 8, 140, 26), "Restart"))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        IsEditingBuildingName = GUI.GetNameOfFocusedControl() == "building-name" && (openCategory == BuildCategory.Airfield || openCategory == BuildCategory.Armory);
    }

    private void ToggleCategory(BuildCategory category)
    {
        openCategory = openCategory == category ? BuildCategory.None : category;
    }

    private void Upgrade(bool purchased, string building = "Airfield")
    {
        ShowHint(purchased ? $"{building} upgraded." : "Upgrade unavailable or insufficient supplies.");
    }

    private void BuildOption(int x, int y, string label, int cost, TowerType type)
    {
        int capacity = type == TowerType.RecruitmentCenter || type == TowerType.EngineeringStation
            ? 0 : type == TowerType.Barricade || type == TowerType.BarbedWire ? 1 : TowerCapacityCost(type);
        string capacityType = type == TowerType.Barricade || type == TowerType.BarbedWire ? "barr" : "cap";
        if (GUI.Button(new Rect(x, y, 160, 22), $"{label}: {cost} | {capacity} {capacityType}"))
        {
            SelectedTowerType = type;
            RemovalMode = false;
        }
    }
}
