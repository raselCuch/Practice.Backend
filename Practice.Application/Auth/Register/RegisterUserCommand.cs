namespace Practice.Application.Auth.Register;

public record RegisterUserCommand(
    string Email,
    string Password
);
