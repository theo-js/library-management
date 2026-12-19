namespace Library.Application.Abstractions.Identity;

public interface IEmailConfirmationService
{
    Task<string> GenerateTokenAsync(Guid userId);
    Task ConfirmEmailAsync(Guid userId, string token);
}
