using BankingSystem.Accounts.Domain.Common;

namespace BankingSystem.Accounts.Domain.Errors;

/** Clase estática que contiene los errores de dominio para la entidad Account **/
public static class AccountErrors
{
    public static readonly Error InvalidInitialBalance = new(
        "Account.InvalidInitialBalance", 
        "El balance inicial no puede ser negativo.");

    public static readonly Error AccountBlocked = new(
        "Account.AccountBlocked", 
        "La cuenta está bloqueada y no permite transacciones.");
        
    public static readonly Error AccountInactive = new(
        "Account.AccountInactive", 
        "La cuenta está inactiva.");
        
    public static readonly Error InvalidDeposit = new(
        "Account.InvalidDeposit", 
        "El monto de depósito debe ser mayor a cero.");

    public static readonly Error DatabaseError = new(
        "Account.DatabaseError", 
        "Ocurrió un error al acceder a la base de datos.");

    public static readonly Error ConcurrencyError = new(
        "Account.ConcurrencyError", 
        "El saldo de la cuenta ha sido modificado por otra transacción. Por favor, reintente.");

    public static readonly Error AlreadyExists = new(
        "Account.AlreadyExists", 
        "El número de cuenta ya está en uso.");

    public static readonly Error InsufficientFunds = new(
        "Account.InsufficientFunds", 
        "No tienes fondos suficientes.");

    public static readonly Error Unauthorized = new(
        "Security.Unauthorized", 
        "User token no contiene un UserId válido o no tienes permisos.");

    public static readonly Error UnauthorizedAccess = new(
        "Security.Unauthorized", 
        "No tienes permisos sobre esta cuenta.");

    /** Mensajes de log para el caso de uso de Depósito **/
    public const string DepositAccountNotFound = "Depósito fallido: No se encontró la cuenta número {AccountNumber}";
    public const string DepositSecurityWarning = "El usuario {UserId} intentó depositar en la cuenta de otro usuario {OwnerId}";
    public const string DepositInvalidAttempt = "Intento de depósito inválido en cuenta el número de {AccountNumber}: {Error}";
    public const string DepositTransactionEntityError = "Fallo al crear el registro de la transacción para un depósito en la cuenta {AccountNumber}";
    public const string DepositTransactionSaveError = "Fallo al al guardar la información de transacción de un depósito para la cuenta {AccountNumber}";
    public const string DepositCriticalUpdateError = "Fallo crítico: No se posible actualizar la cuenta después del depósito: Numero de cuenta {AccountNumber}";
    public const string DepositSuccessInfo = "El depósito se realizo exitosomente con un valor de {Amount} en cuenta {AccountNumber}. TX: {TxId}";

    /** Mensajes de log para el caso de uso de  GetBalance **/
    public const string GetBalanceConsulting = "Se obtiene el saldo para el usuario UserId: {UserId}";
    public const string GetBalanceError = "No se pudo obtener el saldo del UserId: {UserId}. Razón: {Error}";
    public const string GetBalanceSuccess = "Saldo obtenido exitosamente para UserId: {UserId}";

    /** Mensajes de log para el caso de uso de GetHistory **/
    public const string GetHistoryConsulting = "Se obtiene el historial de transacciones para el usuario UserId: {UserId}";
    public const string GetHistoryError = "Ocurrió un error al obtener historial de transacciones del usuario: {UserId}. Error: {Error}";
    public const string GetHistorySuccess = "Historial de transacciones obtenido exitosamente con un número de {Count} transacciones para el usuario {UserId}";

    /** Mensajes de log para el caso de uso de GetAccountDetails **/
    public const string GetAccountDetailsConsulting = "Se obtienen los detalles de cuenta para el usuario UserId: {UserId}";
    public const string GetAccountDetailsError = "No se encontró la información de la cuenta para el usuario UserId: {UserId}";
    public const string GetAccountDetailsSuccess = "Se obtienen los detalles de cuenta para el usuario UserId: {UserId}";

    /** Mensajes de log para el caso de uso de OpenAccount **/
    public const string OpenAccountAlreadyExists = "El número de cuenta {AccountNumber} ya existe";
    public const string OpenAccountCreationFailed = "La creación de la cuenta gener un erro y no posible su creación: {Error}";
    public const string OpenAccountPersistenceError = "Ocurrión un error al registrar la información de la cuenta número {AccountNumber}";
    public const string OpenAccountSuccess = "La cuenta fue creada exitosamente. ID: {Id}";

    /** Errores y Mensajes para el Repositorio de Cuentas **/
    public static Error AccountByNumberNotFound(string number) => new("Account.NotFound", $"No se encontró la cuenta con el número {number}.");
    public static Error AccountByUserIdNotFound(Guid userId) => new("Account.NotFound", $"No se encontró la cuenta para el usuario  con el ID: {userId}.");
    public static Error AccountForDepositNotFound(string number) => new("Account.NotFound", $"No se encontró la cuenta con el número {number} para depósito.");
    public static readonly Error TransferAccountsNotFound = new("Transfer.AccountNotFound", "Cuentas no encontradas.");

    public const string AccountRepoCreateError = "Error al crear la cuenta en la base de datos.";
    public const string AccountRepoGetByNumberError = "Error al consultar la cuenta por número {AccountNumber}.";
    public const string AccountRepoGetByUserIdError = "Error al consultar la cuenta para el usuario {UserId}.";
    public const string AccountRepoGetBalanceError = "Error al consultar el saldo para el usuario {UserId}.";
    public const string AccountRepoUpdateConcurrencyWarning = "Conflicto de concurrencia al actualizar la cuenta {AccountId}.";
    public const string AccountRepoUpdateError = "Error al actualizar la cuenta en la base de datos.";
    public const string AccountRepoDepositError = "Error al depositar {Amount} en la cuenta {AccountNumber}.";
    public const string AccountRepoTransferConcurrencyWarning = "Conflicto de concurrencia al transferir entre {Source} y {Destination}.";
    public const string AccountRepoTransferError = "Error al transferir {Amount} de {Source} a {Destination}.";
    public const string AccountRepoSaveConcurrencyWarning = "Error de concurrencia al guardar cambios.";
    public const string AccountRepoSaveError = "Error crítico al guardar cambios en la base de datos.";

    /** Mensajes de log para el Repositorio de Transacciones **/
    public const string TransactionRepoCreateError = "Error al crear el registro histórico de transacción en la base de datos.";
    public const string TransactionRepoGetHistoryError = "Error obteniendo el historial de transacciones para el usuario {UserId}.";
}
