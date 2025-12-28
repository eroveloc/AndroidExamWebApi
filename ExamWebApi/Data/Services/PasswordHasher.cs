using ExamWebApi.Domain.Models;
using ExamWebApi.Domain.Services;

namespace ExamWebApi.Data.Services;

public class PasswordHasher : IPasswordHasher
{
    public string GenerateHasher(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyHashedPassword(string hashedPassword, string providedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(providedPassword, hashedPassword);
    }
}
