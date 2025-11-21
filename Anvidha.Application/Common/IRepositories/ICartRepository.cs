using Anvidha.Domain.Entities;
using System.Threading.Tasks;

namespace Anvidha.Application.Common.IRepositories
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart?> GetByUserIdAsync(int userId);
        Task<Cart?> GetWithItemsAsync(int userId);
        Task UpdateTotalAmountAsync(int cartId);
    }
}