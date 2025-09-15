using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PlanetCoreNative.Shared.CodeBase.Extensions
{
    public static class MultiObjects
    {
        public enum CopyPropertiesToPropertiesTypes
        {
            ValueTypes,
            ValueTypesWithString,
            ReferenceTypes,
            All
        }
        private enum PropertiesFilterCondition
        {
            CanRead,
            CanWrite,
            All
        }
        private static IEnumerable<System.Reflection.PropertyInfo> GetProperties<T>(T item, PropertiesFilterCondition condition, CopyPropertiesToPropertiesTypes propertiesTypes, List<string> excludePropertiesNames)
        {
            var properties = typeof(T).GetProperties().AsEnumerable();

            if (condition == PropertiesFilterCondition.CanRead)
                properties = properties.Where(p => p.CanRead);
            else if (condition == PropertiesFilterCondition.CanWrite)
                properties = properties.Where(p => p.CanWrite);

            if (propertiesTypes == CopyPropertiesToPropertiesTypes.ValueTypes)
                properties = properties.Where(p => p.PropertyType.IsValueType);
            else if (propertiesTypes == CopyPropertiesToPropertiesTypes.ValueTypesWithString)
                properties = properties.Where(p => p.PropertyType.IsValueType || p.PropertyType.FullName == "System.String");
            else if (propertiesTypes == CopyPropertiesToPropertiesTypes.ReferenceTypes)
                properties = properties.Where(p => !p.PropertyType.IsValueType);

            if (excludePropertiesNames != null)
            {
                var loweredExcludePropertiesNames = excludePropertiesNames.ConvertAll(i => i.ToLower());
                properties = properties.Where(p => !loweredExcludePropertiesNames.Contains(p.Name.ToLower()));
            }

            return properties;
        }
        public static void CopyPropertiesTo<T, TU>(this T source, TU destination, CopyPropertiesToPropertiesTypes propertiesTypes)
        {
            source.CopyPropertiesTo(destination, propertiesTypes, null);
        }
        public static void CopyPropertiesTo<T, TU>(this T source, TU destination, CopyPropertiesToPropertiesTypes propertiesTypes, List<string> excludePropertiesNames)
        {
            var sourceProperties = GetProperties(source, PropertiesFilterCondition.CanRead, propertiesTypes, excludePropertiesNames);
            var destinationProperties = GetProperties(destination, PropertiesFilterCondition.CanWrite, propertiesTypes, excludePropertiesNames);

            foreach (var sourceProp in sourceProperties)
            {
                var destProp = destinationProperties.FirstOrDefault(x => x.Name == sourceProp.Name);
                if (destProp != null)
                    destProp.SetValue(destination, sourceProp.GetValue(source, null), null);
            }
        }
        public static bool HasChanges<T, TU>(this T checkObject, TU originalObject, CopyPropertiesToPropertiesTypes propertiesTypes)
        {
            return checkObject.HasChanges(originalObject, propertiesTypes, null);
        }
        public static bool HasChanges<T, TU>(this T checkObject, TU originalObject, CopyPropertiesToPropertiesTypes propertiesTypes, List<string> excludePropertiesNames)
        {
            var checkProperties = GetProperties(checkObject, PropertiesFilterCondition.CanRead, propertiesTypes, excludePropertiesNames);
            var originalProperties = GetProperties(originalObject, PropertiesFilterCondition.CanWrite, propertiesTypes, excludePropertiesNames);

            foreach (var newProp in checkProperties)
            {
                var originalProp = originalProperties.FirstOrDefault(x => x.Name == newProp.Name);

                if (originalProp != null)
                {
                    // types must be dynamic to automatically unbox values, otherwise both variables will have type object and will not evaluate equality correctly
                    dynamic newValue = newProp.GetValue(checkObject, null);
                    dynamic originalValue = originalProp.GetValue(originalObject, null);
                    if (newValue != originalValue)
                        return true;

                }
            }

            return true;
        }
    }
}
