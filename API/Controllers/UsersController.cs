using Microsoft.AspNetCore.Mvc;
using RealTimeOrderNotification.Application.Interfaces;
using UserEntity = RealTimeOrderNotification.Domain.Entities.User;

namespace RealTimeOrderNotification.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UsersController(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Creates a new user. Required before creating orders.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult> CreateUser(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = UserEntity.Create(request.Name, request.Email);
        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetUser), new { id = user.Id },
            new { user.Id, user.Name, user.Email });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult> GetUser(Guid id, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null) return NotFound();
        return Ok(new { user.Id, user.Name, user.Email });
    }
}

public record CreateUserRequest(string Name, string Email);
