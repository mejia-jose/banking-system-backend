using Microsoft.Extensions.Logging;
using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Ports;
using BankingSystem.Accounts.Domain.Errors;

namespace BankingSystem.Accounts.Application.UseCases.GetHistory;

public class GetHistoryUseCase : IGetHistoryUseCase
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ILogger<GetHistoryUseCase> _logger;

    public GetHistoryUseCase(ITransactionRepository transactionRepository, ILogger<GetHistoryUseCase> logger)
    {
        _transactionRepository = transactionRepository;
        _logger = logger;
    }

    public async Task<Result<GetHistoryResult>> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(AccountErrors.GetHistoryConsulting, userId);

        var historyResult = await _transactionRepository.GetHistoryByUserIdAsync(userId, cancellationToken);

        if (!historyResult.IsSuccess)
        {
            _logger.LogWarning(AccountErrors.GetHistoryError, userId, historyResult.Error);
            return Result<GetHistoryResult>.Failure(historyResult.Error);
        }

        var transactions = historyResult.Value.Select(t => new TransactionDto(
            t.Id,
            t.Type.ToString(),
            t.Amount,
            t.PreviousBalance,
            t.NewBalance,
            t.Description,
            t.Currency.ToString(),
            t.CreatedAt,
            t.TargetUserId,
            t.TargetAccountNumber,
            t.NewBalance > t.PreviousBalance
        ));

        _logger.LogInformation(AccountErrors.GetHistorySuccess, transactions.Count(), userId);
        
        return Result<GetHistoryResult>.Success(new GetHistoryResult(transactions));
    }
}
