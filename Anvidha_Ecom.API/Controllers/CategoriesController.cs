using Anvidha.Application.Common.IRepositories;
using Anvidha.Application.DTOs.Categories;
using Anvidha.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Anvidha_Ecom.API.Controllers
{

        [ApiController]
        [Route("api/[controller]")]
        public class CategoriesController : ControllerBase
        {
            private readonly IUnitOfWork _unitOfWork;

            public CategoriesController(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var categories = await _unitOfWork.Categories.GetAllAsync();
                var categoryDtos = categories.Select(MapToDto);
                return Ok(categoryDtos);
            }

            [HttpGet("parents")]
            public async Task<IActionResult> GetParents()
            {
                var categories = await _unitOfWork.Categories.GetParentCategoriesAsync();
                var categoryDtos = categories.Select(MapToDto);
                return Ok(categoryDtos);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var category = await _unitOfWork.Categories.GetWithSubCategoriesAsync(id);
                if (category == null) return NotFound();
                return Ok(MapToDto(category));
            }

            [HttpGet("{id}/subcategories")]
            public async Task<IActionResult> GetSubCategories(int id)
            {
                var subCategories = await _unitOfWork.Categories.GetSubCategoriesAsync(id);
                var dtos = subCategories.Select(MapToDto);
                return Ok(dtos);
            }

            [Authorize(Roles = "Admin")]
            [HttpPost]
            public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
            {
                var category = new Category
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    ParentCategoryId = dto.ParentCategoryId
                };

                await _unitOfWork.Categories.AddAsync(category);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = category.Id }, MapToDto(category));
            }

            [Authorize(Roles = "Admin")]
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
            {
                var category = await _unitOfWork.Categories.GetByIdAsync(id);
                if (category == null) return NotFound();

                category.Name = dto.Name;
                category.Description = dto.Description;
                category.IsActive = dto.IsActive;

                await _unitOfWork.Categories.UpdateAsync(category);
                await _unitOfWork.SaveChangesAsync();

                return Ok(MapToDto(category));
            }

            [Authorize(Roles = "Admin")]
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var category = await _unitOfWork.Categories.GetByIdAsync(id);
                if (category == null) return NotFound();

                category.IsDeleted = true;
                await _unitOfWork.Categories.UpdateAsync(category);
                await _unitOfWork.SaveChangesAsync();

                return NoContent();
            }

            private CategoryDto MapToDto(Category category)
            {
                return new CategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    ParentCategoryId = category.ParentCategoryId,
                    IsActive = category.IsActive,
                    SubCategories = category.SubCategories?.Select(MapToDto).ToList() ?? new()
                };
            }
        }
    
}
