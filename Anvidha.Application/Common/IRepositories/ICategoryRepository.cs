using Anvidha.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Anvidha.Application.Common.IRepositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetParentCategoriesAsync();
        Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId);
        Task<Category?> GetWithSubCategoriesAsync(int id);
        Task<IEnumerable<Category>> GetActiveAsync();
    }
}