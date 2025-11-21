using Anvidha.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anvidha.Application.Common.IRepositories
{

    public interface IProductReviewRepository : IRepository<ProductReview>
    {
        Task<IEnumerable<ProductReview>> GetByProductIdAsync(int productId);
        Task<IEnumerable<ProductReview>> GetApprovedByProductIdAsync(int productId);
        Task<double> GetAverageRatingAsync(int productId);
    }
}
