using System.Collections.Generic;
using UnityEngine;

namespace SnakeRunClone.Utilities
{
    /// <summary>
    /// A simple generic GameObject pool. Reuses instances instead of
    /// Instantiate/Destroy to avoid GC allocation spikes at runtime,
    /// which matters especially on mobile devices.
    /// </summary>
    public class ObjectPool
    {
        private readonly GameObject _prefab;
        private readonly Transform _parent;
        private readonly Queue<GameObject> _inactive = new Queue<GameObject>();

        public ObjectPool(GameObject prefab, int prewarmCount, Transform parent = null)
        {
            _prefab = prefab;
            _parent = parent;

            for (int i = 0; i < prewarmCount; i++)
            {
                GameObject obj = Object.Instantiate(_prefab, _parent);
                obj.SetActive(false);
                _inactive.Enqueue(obj);
            }
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            GameObject obj = _inactive.Count > 0
                ? _inactive.Dequeue()
                : Object.Instantiate(_prefab, _parent);

            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
            return obj;
        }

        public void Release(GameObject obj)
        {
            obj.SetActive(false);
            _inactive.Enqueue(obj);
        }
    }
}