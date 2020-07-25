using System.ComponentModel;
using System.Diagnostics;

namespace StoreApp.Domain
{
    /// <summary>
    /// Inventory brand item
    /// </summary>
    [DisplayName("InventoryBrandItem")]
    [DebuggerDisplay("{ToString()}")]
    public class InventoryBrand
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
        public override bool Equals(object other) => other is InventoryBrand l && Equals(l);
        public bool Equals(InventoryBrand other) => Id == other.Id;
        public override int GetHashCode() => Id.GetHashCode();
        public override string ToString() => $"{Id} -> {Name} -> {Quantity}";
    }
}