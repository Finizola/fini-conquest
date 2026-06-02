using UnityEngine;

public class UnitSpawner : MonoBehaviour
{
    public static UnitSpawner Instance { get; private set; }

    [Header("Lane Spawn Points (index 0=North, 1=Center, 2=South)")]
    public Transform[] playerSpawnPoints;
    public Transform[] enemySpawnPoints;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public bool TrySpawnPlayerUnit(UnitData unitData, int lane)
    {
        if (!GameStateManager.Instance.IsPlaying()) return false;
        if (!EconomyManager.Instance.TrySpendPlayerGold(unitData.goldCost)) return false;

        SpawnUnit(unitData, lane, UnitTeam.Player, playerSpawnPoints[lane]);
        return true;
    }

    public bool TrySpawnEnemyUnit(UnitData unitData, int lane)
    {
        if (!GameStateManager.Instance.IsPlaying()) return false;
        if (!EconomyManager.Instance.TrySpendEnemyGold(unitData.goldCost)) return false;

        SpawnUnit(unitData, lane, UnitTeam.Enemy, enemySpawnPoints[lane]);
        return true;
    }

    void SpawnUnit(UnitData data, int lane, UnitTeam team, Transform spawnPoint)
    {
        GameObject go = Instantiate(data.prefab, spawnPoint.position, Quaternion.identity);
        var ctrl = go.GetComponent<UnitController>();
        ctrl.data = data;
        ctrl.team = team;
        ctrl.lane = lane;

        if (team == UnitTeam.Enemy)
        {
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) sr.flipX = true;
        }
    }
}
