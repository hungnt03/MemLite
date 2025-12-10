using MemLite.Data;
using MemLite.Models;
using Microsoft.EntityFrameworkCore;

namespace MemLite.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _db;

        public UserRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<User> GetByUsernameAsync(string username)
        {
            return _db.Users.FirstOrDefaultAsync(u => u.UserName == username);
        }

        public Task<bool> ExistsAsync(string username)
        {
            return _db.Users.AnyAsync(u => u.UserName == username);
        }

        public async Task AddAsync(User user)
        {
            await _db.Users.AddAsync(user);
        }

        public Task<int> SaveChangesAsync()
        {
            return _db.SaveChangesAsync();
        }
    }
}

public interface IUserRepository
{
    Task<User> GetByUsernameAsync(string username);
    Task AddAsync(User user);
    Task<bool> ExistsAsync(string username);
    Task<int> SaveChangesAsync();
}

