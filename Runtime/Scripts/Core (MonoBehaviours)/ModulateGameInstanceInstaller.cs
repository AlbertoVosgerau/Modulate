using System;
using System.Collections.Generic;
using System.Linq;
using Reflex.Core;
using Reflex.Enums;
using Reflex.Injectors;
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
            RegisterAllFactories(containerBuilder);
        }

        private void RegisterAllManagers(ContainerBuilder containerBuilder)
        {
            foreach (Type concreteType in _featureToggleAsset.ManagerTypes)
            {
                if (!_featureToggleAsset.IsEnabled(concreteType))
                {
                    continue;
                }

                List<Type> contracts = ReflectionUtility.GetContracts(concreteType);
                contracts.Add(concreteType);
                contracts.Add(typeof(IManager));
                RegisterSingleton(containerBuilder, concreteType, contracts);
            }
        }

        private void RegisterAllFactories(ContainerBuilder containerBuilder)
        {
            foreach (Type concreteType in ReflectionUtility.GetAllFactoryTypes())
            {
                List<Type> contracts = ReflectionUtility.GetContracts(concreteType);
                contracts.Add(concreteType);
                RegisterSingleton(containerBuilder, concreteType, contracts);
            }
        }

        // RegisterFactory stores the instance before filling its [Inject] fields, so two managers can inject each other.
        // RegisterType does it the other way around and would recurse until the editor crashes.
        private static void RegisterSingleton(ContainerBuilder containerBuilder, Type concreteType, List<Type> contracts)
        {
            containerBuilder.RegisterFactory(
                container => ConstructorInjector.Construct(concreteType, container),
                concreteType,
                contracts.ToArray(),
                Lifetime.Singleton,
                Resolution.Eager
            );
        }

        public List<Type> Refresh()
        {
            return _featureToggleAsset.Refresh();
        }
    }
}