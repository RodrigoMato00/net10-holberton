using System.Text.Json;
using App.Core.DTOs;
using App.Core.Interfaces;
using App.Core.Models;

namespace App.Services;

public class UserService : IUserService
{
    private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");
    private List<User> _users;

    public UserService() => _users = LoadUsers();

    private List<User> LoadUsers()
    {
        if (!File.Exists(_filePath))
        {
            return new List<User>();
        }

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<User>();
        }

        return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
    }

    private void SaveUsers()
    {
        var json = JsonSerializer.Serialize(_users, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_filePath, json);
    }

    public Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        _users = LoadUsers();
        var users = _users.Select(MapToDto);
        return Task.FromResult(users);
    }

    public Task<UserDto?> GetUserByIdAsync(int id)
    {
        _users = LoadUsers();
        var user = _users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user == null ? null : MapToDto(user));
    }

    public Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        _users = LoadUsers();
        var maxId = _users.Count > 0 ? _users.Max(u => u.Id) : 0;

        var user = new User
        {
            Id = maxId + 1,
            Name = createUserDto.Name,
            Email = createUserDto.Email,
            CreatedAt = DateTime.UtcNow
        };

        _users.Add(user);
        SaveUsers();
        return Task.FromResult(MapToDto(user));
    }

    public Task<UserDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
    {
        _users = LoadUsers();
        var existingUser = _users.FirstOrDefault(u => u.Id == id);
        if (existingUser == null)
        {
            return Task.FromResult<UserDto?>(null);
        }

        existingUser.Name = updateUserDto.Name;
        existingUser.Email = updateUserDto.Email;
        existingUser.UpdatedAt = DateTime.UtcNow;
        SaveUsers();
        return Task.FromResult<UserDto?>(MapToDto(existingUser));
    }

    public Task<bool> DeleteUserAsync(int id)
    {
        _users = LoadUsers();
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return Task.FromResult(false);
        }

        _users.Remove(user);
        SaveUsers();
        return Task.FromResult(true);
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}

