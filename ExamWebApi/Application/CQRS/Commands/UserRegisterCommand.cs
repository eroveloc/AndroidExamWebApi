using ExamWebApi.Application.Dtos;
using ExamWebApi.Domain.Models;
using ExamWebApi.Domain.Repositories;
using ExamWebApi.Domain.Services;
using MediatR;

namespace ExamWebApi.Application.CQRS.Commands
{
    /// <summary>
    /// Comando para registrar usuarios
    /// </summary>
    /// <param name="email"></param>
    /// <param name="name"></param>
    /// <param name="password"></param>
    public record UserRegisterCommand(string email, string name, string password) : IRequest<UserDto>;

    /// <summary>
    /// Registra usuario en BD
    /// </summary>
    /// <param name="userRepository"></param>
    public class UserRegiterCommandHandler(ILogger<UserRegiterCommandHandler> logger, IUserRepository userRepository, IPasswordHasher hasher) : IRequestHandler<UserRegisterCommand, UserDto>
    {
        /// <summary>
        /// Repositorio de usuarios
        /// </summary>
        private readonly IUserRepository _userRepository = userRepository;

        /// <summary>
        /// Herramientas de hasher
        /// </summary>
        private readonly IPasswordHasher _passwordHasher = hasher;

        /// <summary>
        /// Logger de errores
        /// </summary>
        private readonly ILogger<UserRegiterCommandHandler> _logger = logger;


        /// <summary>
        /// Handler con logica para crear un usuario
        /// </summary>
        /// <param name="request"></para>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<UserDto> Handle(UserRegisterCommand request, CancellationToken cancellationToken)
        {
            if(request.email == null || request.name == null || request.password == null)
            {
                return new UserDto
                {
                    Success = false,
                    Message = "Error en registrar usuario, debe llenar los datos"
                };
            }

            if(request.password.Length < 6)
            {
                return new UserDto
                {
                    Success = false,
                    Message = "Error en registrar usuario, la contraseña debe ser mayor a 6 caracteres"
                };
            }

            if (request.password.Length > 20)
            {
                return new UserDto
                {
                    Success = false,
                    Message = "Error en registrar usuario, la contraseña debe ser menor a 20 caracteres"
                };
            }

            var passwordHasher = _passwordHasher.GenerateHasher(request.password);
            var result = await _userRepository.CreateUser(request.email, request.name, passwordHasher);

            if (!result.IsSuccess)
            {
                _logger.Log(LogLevel.Warning, "No se pudo crear usuario: {Error}", result.Error);
                return new UserDto()
                {
                    Success = false,
                    Message = "Error en registrar usuario, intenta de nuevo."
                };
            }

            var user = result.Value;
            return new UserDto
            {
                Success = true,
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
            };
        }
    }
}
