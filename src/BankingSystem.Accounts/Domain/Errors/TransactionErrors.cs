using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Domain.Errors;

/** Clase estática que contiene los errores de dominio para la entidad Transaction **/
public static class TransactionErrors
{
    public static readonly Error InvalidAmount = new(
        "Transaction.InvalidAmount", 
        "El monto de la transacción debe ser mayor a cero.");

    public static readonly Error DatabaseError = new(
        "Transaction.DatabaseError", 
        "Ocurrió un error al acceder a la base de datos.");

    public static readonly Error TransferSameAccount = new(
        "Transfer.SameAccount", 
        "No puedes realizar una transferencia a la misma cuenta origen.");

    public static readonly Error TransferNotFound = new(
        "Transfer.NotFound", 
        "Una de las cuentas no fue encontrada.");

    /** Mensajes de log para el caso de uso de Transferencia **/
    public const string TransferSourceNotFound = "Usuario {UserId} intentó transferir pero no tiene una cuenta asociada.";
    public const string LogTransferSameAccount = "Intento de transferencia a la misma cuenta: {Source}";
    public const string TransferDestNotFound = "No se fue posible encontrar la cuenta de destino para transferencia: {Dest}";
    public const string TransferEntityError = "Fallo en la creación de entidades contables para la transferencia de {Source} a {Dest}";
    public const string TransferSuccess = "Transferencia de {Amount} completada desde {Source} hacia {Dest}";
}
