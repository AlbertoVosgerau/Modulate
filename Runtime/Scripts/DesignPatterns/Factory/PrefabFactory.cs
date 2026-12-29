using System;
using System.Collections.Generic;
using Reflex.Core;
using Reflex.Injectors;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace DandyDino.Modulate
{
    internal sealed class PrefabFactory : IPrefabFactory, IDisposable
    {
        private readonly Container _rootContainer;
        private readonly Dictionary<Scene, Container> _containersByScene = new();

        // Objects start under this inactive parent, so Awake waits until they are injected
        private Transform _inactiveParent;

        public PrefabFactory(Container rootContainer)
        {
            _rootContainer = rootContainer;
            ContainerScope.OnSceneContainerBuilding += OnSceneContainerBuilding;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        public void Dispose()
        {
            ContainerScope.OnSceneContainerBuilding -= OnSceneContainerBuilding;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
        }

        public T Create<T>(T prefab, Transform parent = null) where T : Component
        {
            T instance = Object.Instantiate(prefab, GetInactiveParent(), false);
            Inject(instance, parent);
            instance.transform.SetParent(parent, false);
            return instance;
        }

        public T Create<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
        {
            T instance = Object.Instantiate(prefab, position, rotation, GetInactiveParent());
            Inject(instance, parent);
            instance.transform.SetParent(parent, true);
            return instance;
        }

        private void Inject(Component instance, Transform parent)
        {
            Scene scene = parent != null ? parent.gameObject.scene : SceneManager.GetActiveScene();
            GameObjectInjector.InjectRecursive(instance.gameObject, GetContainer(scene));
        }

        private void OnSceneContainerBuilding(Scene scene, ContainerBuilder builder)
        {
            builder.OnContainerBuilt += container => _containersByScene[scene] = container;
        }

        private void OnSceneUnloaded(Scene scene)
        {
            _containersByScene.Remove(scene);
        }

        private Container GetContainer(Scene scene)
        {
            return _containersByScene.TryGetValue(scene, out Container sceneContainer) ? sceneContainer : _rootContainer;
        }

        private Transform GetInactiveParent()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (_inactiveParent == null)
            {
                GameObject holder = new GameObject("Prefab Factory");
                holder.hideFlags = HideFlags.HideInHierarchy;
                holder.SetActive(false);
                _inactiveParent = holder.transform;
            }

            // Unparented objects stay in this parent's scene, so it has to be the active one
            if (_inactiveParent.gameObject.scene != activeScene)
            {
                SceneManager.MoveGameObjectToScene(_inactiveParent.gameObject, activeScene);
            }

            return _inactiveParent;
        }
    }
}
