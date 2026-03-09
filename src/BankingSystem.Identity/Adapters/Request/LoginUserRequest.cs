namespace BankingSystem.Identity.Adapters.Request;

/** DTO que representa el JSON que recibe el endpoint de Login **/
public record LoginUserRequest(string Email, string Password);
