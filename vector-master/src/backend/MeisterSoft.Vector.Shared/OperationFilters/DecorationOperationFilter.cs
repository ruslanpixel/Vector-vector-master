using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;

namespace MeisterSoft.Vector.Shared.OperationFilters
{
    public class DecorationOperationFilter : IOperationFilter
    {
        public void Apply(Operation operation, OperationFilterContext context)
        {
            StringBuilder sb = new StringBuilder(context.ApiDescription.RelativePath);

            bool isParameter = false;
            for (int i = 0; i < sb.Length; i++)
            {
                if (sb[i] == '{')
                    isParameter = true;

                if (sb[i] == '}')
                    isParameter = false;

                if (isParameter)
                    continue;

                sb[i] = char.ToLower(sb[i]);
            }

            context.ApiDescription.RelativePath = sb.ToString();
        }
    }
}
