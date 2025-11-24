using Dapper;
using Microsoft.Data.Sqlite;
using Task2.Core.Models;

namespace Task2.Core.Services;

public class UserService : IUserService
{
    private string _dbPath;

    public UserService()
    {
        var dbName = "users_task2.db";
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, dbName);
    }

    public async Task Init()
    {
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        await connection.OpenAsync();

        var sql = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Username TEXT NOT NULL,
                Phone TEXT,
                Email TEXT,
                IsActive INTEGER
            );";
        
        await connection.ExecuteAsync(sql);

        // Seed some data if empty for testing purposes
        var count = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Users");
        if (count == 0)
        {
             var seedSql = @"
                INSERT INTO Users (Name, Username, Phone, Email, IsActive) 
                VALUES (@Name, @Username, @Phone, @Email, @IsActive)";
             
             await connection.ExecuteAsync(seedSql, new []
             {
                 new { Name = "John Doe", Username = "johnd", Phone = "123456789", Email = "john@example.com", IsActive = 1 },
                 new { Name = "Jane Smith", Username = "janes", Phone = "987654321", Email = "jane@example.com", IsActive = 1 },
                 new { Name = "Inactive User", Username = "inactive", Phone = "000000", Email = "inactive@example.com", IsActive = 0 }
             });
        }
    }

    public async Task<IEnumerable<User>> GetUsersAsync()
    {
        await Init(); // Ensure DB is created
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        return await connection.QueryAsync<User>("SELECT * FROM Users");
    }

    public async Task<User?> GetUserAsync(int id)
    {
        await Init();
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        return await connection.QueryFirstOrDefaultAsync<User>("SELECT * FROM Users WHERE Id = @Id", new { Id = id });
    }

    public async Task<int> SaveUserAsync(User user)
    {
        await Init();
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        
        if (user.Id != 0)
        {
            var sql = @"
                UPDATE Users 
                SET Name = @Name, 
                    Username = @Username, 
                    Phone = @Phone, 
                    Email = @Email, 
                    IsActive = @IsActive 
                WHERE Id = @Id";
            return await connection.ExecuteAsync(sql, user);
        }
        else
        {
            var sql = @"
                INSERT INTO Users (Name, Username, Phone, Email, IsActive) 
                VALUES (@Name, @Username, @Phone, @Email, @IsActive)";
            return await connection.ExecuteAsync(sql, user);
        }
    }

    public async Task<int> DeleteUserAsync(User user)
    {
        await Init();
        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        return await connection.ExecuteAsync("DELETE FROM Users WHERE Id = @Id", new { user.Id });
    }
}

