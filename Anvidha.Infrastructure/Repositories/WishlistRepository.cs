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
    public class WishlistRepository : Repository<Wishlist>, IWishlistRepository
    {
        public WishlistRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Wishlist?> GetByUserIdAsync(int userId)
        {
            return await _dbSet.FirstOrDefaultAsync(w => w.UserId == userId);
        }

        public async Task<Wishlist?> GetWithItemsAsync(int userId)
        {
            return await _dbSet
                .Include(w => w.Items)
                .ThenInclude(wi => wi.Product)
                .ThenInclude(p => p.Brand)
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }
    }
}
