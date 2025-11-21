using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anvidha.Domain.Entities
{
    public class ProductReview : BaseEntity
    {
        public int ProductId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerEmail { get; set; }
        public int Rating { get; set; } // 1-5
        public string? Comment { get; set; }
        public bool IsApproved { get; set; } = false;

        // Navigation property
        public Product Product { get; set; } = null!;
    }
}
