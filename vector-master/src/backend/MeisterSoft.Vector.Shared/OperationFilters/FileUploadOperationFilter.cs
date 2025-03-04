using System.Linq;

using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MeisterSoft.Vector.Shared.OperationFilters
{
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(Operation operation, OperationFilterContext context)
        {
            if (operation.Consumes.Contains("multipart/form-data"))
            {
                var paramsToDelete = operation.Parameters.Where(x => x.In == "formData").ToArray();
                foreach (var param in paramsToDelete)
                {
                    operation.Parameters.Remove(param);
                }

                operation.Parameters.Add(new NonBodyParameter
                {
                    Name = "file",
                    In = "formData",
                    Description = "Upload File",
                    Required = true,
                    Type = "file"
                });
            }
        }
    }
}
