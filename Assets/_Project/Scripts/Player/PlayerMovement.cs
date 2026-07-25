using UnityEngine;
using UnityEngine.InputSystem;
using SnakeRunClone.Core;
namespace SnakeRunClone.Player
{
    /// <summary>
    /// Handles automatic forward movement and discrete lane switching.
    /// Reads keyboard input directly via the Input System's Keyboard.current,
    /// which works without needing a separate Input Actions asset.
    /// </summary>
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Lanes")]
        [Tooltip("Total number of lanes, should be an odd number so there's a center lane.")]
        [SerializeField] private int laneCount = 3;
        [SerializeField] private float laneWidth = 2f;

        [Header("Movement")]
        [SerializeField] private float forwardSpeed = 6f;
        [SerializeField] private float laneChangeSpeed = 10f;

        private int _currentLane;
        private float _targetX;

        private void Start()
        {
            // Start in the middle lane
            _currentLane = laneCount / 2;
            _targetX = LaneToX(_currentLane);

            Vector3 pos = transform.position;
            pos.x = _targetX;
            transform.position = pos;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
                return;
                
            ReadInput();
            MoveForward();
            MoveTowardsLane();
        }

        private void ReadInput()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            bool left = kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame;
            bool right = kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame;

            if (left) ChangeLane(-1);
            if (right) ChangeLane(1);
        }

        private void ChangeLane(int direction)
        {
            int newLane = Mathf.Clamp(_currentLane + direction, 0, laneCount - 1);
            if (newLane == _currentLane) return; // already at edge lane, ignore

            _currentLane = newLane;
            _targetX = LaneToX(_currentLane);
        }

        private float LaneToX(int lane)
        {
            float centerOffset = (laneCount - 1) / 2f;
            return (lane - centerOffset) * laneWidth;
        }

        private void MoveForward()
        {
            transform.position += Vector3.forward * (forwardSpeed * Time.deltaTime);
        }

        private void MoveTowardsLane()
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.MoveTowards(pos.x, _targetX, laneChangeSpeed * Time.deltaTime);
            transform.position = pos;
        }

        /// <summary>Exposed so other systems (e.g. speed-up on coin pickup) can read/modify speed later.</summary>
        public float ForwardSpeed
        {
            get => forwardSpeed;
            set => forwardSpeed = value;
        }
    }
}