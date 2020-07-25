using System.IO;
using System.Linq;
using System.Text;
using DeepEqual.Syntax;
using NUnit.Framework;
using StoreApp.Infrastructure.Services.Implementation;

namespace StoreApp.Infrastructure.Tests
{
    public class TsvReaderTests
    {
        public class SomeClass
        {
            public int BRAND_ID { get; set; }
            public string Name { get; set; }
        }
        private static TsvReader CreateTsvReader() => new TsvReader();
        [Test]
        public void when_read_tsv_file_from_stream_with_header_and_1_row_then_should_return_serialized_object()
        {
            //arrange
            var reader = CreateTsvReader();
            
            var sb = new StringBuilder();
            sb.AppendLine("\"BRAND_ID\"	\"Name\"");
            sb.AppendLine("1	\"Nike\"");
            
            //act
            var items = reader.ReadAll<SomeClass>(new MemoryStream(Encoding.UTF8.GetBytes(sb.ToString()))).ToArray();
            
            //assert
            Assert.That(items, Has.One.Items);
            items[0].ShouldDeepEqual(new SomeClass {BRAND_ID = 1, Name = "Nike"});

        }
    }
}