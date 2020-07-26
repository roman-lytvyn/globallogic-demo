using System;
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
        public class Brand
        {
            public int BRAND_ID { get; set; }
            public string Name { get; set; }
        }
        
        public class Quantity
        {
            public int BRAND_ID { get; set; }
            public int QUANTITY { get; set; }
            public DateTime TIME_RECEIVED { get; set; }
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
            var items = reader.ReadAll<Brand>(new MemoryStream(Encoding.UTF8.GetBytes(sb.ToString()))).ToArray();
            
            //assert
            Assert.That(items, Has.One.Items);
            items[0].ShouldDeepEqual(new Brand {BRAND_ID = 1, Name = "Nike"});

        }

        [Test]
        public void when_read_tsv_file_with_extra_mac_os_line_break_should_not_return_bad_data()
        {
            // arrange
            var reader = CreateTsvReader();
            
            var sb = new StringBuilder();
            sb.Append("\"TIME_RECEIVED\"	\"QUANTITY\"	\"BRAND_ID\"\r");
            sb.Append("\r2018-10-01T07:12:00.0000000Z	12	1\r");
            
            //act
            var items = reader.ReadAll<Quantity>(new MemoryStream(Encoding.UTF8.GetBytes(sb.ToString()))).ToArray();
            
            //assert
            Assert.That(items, Has.One.Items);
            items[0].ShouldDeepEqual(new Quantity
                {BRAND_ID = 1, QUANTITY = 12, TIME_RECEIVED = new DateTime(2018, 10, 1, 7, 12, 0)});
        }
    }
}