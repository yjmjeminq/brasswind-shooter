using System.Collections.Generic;
using UnityEngine;

namespace Brasswind
{
    internal sealed class ComponentPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform container;
        private readonly Stack<T> available = new();

        public ComponentPool(T prefab, Transform container)
        {
            this.prefab = prefab;
            this.container = container;
        }

        public T Take()
        {
            return available.Count == 0 ? Object.Instantiate(prefab, container) : available.Pop();
        }

        public void Return(T instance)
        {
            instance.gameObject.SetActive(false);
            available.Push(instance);
        }
    }
}
