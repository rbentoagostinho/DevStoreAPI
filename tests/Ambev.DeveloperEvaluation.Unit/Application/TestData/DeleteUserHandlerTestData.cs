using Ambev.DeveloperEvaluation.Application.Users.DeleteUser;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

/// <summary>
/// Provides methods for generating test data for DeleteUserHandler tests.
/// </summary>
public static class DeleteUserHandlerTestData
{
    /// <summary>
    /// Generates a valid DeleteUserCommand with a random GUID.
    /// </summary>
    /// <returns>A valid DeleteUserCommand.</returns>
    public static DeleteUserCommand GenerateValidCommand()
    {
        return new DeleteUserCommand { Id = Guid.NewGuid() };
    }

    /// <summary>
    /// Generates an invalid DeleteUserCommand with an empty GUID.
    /// </summary>
    /// <returns>An invalid DeleteUserCommand.</returns>
    public static DeleteUserCommand GenerateInvalidCommand()
    {
        return new DeleteUserCommand { Id = Guid.Empty };
    }
}
