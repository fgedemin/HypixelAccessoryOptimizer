using System;
using System.Collections;
using System.Reflection;

namespace AccessoryReccomendator
{
    public static class Extensions
    {
        public static T Clone<T>(this T source, Type type) where T : class, IEnumerator
        {
            var sourceType = source.GetType().UnderlyingSystemType;
            var sourceTypeConstructor = sourceType.GetConstructor(new Type[] { type });
            var newInstance = sourceTypeConstructor.Invoke(new object[] { -2 }) as T;

            var nonPublicFields = source.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
            var publicFields = source.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
            foreach (var field in nonPublicFields)
            {
                var value = field.GetValue(source);
                field.SetValue(newInstance, value);
            }
            foreach (var field in publicFields)
            {
                var value = field.GetValue(source);
                field.SetValue(newInstance, value);
            }
            return newInstance;
        }
    }
}
