using System;
using System.Collections.Generic;
using UnityEngine;

namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Simple bounded component pool. Prevents Instantiate/Destroy spikes in repeatable gameplay.
    /// </summary>
    public sealed class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _root;
        private readonly Stack<T> _inactive;
        private readonly int _maxSize;

        public ObjectPool(T prefab, int initialSize, int maxSize, Transform root = null)
        {
            _prefab = prefab;
            _root = root;
            _maxSize = Mathf.Max(initialSize, maxSize);
            _inactive = new Stack<T>(_maxSize);

            for (int i = 0; i < initialSize; i++)
                _inactive.Push(Create());
        }

        public T Rent(Vector3 position, Quaternion rotation)
        {
            T item = _inactive.Count > 0 ? _inactive.Pop() : Create();
            item.transform.SetPositionAndRotation(position, rotation);
            item.gameObject.SetActive(true);
            return item;
        }

        public void Return(T item)
        {
            if (item == null) return;

            if (_inactive.Count >= _maxSize)
            {
                UnityEngine.Object.Destroy(item.gameObject);
                return;
            }

            item.gameObject.SetActive(false);
            _inactive.Push(item);
        }

        private T Create()
        {
            T item = UnityEngine.Object.Instantiate(_prefab, _root);
            item.gameObject.SetActive(false);
            return item;
        }
    }
}
