using System;

namespace DandyDino.Modulate
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ManagerAttribute : Attribute
    {
        public bool IsSingleton { get; }
        
        /// <summary>Lower runs first, in every step from Awake to LateUpdate.</summary>
        public int Order { get; }

        public ManagerAttribute(bool isSingleton = true, int order = 0)
        {
            IsSingleton = isSingleton;
            Order = order;
        }
    }
}