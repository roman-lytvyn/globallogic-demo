using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StoreApp.Domain;
using StoreApp.Infrastructure.Repository;
using StoreApp.UI.Models;

namespace StoreApp.UI.Controllers
{
    /// <summary>
    /// Brands
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandRepository _brandRepository;

        public BrandsController(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        /// <summary>
        /// Get sum of inventory for all brands
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult<IEnumerable<InventoryBrandDto>> Get() =>
            _brandRepository.GetAll().Select(x => new InventoryBrandDto
            {
                Id = x.Id,
                Name = x.Name,
                Quantity = x.QuantityHistory.Sum(_ => _.Quantity)
            }).ToList();

        /// <summary>
        /// Single brand details
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Brand info</returns>
        /// <response code="200">Returns the brand object</response>
        /// <response code="404">If the brand is not found</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)] 
        [HttpGet("{id}")]
        public async Task<ActionResult<BrandDto>> GetBrand(int id)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            if (brand == null) return NotFound();
            
            return ToBrandDto(brand);
        }

        /// <summary>
        /// Update brand details
        /// </summary>
        /// <param name="id">Brand id</param>
        /// <param name="brandDTO">Brand info</param>
        /// <returns></returns>
        /// <response code="204">Returns if brand successfully updated</response>
        /// <response code="400">If the brand id from query string is not equal of brand id from body</response>
        /// <response code="404">If the brand is not found</response>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBrand(int id, BrandDto brandDTO)
        {
            if (id != brandDTO?.Id) return BadRequest();

            var brand = await _brandRepository.GetByIdAsync(id);
            if (brand == null) return NotFound();

            brand.Name = brand.Name;
            brand.QuantityHistory = brandDTO.QuantityHistory.Select(x => new BrandQuantity
            {
                Id = x.Id,
                Brand = brand,
                Quantity = x.Quantity,
                TimeReceived = x.TimeReceived
            }).ToArray();

            try
            {
                await _brandRepository.UpdateAsync(brand);
            }
            catch (Exception)
            {
                if (!await BrandExists(id))
                    return NotFound();
            }

            return NoContent();
        }

        /// <summary>
        /// Create brand
        /// </summary>
        /// <param name="brandDto">Brand details</param>
        /// <returns>Returns the newly created brand</returns>
        /// <response code="201">If the brand is created</response>
        /// <response code="400">If the brand is null</response>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<BrandDto>> CreateBrand(BrandDto brandDto)
        {
            if (brandDto == null) return BadRequest();
            
            var brand = new Brand
            {
                Name = brandDto.Name,
                QuantityHistory = brandDto.QuantityHistory?.Select(x => new BrandQuantity
                {
                    Quantity = x.Quantity,
                    TimeReceived = x.TimeReceived
                }).ToArray()
            };

            await _brandRepository.AddAsync(brand);

            return CreatedAtAction(
                nameof(GetBrand),
                new {id = brand.Id},
                ToBrandDto(brand));
        }

        /// <summary>
        /// Delete brand
        /// </summary>
        /// <param name="id">Brand id</param>
        /// <returns>Returns successfully deleted brand</returns>
        /// <response code="204">If the brand is deleted</response>
        /// <response code="404">If the brand is not found</response>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBrand(int id)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            if (brand == null) return NotFound();

            await _brandRepository.DeleteAsync(brand);
            return NoContent();
        }

        private async Task<bool> BrandExists(int id)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            
            return brand != null;
        }

        private static BrandDto ToBrandDto(Brand brand) =>
            new BrandDto
            {
                Id = brand.Id,
                Name = brand.Name,
                QuantityHistory = (brand.QuantityHistory ?? Array.Empty<BrandQuantity>()).Select(x => new QuantityHistoryDto
                {
                    Id = x.Id,
                    Quantity = x.Quantity,
                    TimeReceived = x.TimeReceived
                }).ToArray()
            };
    }
}
