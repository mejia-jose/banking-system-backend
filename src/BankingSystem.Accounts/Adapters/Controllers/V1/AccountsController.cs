using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;

using BankingSystem.Accounts.Application.UseCases.GetBalance;
using BankingSystem.Accounts.Application.UseCases.GetHistory;
using BankingSystem.Accounts.Application.UseCases.Transfer;
using BankingSystem.Accounts.Application.UseCases.Deposit;
using BankingSystem.Accounts.Application.UseCases.GetAccountDetails;

namespace BankingSystem.Accounts.Adapters.Controllers.V1;

using BankingSystem.Accounts.Adapters.Filters;
using BankingSystem.Shared.Infrastructure.Responses;

[ApiController]
[Tags("Gestión de cuentas y transacciones")]
[Route("api/v{version:apiVersion}/accounts")]
[ApiVersion("1.0")]
[Authorize]
public class AccountsController : ControllerBase
{
    private readonly IGetBalanceUseCase _getBalanceUseCase;
    private readonly IGetHistoryUseCase _getHistoryUseCase;
    private readonly ITransferUseCase _transferUseCase;
    private readonly IDepositUseCase _depositUseCase;
    private readonly IGetAccountDetailsUseCase _getAccountDetailsUseCase;

    public AccountsController(
        IGetBalanceUseCase getBalanceUseCase,
        IGetHistoryUseCase getHistoryUseCase,
        ITransferUseCase transferUseCase,
        IDepositUseCase depositUseCase,
        IGetAccountDetailsUseCase getAccountDetailsUseCase)
    {
        _getBalanceUseCase = getBalanceUseCase;
        _getHistoryUseCase = getHistoryUseCase;
        _transferUseCase = transferUseCase;
        _depositUseCase = depositUseCase;
        _getAccountDetailsUseCase = getAccountDetailsUseCase;
    }

    [HttpGet("balance")]
    [RequireJwtUserId]
    public async Task<IActionResult> GetBalance(CancellationToken cancellationToken, Guid userId)
    {
        var result = await _getBalanceUseCase.ExecuteAsync(userId, cancellationToken);

        if (!result.IsSuccess)
        {
            var errorResponse = new ApiErrorResponse(result.Error);
            return StatusCode(errorResponse.StatusCode, errorResponse);
        }

        return Ok(new ApiResponse<GetBalanceResult>(result.Value, "Saldo obtenido exitosamente."));
    }

    [HttpGet("history")]
    [RequireJwtUserId]
    public async Task<IActionResult> GetHistory(CancellationToken cancellationToken, Guid userId)
    {
        var result = await _getHistoryUseCase.ExecuteAsync(userId, cancellationToken);

        if (!result.IsSuccess)
        {
            var errorResponse = new ApiErrorResponse(result.Error);
            return StatusCode(errorResponse.StatusCode, errorResponse);
        }

        return Ok(new ApiResponse<GetHistoryResult>(result.Value, "Historial obtenido exitosamente."));
    }

    [HttpGet("details")]
    [RequireJwtUserId]
    public async Task<IActionResult> GetAccountDetails(CancellationToken cancellationToken, Guid userId)
    {
        var result = await _getAccountDetailsUseCase.ExecuteAsync(userId, cancellationToken);

        if (!result.IsSuccess)
        {
            var errorResponse = new ApiErrorResponse(result.Error);
            return StatusCode(errorResponse.StatusCode, errorResponse);
        }

        return Ok(new ApiResponse<GetAccountDetailsResult>(result.Value, "Detalles de cuenta obtenidos exitosamente."));
    }

    [HttpPost("transfer")]
    [RequireJwtUserId]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest body, CancellationToken cancellationToken, Guid userId)
    {
        var command = new TransferCommand(body.DestinationAccountNumber, body.Amount, HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown", Request.Headers["User-Agent"].ToString(), body.Description);
        
        var result = await _transferUseCase.ExecuteAsync(command, userId, cancellationToken);

        if (!result.IsSuccess)
        {
            var errorResponse = new ApiErrorResponse(result.Error);
            return StatusCode(errorResponse.StatusCode, errorResponse);
        }

        return Ok(new ApiResponse<TransferResult>(result.Value, "Transferencia realizada con éxito."));
    }

    [HttpPost("deposit")]
    [RequireJwtUserId]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest body, CancellationToken cancellationToken, Guid userId)
    {
        var command = new DepositCommand(
            body.AccountNumber, 
            body.Amount, 
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown", 
            Request.Headers["User-Agent"].ToString(),
            body.Description
        );
        
        var result = await _depositUseCase.ExecuteAsync(command, userId, cancellationToken);

        if (!result.IsSuccess)
        {
            var errorResponse = new ApiErrorResponse(result.Error);
            return StatusCode(errorResponse.StatusCode, errorResponse);
        }

        return Ok(new ApiResponse<DepositResult>(result.Value, "Depósito realizado con éxito."));
    }
}

// DTOs Requests (Evitan exponer los Records del Command directamente en la API si se desea, aunque se pueden usar directamente)
public record TransferRequest(string DestinationAccountNumber, decimal Amount, string Description);
public record DepositRequest(string AccountNumber, decimal Amount, string Description);
