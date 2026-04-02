using Api_Capas.Data;
using Api_Capas.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Api_Capas.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task SaveChangesAsync();
    }
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly BdContext _db;

        public RefreshTokenRepository(BdContext db) => _db = db;

        public Task<RefreshToken?> GetByTokenAsync(string token) =>
            _db.RefreshTokens
               .Include(r => r.User)
               .FirstOrDefaultAsync(r => r.Token == token);

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
