using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CsvHelper;
using CsvHelper.Configuration;

namespace StoreApp.Infrastructure.Services.Implementation
{
    /// <inheritdoc/>
    public class TsvReader : ITsvReader
    {
        private class DateTimeConverter : CsvHelper.TypeConversion.DateTimeConverter
        {
            public override object ConvertFromString(string text, IReaderRow row, MemberMapData memberMapData) =>
                base.ConvertFromString(text.Trim('\r').TrimEnd('Z'), row, memberMapData);
        }
        
        public IEnumerable<T> ReadAll<T>(Stream inputStream)
        {
            inputStream.Position = 0;
            
            using var reader = new StreamReader(inputStream);
            using var csv = new CsvHelper.CsvReader(reader, new Configuration
            {
                Delimiter = "\t",
                IgnoreBlankLines = true
            });
            csv.Configuration.TypeConverterCache.AddConverter<DateTime>(new DateTimeConverter());
            
            return csv.GetRecords<T>().ToList();
        }

        public IEnumerable<T> ReadAllFromEmbeddedResource<T>(string resourceName)
        {
            var stream = GetEmbeddedFileStream(resourceName);
            
            return this.ReadAll<T>(stream);
        }

        private Stream GetEmbeddedFileStream(string fileName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            
            string resourcePath = assembly.GetManifestResourceNames()
                .Single(str => str.EndsWith(fileName));

            return assembly.GetManifestResourceStream(resourcePath);
        }
    }
}