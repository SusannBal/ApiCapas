using Api_Capas.Data;
using Api_Capas.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Api_Capas.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetWithTokensAsync(string email);
        Task AddAsync(User user);
        Task SaveChangesAsync();
    }
    public class UserRepository : IUserRepository
    {
        private readonly BdContext _db;
        public UserRepository(BdContext db) => _db = db;

        public Task<User?> GetByEmailAsync(string email) =>
            _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        public Task<User?> GetWithTokensAsync(string email) =>
            _db.Users.Include(u => u.RefreshTokens)
                     .FirstOrDefaultAsync(u => u.Email == email);

        public async Task AddAsync(User user) => await _db.Users.AddAsync(user);

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
