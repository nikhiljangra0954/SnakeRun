using UnityEngine;
using SnakeRunClone.Core;
using SnakeRunClone.Player;

namespace SnakeRunClone.Collectibles
{
    public class Coin : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            GameManager.Instance.AddScore(1);

            SnakeBody body = other.GetComponent<SnakeBody>();
            if (body != null) body.Grow();

            gameObject.SetActive(false);
        }
    }
}