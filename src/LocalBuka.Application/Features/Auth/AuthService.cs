using LocalBuka.Application.Contracts.Repositories;
using LocalBuka.Application.Contracts.Services;
using LocalBuka.Application.DTOs;
using LocalBuka.Application.Exceptions;
using LocalBuka.Domain.Entities;

namespace LocalBuka.Application.Features.Auth;

public class AuthService(IUserRepository users, IPasswordService passwords, ITokenService tokens)
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await users.FindByEmailAsync(email, ct) is not null)
            throw new ConflictException("Email is already registered.");

        var user = new User { FullName = request.FullName.Trim(), Email = email };
        user.PasswordHash = passwords.Hash(user, request.Password);
        await users.AddAsync(user, ct);
        return new(tokens.Create(user), user.Id, user.FullName);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct);
        if (user is null || !passwords.Verify(user, request.Password))
            throw new AuthFailedException("Invalid email or password.");

        return new(tokens.Create(user), user.Id, user.FullName);
    }
}
