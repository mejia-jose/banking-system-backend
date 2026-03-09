using Microsoft.Extensions.Logging;
using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Ports;
using BankingSystem.Accounts.Domain.Errors;

namespace BankingSystem.Accounts.Application.UseCases.GetBalance;

public class GetBalanceUseCase : IGetBalanceUseCase
{
    private readonly IAccountRepository _accountRepository;
    private readonly ILogger<GetBalanceUseCase> _logger;

    public GetBalanceUseCase(IAccountRepository accountRepository, ILogger<GetBalanceUseCase> logger)
    {
        _accountRepository = accountRepository;
        _logger = logger;
    }

    public async Task<Result<GetBalanceResult>> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(AccountErrors.GetBalanceConsulting, userId);

        var balanceResult = await _accountRepository.GetBalanceByUserIdAsync(userId, cancellationToken);

        if (!balanceResult.IsSuccess)
        {
            _logger.LogWarning(AccountErrors.GetBalanceError, userId, balanceResult.Error);
            return Result<GetBalanceResult>.Failure(balanceResult.Error);
        }

        _logger.LogInformation(AccountErrors.GetBalanceSuccess, userId);
        
        return Result<GetBalanceResult>.Success(new GetBalanceResult(balanceResult.Value));
    }
}
