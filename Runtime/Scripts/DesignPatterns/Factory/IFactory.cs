using UnityEngine.Scripting;

namespace DandyDino.Modulate
{
    /// <summary>Marks a class for automatic registration. Implement one of the generic versions instead.</summary>
    [RequireImplementors]
    public interface IFactory
    {
    }

    /// <summary>Makes a product that needs no input.</summary>
    public interface IFactory<out TProduct> : IFactory
    {
        TProduct Create();
    }

    /// <summary>Makes a product from what the caller knows, e.g. a loadout.</summary>
    public interface IFactory<in TInput, out TProduct> : IFactory
    {
        TProduct Create(TInput input);
    }
}
