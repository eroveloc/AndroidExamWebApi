using Azure;
using ExamWebApi.Application.CQRS.Commands;
using ExamWebApi.Application.CQRS.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExamWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(ILogger<UserController> logger, IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Logger
    /// </summary>
    private readonly ILogger<UserController> _logger = logger;

    /// <summary>
    /// Mediator
    /// </summary>
    private readonly IMediator _mediator = mediator;

    [HttpPost("login")] 
    public async Task<IActionResult> Login([FromBody] UserLoginQuery request)
    {
        try
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest("Error inesperado");
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegisterCommand request)
    {
        try
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest("Error inesperado");
        }
    }
}
