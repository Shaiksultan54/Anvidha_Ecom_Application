using Anvidha.Application.Common.IRepositories;
using Anvidha.Application.DTOs.Brands;
using Anvidha.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Anvidha_Ecom.API.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class BrandsController : ControllerBase
        {
            private readonly IUnitOfWork _unitOfWork;

            public BrandsController(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var brands = await _unitOfWork.Brands.GetAllAsync();
                var brandDtos = brands.Select(b => new BrandDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    Description = b.Description,
                    LogoUrl = b.LogoUrl,
                    IsActive = b.IsActive
                });
                return Ok(brandDtos);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var brand = await _unitOfWork.Brands.GetByIdAsync(id);
                if (brand == null) return NotFound();

                var dto = new BrandDto
                {
                    Id = brand.Id,
                    Name = brand.Name,
                    Description = brand.Description,
                    LogoUrl = brand.LogoUrl,
                    IsActive = brand.IsActive
                };
                return Ok(dto);
            }

            [Authorize(Roles = "Admin")]
            [HttpPost]
            public async Task<IActionResult> Create([FromBody] CreateBrandDto dto)
            {
                var brand = new Brand
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    LogoUrl = dto.LogoUrl
                };

                await _unitOfWork.Brands.AddAsync(brand);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = brand.Id }, brand);
            }

            [Authorize(Roles = "Admin")]
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] UpdateBrandDto dto)
            {
                var brand = await _unitOfWork.Brands.GetByIdAsync(id);
                if (brand == null) return NotFound();

                brand.Name = dto.Name;
                brand.Description = dto.Description;
                brand.LogoUrl = dto.LogoUrl;
                brand.IsActive = dto.IsActive;

                await _unitOfWork.Brands.UpdateAsync(brand);
                await _unitOfWork.SaveChangesAsync();

                return Ok(brand);
            }

            [Authorize(Roles = "Admin")]
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var brand = await _unitOfWork.Brands.GetByIdAsync(id);
                if (brand == null) return NotFound();

                brand.IsDeleted = true;
                await _unitOfWork.Brands.UpdateAsync(brand);
                await _unitOfWork.SaveChangesAsync();

                return NoContent();
            }
        }
    
}
