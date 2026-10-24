using Microsoft.AspNetCore.Mvc;
using App.Core.DTOs;
using App.Core.Interfaces;

namespace App.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        var users = await userService.GetAllUsersAsync();
        return Ok(users);
    }

    // GET: api/users/5
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var user = await userService.GetUserByIdAsync(id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with id {id} not found");
        }
        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto createUserDto)
    {
        if (string.IsNullOrWhiteSpace(createUserDto.Name))
        {
            throw new ArgumentException("Name is required");
        }
        if (string.IsNullOrWhiteSpace(createUserDto.Email))
        {
            throw new ArgumentException("Email is required");
        }
        var user = await userService.CreateUserAsync(createUserDto);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    // PUT: api/users/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updateUserDto)
    {
        var user = await userService.UpdateUserAsync(id, updateUserDto);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with id {id} not found");
        }
        return NoContent();
    }

    // DELETE: api/users/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await userService.DeleteUserAsync(id);
        if (!result)
        {
            throw new KeyNotFoundException($"User with id {id} not found");
        }
        return NoContent();
    }
}

