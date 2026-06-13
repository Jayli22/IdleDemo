using System;
using UnityEngine;

namespace IdleDemo.UI
{
    internal static class RuntimeUiPrefabGuard
    {
        public static T Require<T>(T component, string prefabName, string fieldName) where T : UnityEngine.Object
        {
            if (component == null)
            {
                throw new InvalidOperationException(prefabName + " prefab binding is incomplete: " + fieldName + ".");
            }

            return component;
        }
    }
}
