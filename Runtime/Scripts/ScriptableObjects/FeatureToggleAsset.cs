using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DandyDino.Modulate
{
    public class FeatureToggleAsset : ScriptableObject
    {
        private List<Type> _managerTypes = new();
        
        [SerializeField] private List<string> _knownManagers = new();
        [SerializeField] private List<string> _disabledManagers = new();

        // Types only: the DI container is what creates the managers
        public List<Type> ManagerTypes => _managerTypes;

        public bool IsEnabled(Type type) => !_disabledManagers.Contains(type.FullName);

        public void SetEnabled(Type type, bool enabled)
        {
            string name = type.FullName;
            if (enabled)
            {
                _disabledManagers.Remove(name);
            }
            else
            {
                if (!_disabledManagers.Contains(name)) _disabledManagers.Add(name);
            }
        }

        public List<Type> Refresh()
        {
            _managerTypes = ReflectionUtility.GetAllManagerTypes().ToList();

            _knownManagers ??= new List<string>();
            _disabledManagers ??= new List<string>();

            HashSet<string> validNames = new HashSet<string>(_managerTypes.Select(t => t.FullName));
            
            _knownManagers.RemoveAll(n => !validNames.Contains(n));
            _disabledManagers.RemoveAll(n => !validNames.Contains(n));

            foreach (Type type in _managerTypes)
            {
                string name = type.FullName;
                
                if (!_knownManagers.Contains(name))
                {
                    _knownManagers.Add(name);
                }
            }

            return _managerTypes;
        }
    }
}