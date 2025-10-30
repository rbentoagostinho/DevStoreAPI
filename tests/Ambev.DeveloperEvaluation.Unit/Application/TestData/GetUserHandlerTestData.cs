using Ambev.DeveloperEvaluation.Application.Users.GetUser;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

/// <summary>
/// Provides methods for generating test data for GetUserHandler tests.
/// </summary>
public static class GetUserHandlerTestData
{
    /// <summary>
    /// Generates a valid GetUserCommand with a random GUID.
    /// </summary>
    /// <returns>A valid GetUserCommand.</returns>
    public static GetUserCommand GenerateValidCommand()
    {
        return new GetUserCommand { Id = Guid.NewGuid() };
    }

    /// <summary>
    /// Generates an invalid GetUserCommand with an empty GUID.
    /// </summary>
    /// <returns>An invalid GetUserCommand.</returns>
    public static GetUserCommand GenerateInvalidCommand()
    {
        return new GetUserCommand { Id = Guid.Empty };
    }
}
