using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using UserCQRSTemplate.Entity;
using UserCQRSTemplate.Features.Users.Command.CreateUser;
using UserCQRSTemplate.Features.Users.Command.DeleteUser;
using UserCQRSTemplate.Features.Users.Query.GetAllUsers;
using UserCQRSTemplate.Features.Users.Query.GetUserById;

namespace UserCQRSTemplate.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly ISender _sender;

        public UserController(ISender sender)
        {
            _sender = sender;
        }

        [Authorize(Roles = UserRoles.Admin)]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var users = await _sender.Send(new GetAllUsersQuery(), cancellationToken);
            return Ok(users);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            if (!User.IsInRole(UserRoles.Admin) &&
                (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) || userId != id))
            {
                return Forbid();
            }

            var user = await _sender.Send(new GetUserByIdQuery(id), cancellationToken);
            return user is not null ? Ok(user) : NotFound();
        }
        [Authorize(Roles = UserRoles.Admin)]
        [HttpPost("create-user")]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand command,
            CancellationToken cancellationToken)
        {
            var userId = await _sender.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = userId }, new { Id = userId });
        }

        [Authorize(Roles = UserRoles.Admin)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var delete = await _sender.Send(new DeleteUserCommand(id), cancellationToken);
            return delete ? NoContent() : NotFound();
        }
        

    }
}
