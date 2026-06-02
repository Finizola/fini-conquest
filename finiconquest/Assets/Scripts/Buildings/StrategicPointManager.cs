using UnityEngine;
using UnityEngine.Events;

public class StrategicPointManager : MonoBehaviour
{
    public int lane;

    [Header("Capture Settings")]
    public float captureRadius = 1.5f;
    public float captureSpeed = 0.2f;
    public float decaySpeed = 0.05f;

    [Header("Income")]
    public int goldPerTick = 20;
    public float goldInterval = 4f;

    public UnitTeam? OwnerTeam { get; private set; } = null;

    public float CaptureProgress { get; private set; } = 0f;

    public UnityEvent<UnitTeam?> onOwnerChanged;
    public UnityEvent<float> onProgressChanged;

    private float _goldTimer;
    private SpriteRenderer _sr;

    public Color neutralColor = Color.yellow;
    public Color playerColor = Color.red;
    public Color enemyColor = Color.blue;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        UpdateColor();
    }

    void Update()
    {
        if (!GameStateManager.Instance.IsPlaying()) return;

        int playerCount = 0, enemyCount = 0;
        foreach (var u in FindObjectsByType<UnitController>(FindObjectsSortMode.None))
        {
            if (u.State == UnitState.Dead || u.lane != lane) continue;
            if (Vector2.Distance(transform.position, u.transform.position) <= captureRadius)
            {
                if (u.team == UnitTeam.Player) playerCount++;
                else enemyCount++;
            }
        }

        if (playerCount > 0 && enemyCount == 0)
            CaptureProgress = Mathf.Min(1f, CaptureProgress + captureSpeed * Time.deltaTime);
        else if (enemyCount > 0 && playerCount == 0)
            CaptureProgress = Mathf.Max(-1f, CaptureProgress - captureSpeed * Time.deltaTime);
        else if (playerCount == 0 && enemyCount == 0)
            CaptureProgress = Mathf.MoveTowards(CaptureProgress, 0f, decaySpeed * Time.deltaTime);

        onProgressChanged?.Invoke(CaptureProgress);
        CheckOwnerChange();

        if (OwnerTeam.HasValue)
        {
            _goldTimer += Time.deltaTime;
            if (_goldTimer >= goldInterval)
            {
                _goldTimer = 0f;
                if (OwnerTeam == UnitTeam.Player) EconomyManager.Instance.AddPlayerGold(goldPerTick);
                else EconomyManager.Instance.AddEnemyGold(goldPerTick);
            }
        }
    }

    void CheckOwnerChange()
    {
        UnitTeam? newOwner = null;
        if (CaptureProgress >= 1f) newOwner = UnitTeam.Player;
        else if (CaptureProgress <= -1f) newOwner = UnitTeam.Enemy;

        if (newOwner != OwnerTeam)
        {
            OwnerTeam = newOwner;
            UpdateColor();
            onOwnerChanged?.Invoke(OwnerTeam);
        }
    }

    void UpdateColor()
    {
        if (_sr == null) return;
        _sr.color = OwnerTeam == null ? neutralColor :
                    OwnerTeam == UnitTeam.Player ? playerColor : enemyColor;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, captureRadius);
    }
}
