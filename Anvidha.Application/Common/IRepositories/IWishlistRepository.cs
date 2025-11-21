using Anvidha.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anvidha.Application.Common.IRepositories
{
    public interface IWishlistRepository : IRepository<Wishlist>
    {
        Task<Wishlist?> GetByUserIdAsync(int userId);
        Task<Wishlist?> GetWithItemsAsync(int userId);
    }
}
