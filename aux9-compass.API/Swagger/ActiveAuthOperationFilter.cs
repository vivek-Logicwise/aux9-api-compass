using aux9_compass.API.Auth;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace aux9_compass.API.Swagger
{
    public sealed class ActiveAuthOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var hasActiveAuth = context.MethodInfo
                .GetCustomAttributes(true)
                .OfType<ActiveAuthAttribute>()
                .Any();

            if (!hasActiveAuth)
            {
                return;
            }

            operation.Description = string.IsNullOrWhiteSpace(operation.Description)
                ? "Requires ActiveAuth authorization."
                : operation.Description + " Requires ActiveAuth authorization.";
        }
    }
}
