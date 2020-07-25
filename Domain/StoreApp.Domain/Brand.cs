using System.Collections.Generic;
using System.Diagnostics;

namespace StoreApp.Domain
{
    /// <summary>
    /// Brand
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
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
        public virtual ICollection<BrandQuantity> QuantityHistory { get; set; }

        public override bool Equals(object other) => other is Brand l && Equals(l);
        public bool Equals(Brand other) => Id == other.Id;
        public override int GetHashCode() => Id.GetHashCode();
        public override string ToString() => $"[{Id}, {Name}]";
    }
}