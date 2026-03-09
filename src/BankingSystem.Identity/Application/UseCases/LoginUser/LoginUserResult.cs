namespace BankingSystem.Identity.Application.Users.LoginUser;

public record LoginUserResult(
    string Token,
    bool IsLogin,
    string Email,
    string FullName
);
