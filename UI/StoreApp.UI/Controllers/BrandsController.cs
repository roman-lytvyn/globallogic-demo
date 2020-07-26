using System;
using System.Linq;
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
    [FormatFilter]
    [Route("api/{format}/[controller]")]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IBrandQuantityRepository _quantityHistoryRepository;

        public BrandsController(IBrandRepository brandRepository, IBrandQuantityRepository quantityHistoryRepository)
        {
            _brandRepository = brandRepository;
            _quantityHistoryRepository = quantityHistoryRepository;
        }

        /// <summary>
        /// Get sum of inventory for all brands
        /// </summary>
        /// <param name="orderBy">Order </param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult<InventoryBrandsDto> Get(string orderBy, int? pageIndex, int? pageSize)
        {
            var sourceItems = _brandRepository.GetSumOfInventoryForAllBrands(orderBy, pageIndex, pageSize);

            return new InventoryBrandsDto
            {
                Items = sourceItems.Items.Select(ToInventoryBrandDto).ToArray(),
                TotalCount = sourceItems.TotalCount
            };
        }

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
        public ActionResult<BrandDto> GetBrand(int id)
        {
            var brand = _brandRepository.GetById(id);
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
        public ActionResult UpdateBrand(int id, BrandDto brandDTO)
        {
            var brand = _brandRepository.GetById(id);
            if (brand == null) return NotFound();
            
            if (id != brandDTO?.Id) return BadRequest();

            try
            {
                foreach (var quantity in brand.QuantityHistory.ToList())
                    _quantityHistoryRepository.Delete(quantity);
                
                brand.Name = brandDTO.Name;
                brand.QuantityHistory = brandDTO.QuantityHistory.Select(x => new BrandQuantity
                {
                    Brand = brand,
                    Quantity = x.Quantity,
                    TimeReceived = x.TimeReceived
                }).ToArray();
                
                _brandRepository.Update(brand);
            }
            catch (Exception)
            {
                if (!BrandExists(id))
                    return NotFound();
            }

            return NoContent();
        }

        /// <summary>
        /// Create brand
        /// </summary>
        /// <param name="brandDto">Brand details</param>
        /// <returns>Returns the newly created brand</returns>
        /// <response code="200">If the brand is created</response>
        /// <response code="400">If the brand is null</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public ActionResult<BrandDto> CreateBrand(BrandDto brandDto)
        {
            if (brandDto == null) return BadRequest();
            
            var brand = new Brand
            {
                Name = brandDto.Name,
                QuantityHistory = brandDto.QuantityHistory?.Select(x => new BrandQuantity
                {
                    Quantity = x.Quantity,
                    TimeReceived = x.TimeReceived
                })?.ToArray()
            };

            _brandRepository.Add(brand);

            return ToBrandDto(brand);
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
        public ActionResult DeleteBrand(int id)
        {
            var brand = _brandRepository.GetById(id);
            if (brand == null) return NotFound();

            _brandRepository.Delete(brand);
            return NoContent();
        }

        private bool BrandExists(int id) => _brandRepository.GetById(id) != null;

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

        private static InventoryBrandDto ToInventoryBrandDto(InventoryBrand inventoryBrand) => new InventoryBrandDto
        {
            Id = inventoryBrand.Id,
            Name = inventoryBrand.Name,
            Quantity = inventoryBrand.Quantity
        };
    }
}
