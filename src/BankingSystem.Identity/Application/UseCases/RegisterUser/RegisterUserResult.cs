namespace BankingSystem.Identity.Application.Users.RegisterUser;

public record RegisterUserResult(
    Guid Id,
    string FullName,
    string Email,
    DateTime CreatedAt
);
