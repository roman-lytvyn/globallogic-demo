using System.Linq;

namespace StoreApp.Infrastructure.Repository
{
    public class PaginatedList<T>
    {
        public T[] Items { get; set; }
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