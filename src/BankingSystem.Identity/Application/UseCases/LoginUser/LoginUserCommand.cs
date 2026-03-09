namespace BankingSystem.Identity.Application.Users.LoginUser;

/** DTO que representa los datos de entrada para el caso de uso de inicio de sesión **/
public record LoginUserCommand(string Email, string Password);
