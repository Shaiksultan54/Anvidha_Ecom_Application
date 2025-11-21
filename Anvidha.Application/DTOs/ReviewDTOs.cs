namespace Anvidha.Application.DTOs.Reviews
{
    public class ProductReviewDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsApproved { get; set; }
    }

    public class CreateReviewDto
    {
        public int ProductId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerEmail { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}