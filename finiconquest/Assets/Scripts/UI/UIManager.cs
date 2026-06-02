using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Gold Display")]
    public TextMeshProUGUI playerGoldText;
    public TextMeshProUGUI enemyGoldText;

    [Header("Castle HP")]
    public Slider playerCastleHpBar;
    public Slider enemyCastleHpBar;

    [Header("Result Screens")]
    public GameObject victoryScreen;
    public GameObject defeatScreen;

    [Header("Timer")]
    public TextMeshProUGUI timerText;

    private float _elapsed;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        var eco = EconomyManager.Instance;
        UpdatePlayerGold(eco.playerGold);
        UpdateEnemyGold(eco.enemyGold);

        eco.onPlayerGoldChanged.AddListener(UpdatePlayerGold);
        eco.onEnemyGoldChanged.AddListener(UpdateEnemyGold);

        GameStateManager.Instance.onGameStateChanged.AddListener(OnGameStateChanged);

        victoryScreen?.SetActive(false);
        defeatScreen?.SetActive(false);
    }

    void Update()
    {
        if (!GameStateManager.Instance.IsPlaying()) return;
        _elapsed += Time.deltaTime;
        int m = (int)(_elapsed / 60);
        int s = (int)(_elapsed % 60);
        if (timerText != null) timerText.text = $"{m:00}:{s:00}";
    }

    void UpdatePlayerGold(int gold)
    {
        if (playerGoldText != null) playerGoldText.text = $"{gold}g";
    }

    void UpdateEnemyGold(int gold)
    {
        if (enemyGoldText != null) enemyGoldText.text = $"{gold}g";
    }

    public void UpdatePlayerCastleHp(int current, int max)
    {
        if (playerCastleHpBar != null) playerCastleHpBar.value = (float)current / max;
    }

    public void UpdateEnemyCastleHp(int current, int max)
    {
        if (enemyCastleHpBar != null) enemyCastleHpBar.value = (float)current / max;
    }

    void OnGameStateChanged(GameState state)
    {
        if (state == GameState.PlayerVictory) victoryScreen?.SetActive(true);
        else if (state == GameState.PlayerDefeat) defeatScreen?.SetActive(true);
    }

    public void OnRestartButton()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
