using BankingSystem.Identity.Domain.Common;

public static class IdentityErrors
{
    private const string Prefix = "Identity.";
    public static readonly Error EmailRequired = new(Prefix + "EmailRequired", "El correo electrónico es obligatorio.");
    public static readonly Error PasswordRequired = new(Prefix + "PasswordRequired", "La contraseña es obligatoria.");
    public static readonly Error FullNameRequired = new(Prefix + "FullNameRequired", "El nombre completo es obligatorio.");
    public static readonly Error EmailInvalid = new(Prefix + "EmailInvalid", "El formato del correo electrónico no es válido.");
    public static readonly Error PasswordInvalid = new(Prefix + "PasswordInvalid", "La contraseña debe tener al menos 8 caracteres, una mayúscula, una minúscula y un número.");
    public static readonly Error FullNameInvalid = new(Prefix + "FullNameInvalid", "El nombre completo debe tener al menos 3 caracteres.");
    public static readonly Error UserAlreadyExists = new(Prefix + "UserAlreadyExists", "El usuario ya se encuentra registrado en el sistema.");
    public static readonly Error InvalidCredentials = new(Prefix + "InvalidCredentials", "Las credenciales proporcionadas son incorrectas.");
    public static readonly Error UserNotFound = new(Prefix + "UserNotFound", "El usuario no se encuentra registrado en el sistema.");
    public static readonly Error DatabaseError = new(Prefix + "DatabaseError", "Ocurrió un error inesperado al guardar la información del usuario.");

    /** Errores de base de datos **/
    public static readonly string CriticalError = "Ocurrió un error inesperado al guardar la información del usuario.";
    public static readonly string EmailDatabaseError = "Error al intentar registrar el email {Email}";

    /** Mensajes de log para el caso de uso de LoginUser **/
    public const string LoginStarted = "Iniciando proceso de login para: {Email}";
    public const string LoginUserNotFound = "Login fallido: Usuario no encontrado para el correo electrónico: {Email}";
    public const string LoginInvalidPassword = "Login fallido: Contraseña incorrecta para el correo electrónico: {Email}";
    public const string LoginSuccess = "Sessión iniciada correctamente: {Email}";

    /** Mensajes de log para el caso de uso de RegisterUser **/
    public const string RegisterUserAlreadyExists = "El correo electrónico ya está registrado: {Email}";
    public const string RegisterUserInvalidPassword = "La contraseña no cumple con los requisitos de seguridad.";
    public const string RegisterUserCreationFailed = "La creación del usuario falló: {Error}";
    public const string RegisterUserSuccess = "Usuario registrado exitosamente. ID: {Id}";

    /** Mensajes de log para el Repositorio de IdentityUser **/
    public const string IdentityRepoUpdateError = "Error al actualizar el usuario {Email}";
    public const string IdentityRepoUpdateCriticalError = "Error crítico al actualizar el usuario {Email}";
}