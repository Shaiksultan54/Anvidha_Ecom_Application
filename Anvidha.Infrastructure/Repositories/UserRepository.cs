using Anvidha.Application.Common.Interfaces;
using Anvidha.Application.Common.IRepositories;
using Anvidha.Domain.Entities;
using Anvidha.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anvidha.Infrastructure.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByEmailWithRolesAsync(string email)
        {
            return await _dbSet
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }

        public async Task<User?> GetWithCartAsync(int userId)
        {
            return await _dbSet
                .Include(u => u.Cart)
                .ThenInclude(c => c!.Items)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<User?> GetWithWishlistAsync(int userId)
        {
            return await _dbSet
                .Include(u => u.Wishlist)
                .ThenInclude(w => w!.Items)
                .ThenInclude(wi => wi.Product)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }
    }
}
