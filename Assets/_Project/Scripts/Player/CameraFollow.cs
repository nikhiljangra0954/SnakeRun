using UnityEngine;

namespace SnakeRunClone.Player
{
    /// <summary>
    /// Smoothly follows the player with a fixed offset, only tracking
    /// the player's Z (forward progress) directly, while smoothing X
    /// so lane changes don't whip the camera side to side too sharply.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -6f);
        [SerializeField] private float positionSmoothTime = 0.15f;

        private Vector3 _velocity;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPos = target.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref _velocity, positionSmoothTime);
            transform.LookAt(target.position + Vector3.forward * 3f);
        }
    }
}