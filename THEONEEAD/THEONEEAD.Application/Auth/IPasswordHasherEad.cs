namespace THEONEEAD.Application.Auth;

public interface IPasswordHasherEad
{
    string Hash(string plaintext);
    bool Verify(string plaintext, string storedHash);
}
