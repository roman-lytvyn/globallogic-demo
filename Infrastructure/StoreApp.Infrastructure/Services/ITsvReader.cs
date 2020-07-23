using System.Collections.Generic;
using System.IO;

namespace StoreApp.Infrastructure.Services
{
    /// <summary>
    /// Tab separated values stream reader
    /// </summary>
    public interface ITsvReader
    {
        /// <summary>
        /// Read all rows from .tsv stream and converts each into <typeparamref name="T"/> type  
        /// </summary>
        /// <param name="inputStream">Stream with tab separated values</param>
        /// <typeparam name="T">Specific type of entity</typeparam>
        /// <returns>Enumerable of <typeparamref name="T"/></returns>
        IEnumerable<T> ReadAll<T>(Stream inputStream);
    }
}