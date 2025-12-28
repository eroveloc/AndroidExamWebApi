using ExamWebApi.Domain.Models;

namespace ExamWebApi.Domain.Repositories;

/// <summary>
/// Repositorio de usuarios
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Crea un nuevo usuario en el repositorio
    /// </summary>
    /// <param name="email"></param>
    /// <param name="name"></param>
    /// <param name="passwordHasher"></param>
    /// <returns></returns>
    Task<Result<User>> CreateUser(string email, string name, string passwordHasher);
    /// <summary>
    /// Obtener usuario de repositorio
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    Task<Result<User>> GetUserAsync(string email);
}
