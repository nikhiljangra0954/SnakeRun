using System.Collections.Generic;
using UnityEngine;
using SnakeRunClone.Utilities;
using SnakeRunClone.Obstacles;

namespace SnakeRunClone.Spawning
{
    /// <summary>
    /// Spawns rows ahead of the player: one wall in a random lane per
    /// row, coins filling the remaining lanes. Recycles rows that fall
    /// behind the player, and also recycles individual coins the
    /// instant they're collected (deactivated by Coin.cs).
    /// </summary>
    public class LevelGenerator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject wallPrefab;

        [Header("Layout")]
        [SerializeField] private int laneCount = 3;
        [SerializeField] private float laneWidth = 2f;
        [SerializeField] private float rowSpacing = 4f;
        [Tooltip("Z position to start spawning obstacles - gives the player a safe run-up.")]
        [SerializeField] private float startZ = 20f;
        [SerializeField] private int rowsAhead = 10;
        [SerializeField] private float recycleDistanceBehind = 10f;

        private ObjectPool _coinPool;
        private ObjectPool _wallPool;
        private readonly List<GameObject> _active = new List<GameObject>();
        private float _nextRowZ;

        private void Start()
        {
            _coinPool = new ObjectPool(coinPrefab, laneCount * rowsAhead, transform);
            _wallPool = new ObjectPool(wallPrefab, rowsAhead, transform);

            _nextRowZ = startZ;
            for (int i = 0; i < rowsAhead; i++)
                SpawnRow();
        }

        private void Update()
        {
            while (_nextRowZ < player.position.z + rowsAhead * rowSpacing)
                SpawnRow();

            RecycleObjects();
        }

        private void SpawnRow()
        {
            int wallLane = Random.Range(0, laneCount);
            float centerOffset = (laneCount - 1) / 2f;

            for (int lane = 0; lane < laneCount; lane++)
            {
                float x = (lane - centerOffset) * laneWidth;
                Vector3 pos = new Vector3(x, 0.5f, _nextRowZ);

                GameObject obj = lane == wallLane
                    ? _wallPool.Get(pos, Quaternion.identity)
                    : _coinPool.Get(pos, Quaternion.identity);

                _active.Add(obj);
            }

            _nextRowZ += rowSpacing;
        }

        private void RecycleObjects()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                GameObject obj = _active[i];
                bool isWall = obj.TryGetComponent<Wall>(out _);

                // Collected coins deactivate themselves - recycle immediately
                bool passedPlayer = obj.transform.position.z < player.position.z - recycleDistanceBehind;

                if (!obj.activeSelf || passedPlayer)
                {
                    if (isWall) _wallPool.Release(obj);
                    else _coinPool.Release(obj);
                    _active.RemoveAt(i);
                }
            }
        }
    }
}