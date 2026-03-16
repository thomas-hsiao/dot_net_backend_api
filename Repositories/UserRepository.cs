using back_end.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace back_end.Repositories;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
                            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<IEnumerable<Users>> GetAllAsync()
    {
        using var connection = CreateConnection();
        return await connection.QueryAsync<Users>("SELECT * FROM Users");
    }

    public async Task<Users?> GetByIdAsync(long id)
    {
        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Users>(
            "SELECT * FROM Users WHERE UserID = @UserID", new { UserID = id });
    }

    public async Task<long> CreateAsync(Users user)
    {
        using var connection = CreateConnection();
        var sql = "INSERT INTO Users (Username, Email, CreatedAt) VALUES (@Username, @Email, @CreatedAt); SELECT CAST(SCOPE_IDENTITY() as bigint)";
        return await connection.ExecuteScalarAsync<long>(sql, user);
    }

    public async Task<bool> UpdateAsync(Users user)
    {
        using var connection = CreateConnection();
        var sql = "UPDATE Users SET Username = @Username, Email = @Email WHERE UserID = @UserID";
        var rowsAffected = await connection.ExecuteAsync(sql, user);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        using var connection = CreateConnection();
        var sql = "DELETE FROM Users WHERE UserID = @UserID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { UserID = id });
        return rowsAffected > 0;
    }
}
