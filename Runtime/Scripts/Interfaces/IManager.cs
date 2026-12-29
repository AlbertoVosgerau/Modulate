using System;
using UnityEngine.Scripting;

namespace DandyDino.Modulate
{
    // Managers are only found by reflection, so this keeps IL2CPP builds from stripping them
    [RequireImplementors]
    public interface IManager: IDisposable
    {
        Type ViewType { get; }
        bool IsSingleton { get; }
        int Order { get; }

        void Awake();
        void Start();
        void PreUpdate();
        void Update();
        void LateUpdate();
        void FixedUpdate();
        
    }
}