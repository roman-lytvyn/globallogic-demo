using System;

namespace StoreApp.Domain
{
    /// <summary>
    /// Clothing brand
    /// </summary>
    public class Brand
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
        /// History of received items
        /// </summary>
        public BrandQuantity[] QuantityHistory { get; set; }
    }
}