using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;

using BankingSystem.Identity.Application.Users.RegisterUser;
using BankingSystem.Identity.Application.Users.LoginUser;
using BankingSystem.Identity.Adapters.Request;
using BankingSystem.Identity.Application.Interfaces;
using BankingSystem.Shared.Infrastructure.Responses;

namespace BankingSystem.Identity.Adapters.Controllers.V1;

[ApiController]
[Tags("Gestión de usuarios")]
[Route("api/v{version:apiVersion}/users")]
[ApiVersion("1.0")]
public class IdentityUsersController : ControllerBase
{
    private readonly IUserRegistrationOrchestrator _registrationOrchestrator;
    private readonly LoginUserUseCase _loginUseCase;

    public IdentityUsersController(
        IUserRegistrationOrchestrator registrationOrchestrator,
        LoginUserUseCase loginUseCase)
    {
        _registrationOrchestrator = registrationOrchestrator;
        _loginUseCase = loginUseCase;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
    {
        var payload = new RegisterUserCommand(
            request.FullName, 
            request.Email, 
            request.Password
        );
        var result = await _registrationOrchestrator.RegisterUserAndOpenAccountAsync(payload);

        if (!result.IsSuccess)
        {
            var errorResponse = new ApiErrorResponse(result.Error);
            return StatusCode(errorResponse.StatusCode, errorResponse);
        }

        var response = new ApiResponse<RegisterUserResult>(result.Value, "Usuario y cuenta creados exitosamente.");
        return CreatedAtAction(nameof(Register), new { version = "1.0", id = result.Value.Id }, response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserRequest request)
    {
        var payload = new LoginUserCommand(
            request.Email, 
            request.Password
        );
        var result = await _loginUseCase.Execute(payload);

        if (!result.IsSuccess)
        {
            var errorResponse = new ApiErrorResponse(result.Error);
            return StatusCode(errorResponse.StatusCode, errorResponse);
        }

        return Ok(new ApiResponse<LoginUserResult>(result.Value, "Autenticación exitosa."));
    }
}