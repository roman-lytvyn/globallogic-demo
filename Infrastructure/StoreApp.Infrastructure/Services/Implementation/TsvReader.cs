using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper.Configuration;

namespace StoreApp.Infrastructure.Services.Implementation
{
    /// <summary>
    /// Tab separated values stream reader
    /// </summary>
    internal class TsvReader : ITsvReader
    {
        /// <summary>
        /// Read all rows from .tsv stream and converts each into <typeparamref name="T"/> type  
        /// </summary>
        /// <param name="inputStream">Stream with tab separated values</param>
        /// <typeparam name="T">Specific type of entity</typeparam>
        /// <returns>Enumerable of <typeparamref name="T"/></returns>
        public IEnumerable<T> ReadAll<T>(Stream inputStream)
        {
            inputStream.Position = 0;
            
            using var reader = new StreamReader(inputStream);
            using var csv = new CsvHelper.CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "\t"
            });
            
            return csv.GetRecords<T>();
        }
    }
}