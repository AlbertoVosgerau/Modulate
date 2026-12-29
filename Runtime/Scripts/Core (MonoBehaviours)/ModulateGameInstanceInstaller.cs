using System;
using System.Collections.Generic;
using System.Linq;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using UnityEngine.Serialization;
using Resolution = Reflex.Enums.Resolution;

namespace DandyDino.Modulate
{
    public class ModulateGameInstanceInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private FeatureToggleAsset _featureToggleAsset;

        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            _featureToggleAsset = Resources.Load<FeatureToggleAsset>("Feature ToggleAsset");
            Refresh();
            RegisterAllManagers(containerBuilder);
        }

        private void RegisterAllManagers(ContainerBuilder containerBuilder)
        {
            foreach (Type concreteType in _featureToggleAsset.ManagerTypes)
            {
                if (!_featureToggleAsset.IsEnabled(concreteType))
                {
                    continue;
                }

                containerBuilder.RegisterType(
                    concreteType,
                    new[] { concreteType, typeof(IManager) },
                    Lifetime.Singleton,
                    Resolution.Eager
                );
            }
        }

        public List<Type> Refresh()
        {
            return _featureToggleAsset.Refresh();
        }
    }
}