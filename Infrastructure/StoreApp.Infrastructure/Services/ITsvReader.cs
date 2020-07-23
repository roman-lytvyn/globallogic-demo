using System.Collections.Generic;
using System.IO;

namespace StoreApp.Infrastructure.Services
{
    /// <summary>
    /// Tab separated values reader
    /// </summary>
    public interface ITsvReader
    {
        /// <summary>
        /// Read all rows from .tsv stream and convert each into specific type  
        /// </summary>
        /// <param name="inputStream">Stream with tab separated values</param>
        /// <typeparam name="T">Specific type of entity</typeparam>
        /// <returns>Enumerable of <typeparamref name="T"/></returns>
        IEnumerable<T> ReadAll<T>(Stream inputStream);

        /// <summary>
        /// Read all rows from embedded .tsv file and convert each into specific type 
        /// </summary>
        /// <param name="resourceName">Embedded resource file name</param>
        /// <typeparam name="T">Any class</typeparam>
        /// <returns>Enumerable of <typeparamref name="T"/></returns>
        IEnumerable<T> ReadAllFromEmbeddedResource<T>(string resourceName);
    }
}