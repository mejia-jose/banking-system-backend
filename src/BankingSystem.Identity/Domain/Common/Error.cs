namespace BankingSystem.Identity.Domain.Common;

public record Error(string Code, string Message) : 
BankingSystem.Shared.Domain.Error(Code, Message);