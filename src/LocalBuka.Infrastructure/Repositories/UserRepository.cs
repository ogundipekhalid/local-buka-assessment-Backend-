using LocalBuka.Application.Contracts.Repositories;
using LocalBuka.Application.Exceptions;
using LocalBuka.Domain.Entities;
using LocalBuka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LocalBuka.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string email, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(user => user.Email == email, ct);

    public Task<User?> FindByIdAsync(Guid id, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(user => user.Id == id, ct);

    public async Task AddAsync(User user, CancellationToken ct)
    {
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("UNIQUE") == true)
        {
            throw new ConflictException("Email is already registered.");
        }
    }
}
