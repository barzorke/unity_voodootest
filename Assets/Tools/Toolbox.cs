using System;
using UnityEngine;
using System.Collections;

namespace Tools
{
    public static class Toolbox
    {
        public static int ModuloFullCircle(int value, int maxValue)
        {
            return (value % maxValue + maxValue) % maxValue;
        }

        public static T IterateEnum<T>(T myEnum) where T : Enum
        {
            T[] allEnums = (T[])Enum.GetValues(typeof(T)); ;

            for (int i = 0; i < allEnums.Length; ++i)
            {
                if (allEnums[i].CompareTo(myEnum) == 0)
                    return allEnums[(i + 1) % allEnums.Length];
            }

            Debug.LogError("Enum not found");
            return myEnum;
        }

        public static T GetRandomElement<T>(T[] element)
        {
            return element[UnityEngine.Random.Range(0, element.Length - 1)];
        }
    }
}
    
