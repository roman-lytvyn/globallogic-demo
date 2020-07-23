using System;
using System.Linq;
using Microsoft.EntityFrameworkCore.Migrations;
using StoreApp.Infrastructure.Services;
using StoreApp.Infrastructure.Services.Implementation;

namespace StoreApp.Infrastructure.Migrations
{
    public partial class ImportDataFromFiles : Migration
    {
        public class Brand
        {
            public int BRAND_ID { get; set; }
            public string Name { get; set; }
        }

        public class BrandQuantity
        {
            public int BRAND_ID { get; set; }
            public int QUANTITY { get; set; }
            public DateTime TIME_RECEIVED { get; set; }
        }
        
        private readonly ITsvReader _tsvReader;

        public ImportDataFromFiles()
        {
            _tsvReader = new TsvReader();
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var brands = _tsvReader.ReadAllFromEmbeddedResource<Brand>("Brands.tsv")
                .Select(x => new object[] {x.BRAND_ID, x.Name})
                .ToArray();

            var quantityHistory =
                _tsvReader.ReadAllFromEmbeddedResource<BrandQuantity>("Brand_Quantity_Time_Received.tsv")
                    .Select((x, i) => new object[] {i + 1, x.BRAND_ID, x.QUANTITY, x.TIME_RECEIVED})
                    .ToArray();

            foreach (var brand in brands)
                migrationBuilder.InsertData("Brands", new[] {"Id", "Name"}, brand);

            foreach (var quantity in quantityHistory)
                migrationBuilder.InsertData("BrandQuantity", new[] {"Id", "BrandId", "Quantity", "TimeReceived"},
                    quantity);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException();
        }
    }
}