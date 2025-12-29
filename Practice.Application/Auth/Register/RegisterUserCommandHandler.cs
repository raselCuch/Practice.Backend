using Practice.Domain.Users;
using Practice.Domain.Shared;
using Practice.Application.Common.Security;
using Practice.Application.Abstractions.Data;

namespace Practice.Application.Auth.Register;

public class RegisterUserCommandHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly PasswordHasher _passwordHasher;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        PasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<User>> Handle(RegisterUserCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Email))
            return Result<User>.Failure("Email is required");

        if (command.Password.Length < 8)
            return Result<User>.Failure("Password must be at least 8 characters");

        var exists = await _userRepository.ExistsByEmail(command.Email);
        if (exists)
            return Result<User>.Failure("Email already registered");

        var hash = _passwordHasher.Hash(command.Password);

        var user = new User(command.Email, hash);

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync();

        return Result<User>.Success(user);
    }
}
