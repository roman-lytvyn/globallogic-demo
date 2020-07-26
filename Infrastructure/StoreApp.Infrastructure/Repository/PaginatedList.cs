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
    }
}