using System;

namespace Assets.Scripts.Tools.Base
{
    public abstract class FactoryObject<TInstance, TData>
        where TInstance : FactoryObject<TInstance, TData>
    {
        public static TInstance Create(TData data)
        {
            return Activator.CreateInstance(typeof(TInstance), data) as TInstance;
        }
    }
}
