using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Application.TestData;
using Ambev.DeveloperEvaluation.Domain.Enums;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="GetUserHandler"/> class.
/// </summary>
public class GetUserHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly GetUserHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetUserHandlerTests"/> class.
    /// Sets up the test dependencies and creates fake data generators.
    /// </summary>
    public GetUserHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetUserHandler(_userRepository, _mapper);
    }

    /// <summary>
    /// Tests that a valid user retrieval request is handled successfully.
    /// </summary>
    [Fact(DisplayName = "Given valid user ID When getting user Then returns user details")]
    public async Task Handle_ValidRequest_ReturnsUserDetails()
    {
        // Given
        var command = GetUserHandlerTestData.GenerateValidCommand();
        var user = new User
        {
            Id = command.Id,
            Username = "testuser",
            Email = "test@test.com",
            Phone = "+5511999999999",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        var result = new GetUserResult
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Phone = user.Phone,
            Status = user.Status,
            Role = user.Role
        };

        _userRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>())
            .Returns(user);
        _mapper.Map<GetUserResult>(user).Returns(result);

        // When
        var getUserResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        getUserResult.Should().NotBeNull();
        getUserResult.Id.Should().Be(user.Id);
        getUserResult.Username.Should().Be(user.Username);
        getUserResult.Email.Should().Be(user.Email);
        await _userRepository.Received(1).GetByIdAsync(command.Id, Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that a request with invalid ID throws validation exception.
    /// </summary>
    [Fact(DisplayName = "Given invalid user ID When getting user Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Given
        var command = GetUserHandlerTestData.GenerateInvalidCommand();

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    /// <summary>
    /// Tests that a request for non-existent user throws KeyNotFoundException.
    /// </summary>
    [Fact(DisplayName = "Given non-existent user ID When getting user Then throws KeyNotFoundException")]
    public async Task Handle_UserNotFound_ThrowsKeyNotFoundException()
    {
        // Given
        var command = GetUserHandlerTestData.GenerateValidCommand();
        _userRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"User with ID {command.Id} not found");
    }

    /// <summary>
    /// Tests that the mapper is called with the correct user entity.
    /// </summary>
    [Fact(DisplayName = "Given valid request When handling Then maps user to result")]
    public async Task Handle_ValidRequest_MapsUserToResult()
    {
        // Given
        var command = GetUserHandlerTestData.GenerateValidCommand();
        var user = new User
        {
            Id = command.Id,
            Username = "testuser",
            Email = "test@test.com",
            Phone = "+5511999999999",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        _userRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>())
            .Returns(user);
        _mapper.Map<GetUserResult>(user).Returns(new GetUserResult());

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        _mapper.Received(1).Map<GetUserResult>(Arg.Is<User>(u =>
            u.Id == user.Id &&
            u.Username == user.Username &&
            u.Email == user.Email));
    }
}
