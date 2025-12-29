namespace Practice.Api.Requests.Auth;

public class RegisterUserRequest
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
