using UnityEngine;
using UnityEngine.Events;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance { get; private set; }

    [Header("Starting Gold")]
    public int playerGold = 150;
    public int enemyGold = 150;

    [Header("Passive Income")]
    public int baseIncomeAmount = 30;
    public float baseIncomeInterval = 5f;

    public UnityEvent<int> onPlayerGoldChanged;
    public UnityEvent<int> onEnemyGoldChanged;

    private float _incomeTimer;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Update()
    {
        _incomeTimer += Time.deltaTime;
        if (_incomeTimer >= baseIncomeInterval)
        {
            _incomeTimer = 0f;
            AddPlayerGold(baseIncomeAmount);
            AddEnemyGold(baseIncomeAmount);
        }
    }

    public bool TrySpendPlayerGold(int amount)
    {
        if (playerGold < amount) return false;
        playerGold -= amount;
        onPlayerGoldChanged?.Invoke(playerGold);
        return true;
    }

    public bool TrySpendEnemyGold(int amount)
    {
        if (enemyGold < amount) return false;
        enemyGold -= amount;
        onEnemyGoldChanged?.Invoke(enemyGold);
        return true;
    }

    public void AddPlayerGold(int amount)
    {
        playerGold += amount;
        onPlayerGoldChanged?.Invoke(playerGold);
    }

    public void AddEnemyGold(int amount)
    {
        enemyGold += amount;
        onEnemyGoldChanged?.Invoke(enemyGold);
    }
}
