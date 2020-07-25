using System;
using System.Diagnostics;

namespace StoreApp.Domain
{
    /// <summary>
    /// Received quantity by specific brand
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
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
        
        public override bool Equals(object other) => other is BrandQuantity l && Equals(l);
        public bool Equals(BrandQuantity other) => Id == other.Id;
        public override int GetHashCode() => Id.GetHashCode();
        public override string ToString() => $"{Id} -> {Quantity} -> {TimeReceived:s}";
    }
}