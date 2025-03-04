using System;
using System.Linq;
using System.Net.Http;
using System.Reflection;

namespace MeisterSoft.Common.IntegrationTests
{
    public abstract class BaseClientsWrapper
    {
        protected BaseClientsWrapper(HttpClient client, ITestLogger testLogger, ActIndicator actIndicator)
        {
            Type baseClientType = typeof(BaseClient);

            var properties = GetType()
                .GetProperties()
                .Where(p => p.PropertyType.BaseType == baseClientType)
                .ToArray();

            var fields = GetType()
                .GetRuntimeFields()
                .ToArray();

            var httpClientFacade = new HttpClientFacade(client, testLogger, actIndicator);
            foreach (var property in properties)
            {
                var propertyValue = Activator.CreateInstance(property.PropertyType,
                    new object[] { httpClientFacade });

                var field = fields.FirstOrDefault(f => f.Name == $"<{property.Name}>k__BackingField");

                if (field == null)
                    throw new Exception($"BackingField by propertyName='{property.Name}' not found");

                field.SetValue(this, propertyValue);
            }
        }
    }
}
