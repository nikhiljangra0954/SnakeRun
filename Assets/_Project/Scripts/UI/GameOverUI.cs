using UnityEngine;
using SnakeRunClone.Core;

namespace SnakeRunClone.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;

        private void Start()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnGameOver += ShowPanel;
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnGameOver -= ShowPanel;
        }

        private void ShowPanel()
        {
            panel.SetActive(true);
        }

        public void OnRestartButtonPressed()
        {
            GameManager.Instance.RestartLevel();
        }
    }
}