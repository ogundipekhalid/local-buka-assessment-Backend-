using LocalBuka.Domain.Entities;

namespace LocalBuka.Application.Contracts.Services;

public interface ITokenService
{
    string Create(User user);
}
