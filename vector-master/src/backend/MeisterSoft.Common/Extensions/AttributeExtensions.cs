using System;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace MeisterSoft.Common.Extensions
{
    public static class AttributeExtensions
    {
        public static bool HasAttribute<T>(this ActionContext context) where T : Attribute
        {
            var methodInfo = (context.ActionDescriptor as ControllerActionDescriptor)?.MethodInfo;
            var declaringType = (context.ActionDescriptor as ControllerActionDescriptor)?.MethodInfo.DeclaringType;
            return HasAttribute<T>(methodInfo) || HasAttribute<T>(declaringType);
        }

        private static bool HasAttribute<T>(this MethodInfo methodInfo) where T : Attribute
        {
            return methodInfo.GetCustomAttributes(false).Any(a => a is T);
        }

        private static bool HasAttribute<T>(this ICustomAttributeProvider methodInfo) where T : Attribute
        {
            return methodInfo.GetCustomAttributes(false).Any(a => a is T);
        }
    }
}