using System.Collections.Generic;
using UnityEngine;
using SnakeRunClone.Utilities;

namespace SnakeRunClone.Spawning
{
    /// <summary>
    /// Spawns ground segments ahead of the player indefinitely, and
    /// recycles segments that fall behind the player back into a pool.
    /// </summary>
    public class GroundManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private GameObject groundSegmentPrefab;

        [Header("Spawning")]
        [Tooltip("Length of each ground segment along Z - must match the prefab's actual Z scale.")]
        [SerializeField] private float segmentLength = 20f;
        [Tooltip("How many segments to keep active ahead of the player at once.")]
        [SerializeField] private int segmentsAhead = 5;
        [Tooltip("How far behind the player a segment must fall before being recycled.")]
        [SerializeField] private float recycleDistanceBehind = 10f;

        private ObjectPool _pool;
        private readonly List<GameObject> _active = new List<GameObject>();
        private float _nextSpawnZ;

        private void Start()
        {
            _pool = new ObjectPool(groundSegmentPrefab, segmentsAhead + 2, transform);

            // Spawn the initial run of segments starting at Z = 0
            _nextSpawnZ = 0f;
            for (int i = 0; i < segmentsAhead; i++)
            {
                SpawnNextSegment();
            }
        }

        private void Update()
        {
            // Keep spawning ahead as the player progresses
            while (_nextSpawnZ < player.position.z + segmentsAhead * segmentLength)
            {
                SpawnNextSegment();
            }

            RecycleBehindPlayer();
        }

        private void SpawnNextSegment()
        {
            Vector3 spawnPos = new Vector3(0f, 0f, _nextSpawnZ);
            GameObject seg = _pool.Get(spawnPos, Quaternion.identity);
            _active.Add(seg);
            _nextSpawnZ += segmentLength;
        }

        private void RecycleBehindPlayer()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                GameObject seg = _active[i];
                float segEndZ = seg.transform.position.z + (segmentLength / 2f);

                if (segEndZ < player.position.z - recycleDistanceBehind)
                {
                    _pool.Release(seg);
                    _active.RemoveAt(i);
                }
            }
        }
    }
}