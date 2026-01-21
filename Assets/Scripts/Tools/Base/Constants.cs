using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Assets.Scripts.Tools.Base
{
    public static class Constants
    {
        public const int Zero = 0;
        public const int One = 1;
        public const int Two = 2;
        public const int CompareAccuracy = 10;
        public const int FullCircleDegrees = 360;
        public const int Hundred = 100;
        public const string LeaderboardName = "TimeLeaderboard";

        public static float PercentToMultiplier(float value, float from = 100)
        {
            if (value < Zero || from < Zero)
            {
                throw new ArgumentOutOfRangeException();
            }

            return value / from;
        }

        public static float PercentToMultiplier(int value, float from = 100)
        {
            if (value < Zero || from < Zero)
            {
                throw new ArgumentOutOfRangeException();
            }

            return value / from;
        }

        public static IEnumerable<T> GetEnums<T>()
            where T : Enum
        {
            return Enum.GetValues(typeof(T)).Cast<T>();
        }

        public static IEnumerable<Type> GetSubclases<T>()
        {
            static bool Predicate(Type type)
            {
                return type.IsAbstract == false && type.IsSubclassOf(typeof(T));
            }

            return Assembly.GetAssembly(typeof(T))
                .GetTypes()
                .Where(Predicate);
        }

        public static TEnum GetCoincidence<TEnum>(Type type)
            where TEnum : Enum
        {
            foreach (TEnum @enum in GetEnums<TEnum>())
            {
                if (type.Name == @enum.ToString())
                {
                    return @enum;
                }
            }

            return default;
        }
    }
}
