using System.Collections.Generic;

namespace Anvidha.Domain.Entities
{
    public class Cart : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

        public decimal TotalAmount { get; set; }
    }
}
