using Anvidha.Application.Common.IRepositories;
using Anvidha.Application.DTOs.Wishlists;
using Anvidha.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Anvidha_Ecom.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public WishlistController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = GetUserId();
            var wishlist = await _unitOfWork.Wishlists.GetWithItemsAsync(userId);

            if (wishlist == null)
            {
                wishlist = new Wishlist { UserId = userId };
                await _unitOfWork.Wishlists.AddAsync(wishlist);
                await _unitOfWork.SaveChangesAsync();
            }

            var wishlistDto = new WishlistDto
            {
                Id = wishlist.Id,
                Items = wishlist.Items.Select(i => new WishlistItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Price = i.Product.DiscountPrice ?? i.Product.Price,
                    ImageUrl = i.Product.Images.FirstOrDefault(img => img.IsPrimary)?.FileName
                }).ToList()
            };

            return Ok(wishlistDto);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddToWishlist([FromBody] AddToWishlistDto dto)
        {
            var userId = GetUserId();
            var wishlist = await _unitOfWork.Wishlists.GetWithItemsAsync(userId);

            if (wishlist == null)
            {
                wishlist = new Wishlist { UserId = userId };
                await _unitOfWork.Wishlists.AddAsync(wishlist);
                await _unitOfWork.SaveChangesAsync();
            }

            var existingItem = wishlist.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
            if (existingItem != null)
                return BadRequest(new { message = "Product already in wishlist" });

            var wishlistItem = new WishlistItem
            {
                WishlistId = wishlist.Id,
                ProductId = dto.ProductId
            };

            wishlist.Items.Add(wishlistItem);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Item added to wishlist" });
        }

        [HttpDelete("items/{itemId}")]
        public async Task<IActionResult> RemoveFromWishlist(int itemId)
        {
            var userId = GetUserId();
            var wishlist = await _unitOfWork.Wishlists.GetWithItemsAsync(userId);

            if (wishlist == null) return NotFound("Wishlist not found");

            var item = wishlist.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null) return NotFound("Wishlist item not found");

            wishlist.Items.Remove(item);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
