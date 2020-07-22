using System.Collections.Generic;
using System.IO;

namespace StoreApp.Infrastructure
{
    public interface ITsvReader
    {
        IEnumerable<T> ReadAll<T>(Stream inputStream);
    }
}