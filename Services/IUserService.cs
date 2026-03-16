using back_end.Models;

namespace back_end.Services;

public interface IUserService
{
    Task<IEnumerable<UserResponse>> GetAllAsync();
    Task<UserResponse?> GetByIdAsync(long id);
    Task<UserResponse> CreateAsync(UserRequest request);
    Task<bool> UpdateAsync(long id, UserRequest request);
    Task<bool> DeleteAsync(long id);
}
