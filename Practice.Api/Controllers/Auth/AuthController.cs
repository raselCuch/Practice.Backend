using Microsoft.AspNetCore.Mvc;

using Practice.Application.Auth.Register;

using Practice.Api.Requests.Auth;
using Practice.Api.Responses;

namespace Practice.Api.Controllers.Auth;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly RegisterUserCommandHandler _handler;

    public AuthController(RegisterUserCommandHandler handler)
    {
        _handler = handler;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserRequest request)
    {
        var command = new RegisterUserCommand(
            request.Email,
            request.Password
        );

        var result = await _handler.Handle(command);

        if (!result.IsSuccess)
            return BadRequest(ApiResponse.Fail(result.Error!));

        return Ok(ApiResponse.Success(new
        {
            result.Value!.Id,
            result.Value.Email,
            result.Value.Role
        }));
    }

}
