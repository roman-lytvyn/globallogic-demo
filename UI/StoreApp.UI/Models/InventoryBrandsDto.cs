using System.ComponentModel;

namespace StoreApp.UI.Models
{
    /// <summary>
    /// Inventory by brands
    /// </summary>
    [DisplayName("BrandsList")]
    public class InventoryBrandsDto
    {
        /// <summary>
        /// Count of non filtered items
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// Array of InventoryBrandDto items
        /// </summary>
        public InventoryBrandDto[] Items { get; set; }
    }
}