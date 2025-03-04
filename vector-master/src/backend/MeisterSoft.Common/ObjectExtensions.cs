using System;
using System.Linq;

namespace MeisterSoft.Common
{
    public static class ObjectExtensions
    {
        public static TResult GetPropertyValue<TResult>(this object obj, string propertyName)
        {
            Type propertyType = typeof(TResult);
            Type valueType = obj.GetType();

            var property = valueType
                .GetProperties()
                .FirstOrDefault(p => p.Name == propertyName && p.PropertyType == propertyType);

            if (property == null)
                throw new Exception($"Property with Name='{propertyName}' and PropertyType='{propertyType}' " +
                    $"not found in '{valueType}' class");

            return (TResult)property.GetValue(obj);
        }
    }
}
