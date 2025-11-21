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
    public class CartRepository : Repository<Cart>, ICartRepository
    {
        public CartRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Cart?> GetByUserIdAsync(int userId)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Cart?> GetWithItemsAsync(int userId)
        {
            return await _dbSet
                .Include(c => c.Items)
                .ThenInclude(ci => ci.Product)
                .ThenInclude(p => p.Brand)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task UpdateTotalAmountAsync(int cartId)
        {
            var cart = await _dbSet
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cart != null)
            {
                cart.TotalAmount = cart.Items.Sum(i => i.Price * i.Quantity);
                await UpdateAsync(cart);
            }
        }
    }
}
