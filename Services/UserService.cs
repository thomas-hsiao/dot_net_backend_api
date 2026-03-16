using back_end.Entities;
using back_end.Models;
using back_end.Repositories;

namespace back_end.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserResponse>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(u => MapToResponse(u));
    }

    public async Task<UserResponse?> GetByIdAsync(long id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user != null ? MapToResponse(user) : null;
    }

    public async Task<UserResponse> CreateAsync(UserRequest request)
    {
        var user = new Users
        {
            Username = request.Username,
            Email = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        var id = await _userRepository.CreateAsync(user);
        user.UserID = id;

        return MapToResponse(user);
    }

    public async Task<bool> UpdateAsync(long id, UserRequest request)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return false;

        user.Username = request.Username;
        user.Email = request.Email;

        return await _userRepository.UpdateAsync(user);
    }

    public async Task<bool> DeleteAsync(long id)
    {
        return await _userRepository.DeleteAsync(id);
    }

    private UserResponse MapToResponse(Users user)
    {
        return new UserResponse
        {
            UserID = user.UserID,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }
}
