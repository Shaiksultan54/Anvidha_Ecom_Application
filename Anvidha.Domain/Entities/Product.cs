using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anvidha.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? SKU { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsAvailable { get; set; } = true;
        public double AverageRating { get; set; } = 0;
        public int TotalReviews { get; set; } = 0;
        public string ContactNumber { get; set; } = string.Empty;

        // Foreign Keys
        public int BrandId { get; set; }
        public int CategoryId { get; set; }

        // Navigation properties
        public Brand Brand { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection <ProductImage>Images { get; set; } = new List<ProductImage>();
        public ICollection <ProductReview>Reviews { get; set; } = new List<ProductReview>();
    }

}
