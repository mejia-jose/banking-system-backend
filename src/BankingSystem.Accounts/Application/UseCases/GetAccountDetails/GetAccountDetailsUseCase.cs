using Microsoft.Extensions.Logging;
using BankingSystem.Accounts.Domain.Common;
using BankingSystem.Accounts.Domain.Ports;
using BankingSystem.Accounts.Domain.Errors;
using BankingSystem.Accounts.Application.UseCases.GetHistory;

namespace BankingSystem.Accounts.Application.UseCases.GetAccountDetails;

/** 
 * Caso de uso que orquesta la obtención de información de cuenta, saldo y transacciones recientes 
 * para proveer una respuesta única de detalles de cuenta.
 **/
public class GetAccountDetailsUseCase : IGetAccountDetailsUseCase
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ILogger<GetAccountDetailsUseCase> _logger;

    public GetAccountDetailsUseCase(
        IAccountRepository accountRepository, 
        ITransactionRepository transactionRepository,
        ILogger<GetAccountDetailsUseCase> logger)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _logger = logger;
    }

    public async Task<Result<GetAccountDetailsResult>> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(AccountErrors.GetAccountDetailsConsulting, userId);

        /** Se obtiene la cuenta del usuario **/
        var accountResult = await _accountRepository.GetByUserIdAsync(userId, cancellationToken);
        if (!accountResult.IsSuccess)
        {
            _logger.LogWarning(AccountErrors.GetAccountDetailsError, userId);
            return Result<GetAccountDetailsResult>.Failure(accountResult.Error);
        }

        var account = accountResult.Value;

        /** Obtiene el historial de transacciones recientes del usuario **/
        var historyResult = await _transactionRepository.GetHistoryByUserIdAsync(userId, cancellationToken);
        
        IEnumerable<TransactionDto> recentTransactions = new List<TransactionDto>();
        if (historyResult.IsSuccess)
        {
            recentTransactions = historyResult.Value
                .OrderByDescending(t => t.CreatedAt)
                .Take(10)
                .Select(t => new TransactionDto(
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
        }

        /** Se construye el resultado de detalles **/
        var details = new AccountDetails(
            account.AccountNumber,
            account.Balance,
            account.Status.ToString(),
            recentTransactions
        );

        _logger.LogInformation(AccountErrors.GetAccountDetailsSuccess, userId);
        
        return Result<GetAccountDetailsResult>.Success(new GetAccountDetailsResult(details));
    }
}
