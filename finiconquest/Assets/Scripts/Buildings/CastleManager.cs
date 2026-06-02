using UnityEngine;
using UnityEngine.Events;

public class CastleManager : MonoBehaviour
{
    public UnitTeam team;
    public int maxHp = 1000;

    public int CurrentHp { get; private set; }

    public UnityEvent<int, int> onHpChanged;

    void Awake()
    {
        CurrentHp = maxHp;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var unit = other.GetComponent<UnitController>();
        if (unit == null || unit.team == team) return;

        TakeDamage(unit.data.attackDamage * 5);
        unit.TakeDamage(99999);
    }

    public void TakeDamage(int amount)
    {
        if (!GameStateManager.Instance.IsPlaying()) return;
        CurrentHp = Mathf.Max(0, CurrentHp - amount);
        onHpChanged?.Invoke(CurrentHp, maxHp);

        if (CurrentHp <= 0)
        {
            var state = team == UnitTeam.Enemy ? GameState.PlayerVictory : GameState.PlayerDefeat;
            GameStateManager.Instance.SetState(state);
        }
    }
}
