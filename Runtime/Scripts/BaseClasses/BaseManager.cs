using System;
using System.Collections.Generic;
using System.Reflection;
using R3;
using UnityEngine;

namespace DandyDino.Modulate
{
    [Serializable]
    public abstract class BaseManager<TView> : IManager where TView : IView
    {
        protected TView View => _views.Count > 0 ? _views[0] : default;
        public Type ViewType => typeof(TView);
        protected readonly List<TView> _views = new();

        public bool IsSingleton { get; }
        public int Order { get; }

        protected DisposableBag _disposable;

        protected BaseManager()
        {
            ManagerAttribute attribute = GetType().GetCustomAttribute<ManagerAttribute>();
            IsSingleton = attribute?.IsSingleton ?? true;
            Order = attribute?.Order ?? 0;

            EventBus<RegisterViewEvt>.AsObservable()
                .Subscribe(OnRegisterView)
                .AddTo(ref _disposable);

            EventBus<UnRegisterViewEvt>.AsObservable()
                .Subscribe(OnUnregisterView)
                .AddTo(ref _disposable);
        }

        private void OnRegisterView(RegisterViewEvt evt)
        {
            if (evt.view is not TView view) return;
            if (IsSingleton && _views.Count > 0)
            {
                (view as MonoBehaviour).DestroySelf();
                return;
            }
            _views.Add(view);
        }

        private void OnUnregisterView(UnRegisterViewEvt evt)
        {
            if (evt.view is TView view)
            {
                _views.Remove(view);
            }
        }

        public virtual void Dispose() => _disposable.Dispose();

        /// <summary>Set this manager up here. Dependencies are injected, but other managers may not be ready yet.</summary>
        public virtual void Awake() { }

        /// <summary>Every manager has finished Awake, so it's safe to call them and raise events.</summary>
        public virtual void Start() { }
        public virtual void PreUpdate() { }

        public virtual void Update() { }
        public virtual void LateUpdate() { }
        public virtual void FixedUpdate() { }
    }
}