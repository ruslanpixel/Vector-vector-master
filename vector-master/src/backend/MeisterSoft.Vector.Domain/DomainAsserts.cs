using System;
using System.Collections.Generic;
using System.Linq;
using MeisterSoft.Vector.Domain.Exceptions;

namespace MeisterSoft.Vector.Domain
{
    public static class DomainAsserts
    {
        public static void NotNull(object obj)
        {
            if (obj == null)
                throw new ArgumentNullException();
        }

        public static void Included(object property)
        {
            if (property == null)
                throw new NotIncludedException();

            //todo: сделать отдельный метод
            //if (property is IEnumerable<object> properties)
            //{
            //    if (properties.All(p => p == null))
            //        throw new NotIncludedException();
            //}
        }

        public static void EnumDefined<T>(T status)
        {
            if (Enum.IsDefined(typeof(T), status) == false)
                throw new Exception("Enum is not defined!");
        }
    }
}
