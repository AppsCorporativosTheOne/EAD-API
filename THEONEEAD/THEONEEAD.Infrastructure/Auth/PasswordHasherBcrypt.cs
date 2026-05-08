using THEONEEAD.Application.Auth;

namespace THEONEEAD.Infrastructure.Auth;

/// <summary>Compatível com senhas BCrypt já armazenadas em <c>usuarios_ead.senha</c> (ex.: <c>$2a$11$...</c>).</summary>
public sealed class PasswordHasherBcrypt : IPasswordHasherEad
{
    public string Hash(string plaintext) => BCrypt.Net.BCrypt.HashPassword(plaintext);

    public bool Verify(string plaintext, string storedHash) =>
        !string.IsNullOrEmpty(storedHash) && BCrypt.Net.BCrypt.Verify(plaintext, storedHash);
}
