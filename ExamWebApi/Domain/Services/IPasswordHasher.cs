using ExamWebApi.Domain.Models;

namespace ExamWebApi.Domain.Services;

public interface IPasswordHasher
{
    /// <summary>
    /// Genera Password Hasher
    /// </summary>
    /// <param name="password"></param>
    /// <returns></returns>
    string GenerateHasher(string password);

    /// <summary>
    /// Verificar hasher
    /// </summary>
    /// <param name="hashedPassword"></param>
    /// <param name="providedPassword"></param>
    /// <returns></returns>
    bool VerifyHashedPassword(string hashedPassword, string providedPassword);
}
