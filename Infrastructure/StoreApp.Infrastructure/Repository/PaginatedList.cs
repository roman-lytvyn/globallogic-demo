using System.Linq;

namespace StoreApp.Infrastructure.Repository
{
    /// <summary>
    /// Paged and/or sorted list of <typeparamref name="T"/> items with total number of items 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PaginatedList<T>
    {
        /// <summary>
        /// Array of <typeparamref name="T"/> items
        /// </summary>
        public T[] Items { get; set; }
        /// <summary>
        /// Count of non filtered items
        /// </summary>
        public int TotalCount { get; set; }

        public static PaginatedList<T> Create<T>(IQueryable<T> source,
            string orderBy, int? pageIndex, int? pageSize) where T : class =>
            new PaginatedList<T>
            {
                TotalCount = source.Count(),
                Items = source.PagedAndOrderedQuery(orderBy ?? "", pageIndex ?? 1, pageSize ?? 20).ToArray()
            };
    }
}