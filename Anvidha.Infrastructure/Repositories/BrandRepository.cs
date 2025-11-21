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
    public class BrandRepository : Repository<Brand>, IBrandRepository
    {
        public BrandRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Brand?> GetByNameAsync(string name)
        {
            return await _dbSet.FirstOrDefaultAsync(b => b.Name == name);
        }

        public async Task<IEnumerable<Brand>> GetActiveAsync()
        {
            return await _dbSet.Where(b => b.IsActive).ToListAsync();
        }

        public async Task<Brand?> GetWithProductsAsync(int id)
        {
            return await _dbSet
                .Include(b => b.Products)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
