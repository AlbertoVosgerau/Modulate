using UnityEngine;

namespace DandyDino.Modulate
{
    /// <summary>Instantiates prefabs with their [Inject] fields filled before Awake runs.</summary>
    public interface IPrefabFactory : IFactory
    {
        /// <summary>Keeps the prefab's local position under the parent, like Instantiate(prefab, parent). Use it for UI.</summary>
        T Create<T>(T prefab, Transform parent = null) where T : Component;

        /// <summary>Places it in world space.</summary>
        T Create<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component;
    }
}
