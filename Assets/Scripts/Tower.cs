using System.Collections;
using UnityEngine;

public enum TowerType { Rifle, Sniper, Barricade, Grenade, BarbedWire, Flamethrower, Searchlight, MachineGun, Mortar, Medic, RecruitmentCenter, EngineeringStation, SupplyCenter, Airfield, Armory, Tank }

public class Tower : MonoBehaviour
{
    public TowerType towerType = TowerType.Rifle;
    public float range = 4.5f;
    public float damage = 8f;
    public float shotsPerSecond = 1.5f;
    private float nextShot;
    private float spin;
    private RifleNestVisual rifleVisual;
    private SpecialistTowerVisual specialistVisual;

    public void Configure(TowerType type)
    {
        towerType = type;
        if (type == TowerType.Sniper)
        {
            gameObject.name = "Sniper Nest";
            range = 16f;
            damage = 28f;
            shotsPerSecond = 0.55f;
        }
        else if (type == TowerType.Grenade)
        {
            gameObject.name = "Grenade Tower";
            range = 6f;
            damage = 25f;
            shotsPerSecond = 0.2f;
        }
        else if (type == TowerType.Armory)
        {
            gameObject.name = "Armory";
            gameObject.AddComponent<Armory>();
        }
        else if (type == TowerType.Airfield)
        {
            gameObject.name = "Airfield";
            gameObject.AddComponent<Airfield>();
        }
        else if (type == TowerType.RecruitmentCenter || type == TowerType.EngineeringStation || type == TowerType.SupplyCenter)
        {
            gameObject.name = type == TowerType.RecruitmentCenter ? "Recruitment Center" : type == TowerType.EngineeringStation ? "Field Engineering Station" : "Supply Center";
        }
        else if (type == TowerType.Medic)
        {
            gameObject.name = "Field Medic Station";
            range = 5f;
        }
        else if (type == TowerType.Mortar)
        {
            gameObject.name = "Mortar Battery";
            range = 14f;
            damage = 45f;
            shotsPerSecond = 1f / 7.5f;
        }
        else if (type == TowerType.MachineGun)
        {
            gameObject.name = "Machine-Gun Nest";
            range = 5.5f;
            damage = 4f;
            shotsPerSecond = 5f;
        }
        else if (type == TowerType.Searchlight)
        {
            gameObject.name = "Searchlight";
            range = 6f;
            shotsPerSecond = 4f;
        }
        else if (type == TowerType.Flamethrower)
        {
            gameObject.name = "Flamethrower Trench";
            range = 3.5f;
            damage = 3f;
            shotsPerSecond = 2f;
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
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
            return;

        if (towerType == TowerType.RecruitmentCenter || towerType == TowerType.EngineeringStation || towerType == TowerType.SupplyCenter || towerType == TowerType.Airfield || towerType == TowerType.Armory)
            return;

        if (towerType == TowerType.Medic)
        {
            if (!GameManager.Instance.WaveActive)
                foreach (StructureHealth structure in FindObjectsByType<StructureHealth>(FindObjectsSortMode.None))
                {
                    Vector3 offset = structure.transform.position - transform.position;
                    offset.y = 0f;
                    if (structure.gameObject != gameObject && offset.sqrMagnitude <= range * range)
                        structure.Repair(10f * Time.deltaTime);
                }
            return;
        }

        if (towerType == TowerType.Searchlight)
        {
            if (Time.time < nextShot) return;
            nextShot = Time.time + 1f / shotsPerSecond;
            foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
            {
                Vector3 offset = enemy.transform.position - transform.position;
                offset.y = 0f;
                if (offset.sqrMagnitude <= range * range && enemy.CurrentHealth > 0f)
                    enemy.ApplyMark(0.4f);
            }
            return;
        }

        EnemyHealth target = FindTarget();
        if (towerType == TowerType.MachineGun)
            spin = Mathf.MoveTowards(spin, target != null ? 1f : 0f, Time.deltaTime / (target != null ? 2f : 1f));
        if (target == null)
            return;
        if (Time.time < nextShot) return;

        if (specialistVisual != null) specialistVisual.AimAt(target.transform.position);

        nextShot = Time.time + 1f / (towerType == TowerType.MachineGun ? Mathf.Lerp(1f, shotsPerSecond, spin) : shotsPerSecond);
        if (towerType == TowerType.Grenade)
            GrenadeProjectile.Launch(specialistVisual != null ? specialistVisual.MuzzlePosition : transform.position + Vector3.up, target.transform.position, damage, 3f, 1f);
        else if (towerType == TowerType.Mortar)
            GrenadeProjectile.Launch(specialistVisual != null ? specialistVisual.MuzzlePosition : transform.position + Vector3.up, target.transform.position, damage, 4f, 2f);
        else if (towerType == TowerType.Flamethrower)
            FireFlame(target);
        else
        {
            Vector3 targetPosition = target.transform.position + Vector3.up * 0.65f;
            if (rifleVisual != null) rifleVisual.AimAt(targetPosition);
            target.TakeDamage(damage);
            StartCoroutine(ShowTracer(targetPosition));
        }
    }

    private void FireFlame(EnemyHealth target)
    {
        Vector3 direction = target.transform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) direction = transform.forward;
        direction.Normalize();
        transform.rotation = Quaternion.LookRotation(direction);
        if (specialistVisual != null) specialistVisual.AimAt(target.transform.position);

        foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            Vector3 offset = enemy.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude > range * range || Vector3.Angle(direction, offset) > 35f) continue;
            enemy.TakeDamage(damage);
            if (enemy.CurrentHealth > 0f) enemy.ApplyBurn(3f, 3f);
        }
        StartCoroutine(ShowFlame(direction));
    }

    private IEnumerator ShowFlame(Vector3 direction)
    {
        GameObject flame = new GameObject("Flame Burst");
        LineRenderer line = flame.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, specialistVisual != null ? specialistVisual.MuzzlePosition : transform.position + Vector3.up * 0.6f);
        line.SetPosition(1, transform.position + Vector3.up * 0.6f + direction * range);
        line.startWidth = 0.15f;
        line.endWidth = 1.5f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = Color.yellow;
        line.endColor = new Color(1f, 0.2f, 0f, 0.5f);
        yield return new WaitForSeconds(0.15f);
        Destroy(line.material);
        Destroy(flame);
    }

    private EnemyHealth FindTarget()
    {
        EnemyHealth best = null;
        float bestDistance = float.MaxValue;
        foreach (EnemyHealth enemy in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (enemy.CurrentHealth <= 0f) continue;
            Vector3 offset = enemy.transform.position - transform.position;
            offset.y = 0f;
            float distance = offset.sqrMagnitude;
            if (towerType == TowerType.Mortar && distance < 3f * 3f) continue;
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
        if (towerType == TowerType.Rifle)
        {
            rifleVisual = gameObject.AddComponent<RifleNestVisual>();
            return;
        }
        if (towerType == TowerType.Sniper || towerType == TowerType.MachineGun || towerType == TowerType.Flamethrower || towerType == TowerType.Grenade || towerType == TowerType.Mortar)
        {
            specialistVisual = gameObject.AddComponent<SpecialistTowerVisual>();
            specialistVisual.Build(towerType);
            return;
        }
        Renderer baseRenderer = GetComponent<Renderer>();
        if (towerType == TowerType.Searchlight || towerType == TowerType.Medic || towerType == TowerType.RecruitmentCenter || towerType == TowerType.EngineeringStation || towerType == TowerType.SupplyCenter)
        {
            gameObject.AddComponent<SupportBuildingVisual>().Build(towerType);
            return;
        }
        if (towerType == TowerType.Airfield)
        {
            gameObject.AddComponent<AirfieldVisual>().BuildRunway();
            return;
        }
        if (towerType == TowerType.Armory)
        {
            gameObject.AddComponent<ArmoryTankVisual>().BuildArmory();
            return;
        }
        if (towerType == TowerType.RecruitmentCenter || towerType == TowerType.EngineeringStation || towerType == TowerType.SupplyCenter)
        {
            if (baseRenderer != null)
                baseRenderer.material.color = towerType == TowerType.RecruitmentCenter ? new Color(0.2f, 0.5f, 0.8f) : towerType == TowerType.EngineeringStation ? new Color(0.8f, 0.55f, 0.15f) : new Color(0.3f, 0.65f, 0.3f);
            return;
        }
        if (baseRenderer != null)
            baseRenderer.material.color = towerType == TowerType.Mortar ? new Color(0.3f, 0.3f, 0.35f) : towerType == TowerType.MachineGun ? new Color(0.2f, 0.25f, 0.18f) : towerType == TowerType.Searchlight ? new Color(0.85f, 0.8f, 0.35f) : towerType == TowerType.Flamethrower ? new Color(0.65f, 0.18f, 0.08f) : towerType == TowerType.Grenade ? new Color(0.45f, 0.3f, 0.12f) : towerType == TowerType.Sniper
                ? new Color(0.18f, 0.32f, 0.52f)
                : new Color(0.38f, 0.34f, 0.24f);

        GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barrel.name = "Gun Barrel";
        barrel.transform.SetParent(transform);
        barrel.transform.localPosition = new Vector3(0f, 0.55f, towerType == TowerType.Sniper ? 0.75f : 0.45f);
        barrel.transform.localScale = new Vector3(0.14f, 0.14f, towerType == TowerType.Sniper ? 1.5f : 0.85f);
        if (towerType == TowerType.Mortar)
        {
            barrel.transform.localPosition = new Vector3(0f, 0.65f, 0.15f);
            barrel.transform.localRotation = Quaternion.Euler(-45f, 0f, 0f);
            barrel.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
        }
        barrel.GetComponent<Renderer>().material.color = Color.black;
        Destroy(barrel.GetComponent<Collider>());
    }

    private IEnumerator ShowTracer(Vector3 target)
    {
        GameObject tracer = new GameObject("Shot Tracer");
        LineRenderer line = tracer.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, rifleVisual != null ? rifleVisual.MuzzlePosition : specialistVisual != null ? specialistVisual.MuzzlePosition : transform.position + Vector3.up * 0.65f);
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
        if (towerType == TowerType.Mortar)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, 3f);
        }
    }
}
