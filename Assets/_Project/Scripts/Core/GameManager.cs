using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SnakeRunClone.Core
{
    public enum GameState { Playing, GameOver, LevelComplete }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Playing;
        public int Score { get; private set; }

        public event Action<int> OnScoreChanged;
        public event Action OnGameOver;
        public event Action OnLevelComplete;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void AddScore(int amount)
        {
            if (State != GameState.Playing) return;
            Score += amount;
            OnScoreChanged?.Invoke(Score);
        }

        public void GameOver()
        {
            if (State != GameState.Playing) return;
            State = GameState.GameOver;
            OnGameOver?.Invoke();
        }

        public void LevelComplete()
        {
            if (State != GameState.Playing) return;
            State = GameState.LevelComplete;
            OnLevelComplete?.Invoke();
        }

        public void RestartLevel()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}