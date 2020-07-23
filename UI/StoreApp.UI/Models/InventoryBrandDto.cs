using System.ComponentModel;

namespace StoreApp.UI.Models
{
    /// <summary>
    /// Inventory brand item
    /// </summary>
    [DisplayName("InventoryBrandItem")]
    public class InventoryBrandDto
    {
        /// <summary>
        /// Brand id
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Brand name
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Sum of all received items by brand
        /// </summary>
        public int Quantity { get; set; }
    }
}