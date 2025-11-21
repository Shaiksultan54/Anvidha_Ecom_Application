using Anvidha.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Anvidha.Application.Common.IRepositories
{
    public interface IBrandRepository : IRepository<Brand>
    {
        Task<Brand?> GetByNameAsync(string name);
        Task<IEnumerable<Brand>> GetActiveAsync();
        Task<Brand?> GetWithProductsAsync(int id);
    }
}