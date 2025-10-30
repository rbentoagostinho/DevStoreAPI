using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="AuthenticateUserHandler"/> class.
/// </summary>
public class AuthenticateUserHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly AuthenticateUserHandler _handler;

    public AuthenticateUserHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
        _handler = new AuthenticateUserHandler(_userRepository, _passwordHasher, _jwtTokenGenerator);
    }

    [Fact(DisplayName = "Given valid credentials When authenticating Then returns token")]
    public async Task Handle_ValidCredentials_ReturnsToken()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            Password = "hashedPassword",
            Username = "testuser",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        const string expectedToken = "jwt-token-123";

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(true);
        _jwtTokenGenerator.GenerateToken(user).Returns(expectedToken);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Token.Should().Be(expectedToken);
        result.Email.Should().Be(user.Email);
        result.Name.Should().Be(user.Username);
        result.Role.Should().Be(user.Role.ToString());
    }

    [Fact(DisplayName = "Given invalid email When authenticating Then throws UnauthorizedException")]
    public async Task Handle_InvalidEmail_ThrowsUnauthorizedException()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "nonexistent@test.com",
            Password = "Password123!"
        };

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid credentials");
    }

    [Fact(DisplayName = "Given invalid password When authenticating Then throws UnauthorizedException")]
    public async Task Handle_InvalidPassword_ThrowsUnauthorizedException()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "test@test.com",
            Password = "WrongPassword"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            Password = "hashedPassword",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(false);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid credentials");
    }

    [Fact(DisplayName = "Given inactive user When authenticating Then throws UnauthorizedException")]
    public async Task Handle_InactiveUser_ThrowsUnauthorizedException()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            Password = "hashedPassword",
            Status = UserStatus.Inactive,
            Role = UserRole.Customer
        };

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(true);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User is not active");
    }

    [Fact(DisplayName = "Given suspended user When authenticating Then throws UnauthorizedException")]
    public async Task Handle_SuspendedUser_ThrowsUnauthorizedException()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            Password = "hashedPassword",
            Status = UserStatus.Suspended,
            Role = UserRole.Customer
        };

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(true);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User is not active");
    }

    [Fact(DisplayName = "Given valid credentials When authenticating Then generates JWT token")]
    public async Task Handle_ValidCredentials_GeneratesJwtToken()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            Password = "hashedPassword",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        _userRepository.GetByEmailAsync(command.Email, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(command.Password, user.Password).Returns(true);
        _jwtTokenGenerator.GenerateToken(user).Returns("token");

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        _jwtTokenGenerator.Received(1).GenerateToken(Arg.Is<User>(u =>
            u.Id == user.Id &&
            u.Email == user.Email));
    }
}
