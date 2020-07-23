using System.ComponentModel;

namespace StoreApp.UI.Models
{
    /// <summary>
    /// Brand
    /// </summary>
    [DisplayName("Brand")]
    public class BrandDto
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
        /// Received quantity by brand
        /// </summary>
        public QuantityHistoryDto[] QuantityHistory { get; set; }
    }
}