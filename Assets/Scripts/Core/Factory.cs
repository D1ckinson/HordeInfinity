using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Tools.Base;

namespace Assets.Scripts.Core
{
    public class Factory<TOut, TEnum, TData>
        where TEnum : Enum
    {
        private readonly Dictionary<TEnum, Func<TOut>> _createFunctions = new();

        public Factory(TData buffData)
        {
            buffData.ThrowIfNull();

            IEnumerable<TEnum> enums = Constants.GetEnums<TEnum>();
            IEnumerable<Type> subclasses = Constants.GetSubclases<TOut>();

            foreach (TEnum @enum in enums)
            {
                Type type = subclasses.Single(type => type.Name == @enum.ToString());
                _createFunctions.Add(@enum, () => (TOut)Activator.CreateInstance(type, buffData));
            }
        }

        public TOut Create(TEnum type)
        {
            return _createFunctions[type.ThrowIfNull()].Invoke();
        }
    }
}
