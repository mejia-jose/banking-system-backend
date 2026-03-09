using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BankingSystem.Api.Infrastructure.Swagger;

/**
 * Filtro para Swagger que oculta parámetros específicos de la documentación UI.
 * Útil para parámetros que son inyectados por Filtros de Acción (como userId del JWT).
 */
public class SwaggerIgnoreParameterFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        /** Buscamos si alguno de los parámetros del método del controlador se llama "userId"
        * y lo removemos de la definición de Swagger porque se inyecta por el filtro RequireJwtUserId.
        **/
        var parametersToHide = context.MethodInfo.GetParameters()
            .Where(p => p.Name == "userId")
            .Select(p => p.Name)
            .ToList();

        if (parametersToHide.Any())
        {
            foreach (var parameterName in parametersToHide)
            {
                var parameter = operation.Parameters.FirstOrDefault(p => 
                    string.Equals(p.Name, parameterName, StringComparison.OrdinalIgnoreCase));
                
                if (parameter != null)
                {
                    operation.Parameters.Remove(parameter);
                }
            }
        }
    }
}
