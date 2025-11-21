using Anvidha.Application.Common.IRepositories;
using Anvidha.Application.DTOs.Reviews;
using Anvidha.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Anvidha_Ecom.API.Controllers
{
    [ApiController]
    [Route("api/products/{productId}/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductReviews(int productId)
        {
            var reviews = await _unitOfWork.ProductReviews.GetApprovedByProductIdAsync(productId);
            var reviewDtos = reviews.Select(r => new ProductReviewDto
            {
                Id = r.Id,
                CustomerName = r.CustomerName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                IsApproved = r.IsApproved
            });

            return Ok(reviewDtos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReview(int productId, [FromBody] CreateReviewDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null) return NotFound("Product not found");

            var review = new ProductReview
            {
                ProductId = productId,
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                Rating = dto.Rating,
                Comment = dto.Comment
            };

            await _unitOfWork.ProductReviews.AddAsync(review);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductReviews), new { productId }, review);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{reviewId}/approve")]
        public async Task<IActionResult> ApproveReview(int productId, int reviewId)
        {
            var review = await _unitOfWork.ProductReviews.GetByIdAsync(reviewId);
            if (review == null || review.ProductId != productId)
                return NotFound("Review not found");

            review.IsApproved = true;
            await _unitOfWork.ProductReviews.UpdateAsync(review);
            await _unitOfWork.SaveChangesAsync();

            // Update product average rating
            var avgRating = await _unitOfWork.ProductReviews.GetAverageRatingAsync(productId);
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product != null)
            {
                product.AverageRating = avgRating;
                var reviews = await _unitOfWork.ProductReviews.GetApprovedByProductIdAsync(productId);
                product.TotalReviews = reviews.Count();
                await _unitOfWork.Products.UpdateAsync(product);
                await _unitOfWork.SaveChangesAsync();
            }

            return Ok(new { message = "Review approved" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{reviewId}")]
        public async Task<IActionResult> DeleteReview(int productId, int reviewId)
        {
            var review = await _unitOfWork.ProductReviews.GetByIdAsync(reviewId);
            if (review == null || review.ProductId != productId)
                return NotFound("Review not found");

            review.IsDeleted = true;
            await _unitOfWork.ProductReviews.UpdateAsync(review);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
