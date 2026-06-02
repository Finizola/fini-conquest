using UnityEngine;

public class AIController : MonoBehaviour
{
    [Header("Unit Pool")]
    public UnitData[] availableUnits;

    [Header("Spawn Timing")]
    public float minSpawnInterval = 2.5f;
    public float maxSpawnInterval = 4.5f;

    private float _spawnTimer;
    private float _nextSpawnTime;

    void Start()
    {
        _nextSpawnTime = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    void Update()
    {
        if (!GameStateManager.Instance.IsPlaying()) return;

        _spawnTimer += Time.deltaTime;
        if (_spawnTimer < _nextSpawnTime) return;

        _spawnTimer = 0f;
        _nextSpawnTime = Random.Range(minSpawnInterval, maxSpawnInterval);

        TrySpawnUnit();
    }

    void TrySpawnUnit()
    {
        var affordable = System.Array.FindAll(availableUnits,
            u => EconomyManager.Instance.enemyGold >= u.goldCost);

        if (affordable.Length == 0) return;

        var chosen = affordable[Random.Range(0, affordable.Length)];
        int lane = ChooseLane();
        UnitSpawner.Instance.TrySpawnEnemyUnit(chosen, lane);
    }

    int ChooseLane()
    {
        if (Random.value < 0.5f)
        {
            int bestLane = 0;
            int bestScore = -1;
            for (int i = 0; i < 3; i++)
            {
                int score = CountUnitsInLane(UnitTeam.Player, i) - CountUnitsInLane(UnitTeam.Enemy, i);
                if (score > bestScore) { bestScore = score; bestLane = i; }
            }
            return bestLane;
        }
        return Random.Range(0, 3);
    }

    int CountUnitsInLane(UnitTeam team, int lane)
    {
        int count = 0;
        foreach (var u in FindObjectsByType<UnitController>(FindObjectsSortMode.None))
            if (u.team == team && u.lane == lane && u.State != UnitState.Dead) count++;
        return count;
    }
}
