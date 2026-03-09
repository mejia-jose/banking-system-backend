namespace BankingSystem.Identity.Adapters.Request;

public record RegisterUserRequest(
    string FullName,
    string Email,
    string Password
);