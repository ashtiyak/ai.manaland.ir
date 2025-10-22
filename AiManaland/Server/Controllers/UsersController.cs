using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Application.Commands.Users.RegisterUser;
using Application.Commands.Users.UpdateUser;
using Application.Commands.Users.DeleteUser;
using Application.Queries.Users.GetUserById;
using Application.Queries.Users.GetAllUsers;
using Application.Queries.Users.LoginUser;
using Application.DTOs.User;
using Domain.Enum;
using Application.Commands.Users.ActiveUser;
using Application.DTOs.User.Auth;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Application.Queries.Users.GetUserByIdcode;

namespace Server.Controllers;

/// <summary>
/// Controller for managing users and authentication
/// </summary>
[Route("api/[controller]")]
public class UsersController : BaseApiController
{
    /// <summary>
    /// Register a new user
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<UserDto>> Register(RegisterUserCommand command)
    {
        try
        {
            var user = await Mediator.Send(command);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
    [HttpPost("registerUser")]
    [ProducesResponseType(typeof(UserDto), 201)]
    [ProducesResponseType(400)]
    [AllowAnonymous]
    public async Task<ActionResult<UserDto>> registerUser(RegisterUserCommand command)
    {
        try
        {
            var user = await Mediator.Send(command);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Get all users with optional filters
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<UserListDto>), 200)]
    public async Task<ActionResult<List<UserListDto>>> GetAllUsers(
        [FromQuery] UserRole? role = null,
        [FromQuery] bool? isEmailVerified = true,
        [FromQuery] string? company = null, 
        [FromQuery] string? searchTerm = null)
    {
        var isAuth = User.Identity?.IsAuthenticated;  // آیا True است؟
        var roles = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value);
        var userId = User.FindFirstValue(ClaimTypes.Name);
        var roled = User.FindFirstValue(ClaimTypes.Role);
        try
        {
            var query = new GetAllUsersQuery
            {
                Role = role,
                IsEmailVerified = isEmailVerified,
                Company = company,
                SearchTerm = searchTerm
            };

            var users = await Mediator.Send(query);
            return HandleListResult(users);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        try
        {
            // Check if user can access this profile (self or admin/manager)
            //var currentUserRole = GetCurrentUserRole();
            //var currentUserId = GetCurrentUserId();
            
            //if (currentUserRole != "Admin" && currentUserRole != "Manager" && currentUserId != id.ToString())
            //{
            //    return Forbid();
            //}

            var user = await Mediator.Send(new GetUserByIdQuery(id));
            return HandleResult(user);
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return NotFound(new { Message = $"User with ID {id} not found." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Get current user profile
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserDto), 200)]
    [ProducesResponseType(401)]
    
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        try
        {
           var currentUserId = GetCurrentUserId();
            var user = await Mediator.Send(new GetUserByIdcodeQuery(currentUserId));
            return HandleResult(user);
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return NotFound(new { Message = "Current user not found." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Update user information
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UserDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<UserDto>> UpdateUser(int id, UpdateUserCommand command)
    {
        try
        {
            if (id != command.Id)
            {
                return BadRequest(new { Message = "ID mismatch between route and body." });
            }

            // Check permissions
            //var currentUserRole = GetCurrentUserRole();
            //var currentUserId = GetCurrentUserId();

            //// Users can only update their own profile, admins can update anyone
            //if (currentUserRole != "Admin" && currentUserId != id.ToString())
            //{
            //    return Forbid();
            //}

            // Only admins can change roles and active status
            //if (currentUserRole != "Admin")
            //{
            //    // Get current user data to preserve role and active status
            //    var currentUser = await Mediator.Send(new GetUserByIdQuery(id));
            //    command.Role = currentUser.Role;
            //    command.IsActive = currentUser.IsActive;
            //}

            var user = await Mediator.Send(command);
            return HandleResult(user);
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return NotFound(new { Message = $"User with ID {id} not found." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Delete user (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<ActionResult> DeleteUser(int id)
    {
        try
        {
            var result = await Mediator.Send(new DeleteUserCommand { Id = id });
            return HandleBooleanResult(result);
        }
        catch (Application.Common.Exceptions.NotFoundException)
        {
            return NotFound(new { Message = $"User with ID {id} not found." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Change user password
    /// </summary>
    [HttpPost("{id}/change-password")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public async Task<ActionResult> ChangePassword(int id, [FromBody] ChangePasswordRequest request)
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            
            // Users can only change their own password
            if (currentUserId != id.ToString())
            {
                return Forbid();
            }

            // TODO: Implement ChangePasswordCommand when created
            // var command = new ChangePasswordCommand
            // {
            //     UserId = id,
            //     CurrentPassword = request.CurrentPassword,
            //     NewPassword = request.NewPassword,
            //     ConfirmNewPassword = request.ConfirmNewPassword
            // };
            // 
            // await Mediator.Send(command);
            // return Ok(new { Message = "Password changed successfully." });

            return BadRequest(new { Message = "Change password functionality not implemented yet." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Request password reset
    /// </summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult> ForgotPassword([FromBody] ResetPasswordRequest request)
    {
        try
        {
            // TODO: Implement ForgotPasswordCommand when created
            // await Mediator.Send(new ForgotPasswordCommand { Email = request.Email });
            // return Ok(new { Message = "If the email exists, a reset link has been sent." });

            return Ok(new { Message = "Password reset functionality not implemented yet." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }



    [HttpPost("ActiveUser")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult> ActiveUser(ActiveUserCommand command)
    {
        try
        {

            await Mediator.Send(command);
            return Ok(new { Message = "user verified successfully." });

        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}



/// <summary>
/// Request models for user operations
/// </summary>
public class ChangePasswordRequest
{
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordConfirmRequest
{
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class VerifyEmailRequest
{
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}