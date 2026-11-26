using System;
using UnityEngine;
public enum GameState
{
    Playing,
    Paused,
    Cutscene
}
public class GameManager : MonoBehaviour
{


    public static GameManager Instance;

    public GameState currentState;
    public event Action<GameState, GameState> OnStateChanged; // (new, old)
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        
            Instance = this;
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetState(GameState.Playing);
    }

    public void SetState(GameState newState)
    {
        if (currentState == newState) return;
        var old = currentState;
        currentState = newState;
        OnStateChanged?.Invoke(currentState, old);
    }
    public void Pause() => SetState(GameState.Paused);
    public void Resume() => SetState(GameState.Playing);
    public void PlayCutscene() => SetState(GameState.Cutscene);
    public void EndCutscene() => SetState(GameState.Playing);
}
