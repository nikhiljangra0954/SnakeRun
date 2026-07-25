using System.Collections.Generic;
using UnityEngine;

namespace SnakeRunClone.Player
{
    /// <summary>
    /// Manages snake body segments using a position-history trail.
    /// The head's position is sampled every frame into a history list;
    /// each segment reads a delayed sample from that history. This
    /// produces smooth, rope-like following through lane changes,
    /// instead of segments cutting corners like a naive chase-the-
    /// previous-segment approach would.
    /// </summary>
    public class SnakeBody : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The visual head transform - usually the Player root or its head mesh child.")]
        [SerializeField] private Transform head;
        [SerializeField] private GameObject bodySegmentPrefab;

        [Header("Spacing")]
        [SerializeField] private float segmentSpacing = 0.5f;
        [SerializeField] private float samplesPerUnit = 20f;

        private readonly List<Transform> _segments = new List<Transform>();
        private readonly List<Vector3> _history = new List<Vector3>();
        private Vector3 _lastRecordedPos;

        private void Start()
        {
            if (head == null) head = transform;
            _lastRecordedPos = head.position;
            _history.Add(_lastRecordedPos);
        }

        private void LateUpdate()
        {
            RecordHistory();
            UpdateSegments();
        }

        private void RecordHistory()
        {
            float dist = Vector3.Distance(head.position, _lastRecordedPos);
            float step = 1f / samplesPerUnit;

            while (dist > step)
            {
                _lastRecordedPos = Vector3.MoveTowards(_lastRecordedPos, head.position, step);
                _history.Insert(0, _lastRecordedPos);
                dist -= step;
            }

            int maxSamples = Mathf.CeilToInt((segmentSpacing * (_segments.Count + 2)) * samplesPerUnit);
            if (_history.Count > maxSamples)
                _history.RemoveRange(maxSamples, _history.Count - maxSamples);
        }

        private void UpdateSegments()
        {
            float distanceAlong = segmentSpacing;

            for (int i = 0; i < _segments.Count; i++)
            {
                Vector3 targetPos = SampleHistoryAtDistance(distanceAlong);
                _segments[i].position = targetPos;

                Vector3 lookTarget = SampleHistoryAtDistance(distanceAlong - 0.15f);
                Vector3 dir = lookTarget - targetPos;
                if (dir.sqrMagnitude > 0.0001f)
                    _segments[i].rotation = Quaternion.LookRotation(dir);

                distanceAlong += segmentSpacing;
            }
        }

        private Vector3 SampleHistoryAtDistance(float distance)
        {
            float accumulated = 0f;
            for (int i = 0; i < _history.Count - 1; i++)
            {
                float segLen = Vector3.Distance(_history[i], _history[i + 1]);
                if (accumulated + segLen >= distance)
                {
                    float t = (segLen > 0f) ? (distance - accumulated) / segLen : 0f;
                    return Vector3.Lerp(_history[i], _history[i + 1], t);
                }
                accumulated += segLen;
            }
            return _history.Count > 0 ? _history[_history.Count - 1] : head.position;
        }

        /// <summary>Call this when the player collects a coin to add one segment.</summary>
        public void Grow()
        {
            GameObject seg = Instantiate(bodySegmentPrefab, head.position, head.rotation, transform);
            _segments.Add(seg.transform);
        }

        public int SegmentCount => _segments.Count;

        #if UNITY_EDITOR
        private void Update()
        {
            // TEMP: press G to test growth until the coin system is rebuilt in Phase 3.
            if (UnityEngine.InputSystem.Keyboard.current != null &&
                UnityEngine.InputSystem.Keyboard.current.gKey.wasPressedThisFrame)
            {
                Grow();
            }
        }
        #endif
    }
}
