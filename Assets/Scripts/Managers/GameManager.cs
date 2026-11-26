using System;
using UnityEngine;
namespace Stay_Home{
public enum GameState { Cinematic, Gameplay, Puzzle, Dialogue, Paused }

    [DefaultExecutionOrder(-100)]   // runs before everything else
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public GameState State { get; private set; } = GameState.Cinematic;
        public event Action<GameState, GameState> StateChanged;   // (new, old)

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }
        private void Start()
        {
            State = GameState.Gameplay;
        }
        public void SetState(GameState next)
        {
            if (State == next) return;
            var prev = State; State = next;
            Time.timeScale = next == GameState.Paused ? 0f : 1f;
            StateChanged?.Invoke(next, prev);
        }
    }
}