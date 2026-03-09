using BankingSystem.Shared.Domain;
using Microsoft.AspNetCore.Http;

namespace BankingSystem.Shared.Infrastructure.Responses;

/** Envoltura estándar para respuestas exitosas **/
public class ApiResponse<T>
{
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }

    public ApiResponse(T data, string message = "Operación exitosa.")
    {
        Data = data;
        Message = message;
    }
}

/** Envoltura estándar para respuestas de error, alineada con el Result pattern **/
public class ApiErrorResponse
{
    public ErrorDetail Error { get; init; }
    
    /** Código de estado HTTP derivado del error de dominio **/
    public int StatusCode { get; init; }

    public ApiErrorResponse(BankingSystem.Shared.Domain.Error error)
    {
        Error = new ErrorDetail 
        { 
            Code = error.Code, 
            Message = error.Message 
        };
        
        StatusCode = MapToStatusCode(error.Code);
    }

    private static int MapToStatusCode(string errorCode)
    {
        if (string.IsNullOrEmpty(errorCode)) return StatusCodes.Status200OK;

        // Mapeo centralizado de códigos de dominio a HTTP Status Codes
        return errorCode switch
        {
            var code when code.Contains("NotFound") || code.Contains("NotExists") => StatusCodes.Status404NotFound,
            var code when code.Contains("Unauthorized") || code.Contains("InvalidCredentials") => StatusCodes.Status401Unauthorized,
            var code when code.Contains("Forbidden") || code.Contains("Blocked") || code.Contains("Inactive") || code.Contains("Security") => StatusCodes.Status403Forbidden,
            var code when code.Contains("AlreadyExists") || code.Contains("Conflict") || code.Contains("Concurrency") => StatusCodes.Status409Conflict,
            var code when code.Contains("Invalid") || code.Contains("Required") || code.Contains("Insufficient") || code.Contains("BadRequest") => StatusCodes.Status400BadRequest,
            var code when code.Contains("Internal") || code.Contains("Database") || code.Contains("Error") => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest // Default para errores de negocio
        };
    }

    public class ErrorDetail
    {
        public string Code { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
    }
}
