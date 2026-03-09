using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using BankingSystem.Accounts.Domain.Errors;

namespace BankingSystem.Accounts.Adapters.Filters;

/**
 * Filtro de Acción que actúa como un Decorador similar a Nest.js.
 * Verifica que el Token JWT tenga un UserId válido. 
 * Si es válido, inyecta mágicamente el valor en el parámetro 'userId' del endpoint.
 * Si es inválido, detiene la petición y retorna un 401 Unauthorized sin llegar al controlador.
 */
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireJwtUserIdAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var userIdString = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (!Guid.TryParse(userIdString, out var userId))
        {
            context.Result = new UnauthorizedObjectResult(AccountErrors.Unauthorized);
            return;
        }

        /** Se busca si en el endpoint de destino tiene un parámetro llamado "userId" **/
        var paramDesc = context.ActionDescriptor.Parameters.FirstOrDefault(p => p.Name == "userId" && p.ParameterType == typeof(Guid));
        
        if (paramDesc != null)
        {
            context.ActionArguments["userId"] = userId;
        }

        base.OnActionExecuting(context);
    }
}
