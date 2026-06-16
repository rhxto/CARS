using Api.Domain;
using Microsoft.AspNetCore.Identity;

namespace Api.Auth;

public interface IHasherPassword
{
    string Hash(string password);
    bool Verifica(string hash, string password);
}

/// <summary>Wrapper sul PasswordHasher di ASP.NET Core Identity (PBKDF2, salt incluso).</summary>
public class HasherPassword : IHasherPassword
{
    private readonly PasswordHasher<Utente> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(default!, password);

    public bool Verifica(string hash, string password)
        => _hasher.VerifyHashedPassword(default!, hash, password) != PasswordVerificationResult.Failed;
}
