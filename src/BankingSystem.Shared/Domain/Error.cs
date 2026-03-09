namespace BankingSystem.Shared.Domain;

public record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("Error.NullValue", "El valor no puede ser nulo.");
    public static readonly Error InternalServerError = new("Error.InternalServerError", "Ocurrió un error interno en el servidor. Por favor, intente de nuevo más tarde.");
}