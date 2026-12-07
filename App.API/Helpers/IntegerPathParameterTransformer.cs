using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace App.API.Helpers;

public sealed class IntegerPathParameterTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (operation.Parameters is null)
        {
            return Task.CompletedTask;
        }

        foreach (var parameter in operation.Parameters)
        {
            if (parameter.In != ParameterLocation.Path || parameter.Schema is not OpenApiSchema schema)
            {
                continue;
            }

            var description = context.Description.ParameterDescriptions.FirstOrDefault(p =>
                p.Source == BindingSource.Path && p.Name == parameter.Name);
            var parameterType = description?.Type;

            if (parameterType != typeof(int) && parameterType != typeof(long))
            {
                continue;
            }

            // Swagger UI needs a single numeric type for integer route parameters.
            schema.Type = JsonSchemaType.Integer;
            schema.Format = parameterType == typeof(int) ? "int32" : "int64";
            schema.AnyOf = null;
            schema.Pattern = null;
        }

        return Task.CompletedTask;
    }
}
