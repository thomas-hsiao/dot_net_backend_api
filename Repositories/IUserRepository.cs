using back_end.Entities;

namespace back_end.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<Users>> GetAllAsync();
    Task<Users?> GetByIdAsync(long id);
    Task<long> CreateAsync(Users user);
    Task<bool> UpdateAsync(Users user);
    Task<bool> DeleteAsync(long id);
}
