using UnityEngine;
using UnityEngine.Events;

public enum GameState { Playing, PlayerVictory, PlayerDefeat }

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Playing;

    public UnityEvent<GameState> onGameStateChanged;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void SetState(GameState newState)
    {
        if (CurrentState != GameState.Playing) return;
        CurrentState = newState;
        Time.timeScale = 0f;
        onGameStateChanged?.Invoke(newState);
    }

    public bool IsPlaying() => CurrentState == GameState.Playing;
}
