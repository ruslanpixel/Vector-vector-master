using System;

namespace MeisterSoft.Vector.Api.Infrastructure.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = false)]
    public sealed class LicenseRequiredAttribute : Attribute
    {

    }
}