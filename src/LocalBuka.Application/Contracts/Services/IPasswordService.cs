using LocalBuka.Domain.Entities;

namespace LocalBuka.Application.Contracts.Services;

public interface IPasswordService
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}
