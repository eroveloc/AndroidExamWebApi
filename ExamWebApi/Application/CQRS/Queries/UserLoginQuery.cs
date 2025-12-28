using ExamWebApi.Application.Dtos;
using ExamWebApi.Domain.Models;
using ExamWebApi.Domain.Repositories;
using ExamWebApi.Domain.Services;
using MediatR;

namespace ExamWebApi.Application.CQRS.Queries;

/// <summary>
/// Comando para inicio de sesion
/// </summary>
/// <param name="Email"></param>
/// <param name="Password"></param>
public record UserLoginQuery(string Email, string Password) : IRequest<UserDto>;

/// <summary>
/// Manejador para inicio de sesion
/// </summary>
/// <param name="logger"></param>
/// <param name="userRepository"></param>
public class UserLoginQueryHandler(ILogger<UserLoginQueryHandler> logger, IUserRepository userRepository, IPasswordHasher hasher) : IRequestHandler<UserLoginQuery, UserDto>
{
    private readonly ILogger<UserLoginQueryHandler> _logger = logger;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IPasswordHasher _hasher = hasher;

    public async Task<UserDto> Handle(UserLoginQuery request, CancellationToken cancellationToken)
    {
        var userResult = await _userRepository.GetUserAsync(request.Email);

        if (!userResult.IsSuccess)
        {
            _logger.Log(LogLevel.Warning, "Error al obtener usuario {Error}", userResult.Error);
            return new UserDto
            {
                Success = false,
                Message = "Datos incorrectos, intentalo de nuevo"
            };
        }

        var user = userResult.Value;
        var userPasswordHash = user!.PasswordHash;

        if (!_hasher.VerifyHashedPassword(userPasswordHash, request.Password))
        {
            _logger.Log(LogLevel.Warning, "Error en validacion de credenciales usuario");
            return new UserDto
            {
                Success = false,
                Message = "Datos incorrectos, intentalo de nuevo"
            };
        }

        return new UserDto
        {
            Success = true,
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
        };
    }
}