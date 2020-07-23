using System;

namespace StoreApp.Domain
{
    /// <summary>
    /// Received quantity by specific brand
    /// </summary>
    public class BrandQuantity
    {
        /// <summary>
        /// Received quantity id
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Brand
        /// </summary>
        public virtual Brand Brand { get; set; }
        /// <summary>
        /// Number of received items
        /// </summary>
        public int Quantity { get; set; }
        /// <summary>
        /// Received date
        /// </summary>
        public DateTime TimeReceived { get; set; }
    }
}