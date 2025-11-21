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
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Product?> GetBySkuAsync(string sku)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.SKU == sku);
        }

        public async Task<Product?> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .Include(p => p.Reviews.Where(r => r.IsApproved))
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId)
                .Include(p => p.Brand)
                .Include(p => p.Images.Where(i => i.IsPrimary))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetByBrandAsync(int brandId)
        {
            return await _dbSet
                .Where(p => p.BrandId == brandId)
                .Include(p => p.Category)
                .Include(p => p.Images.Where(i => i.IsPrimary))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetAvailableProductsAsync()
        {
            return await _dbSet
                .Where(p => p.IsAvailable && p.StockQuantity > 0)
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Images.Where(i => i.IsPrimary))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            return await _dbSet
                .Where(p => p.Name.Contains(searchTerm) ||
                           p.Description!.Contains(searchTerm) ||
                           p.Brand.Name.Contains(searchTerm))
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Images.Where(i => i.IsPrimary))
                .ToListAsync();
        }

        public async Task UpdateStockAsync(int productId, int quantity)
        {
            var product = await GetByIdAsync(productId);
            if (product != null)
            {
                product.StockQuantity = quantity;
                await UpdateAsync(product);
            }
        }
    }
}
