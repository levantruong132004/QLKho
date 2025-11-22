using Couchbase;
using Couchbase.Query;
using Couchbase.KeyValue;
using QLKho.Models;
using QLKho.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QLKho.Services
{
    public class ImportService
    {
        private readonly ICluster _cluster;
        private readonly ICouchbaseCollection _collection;
        private readonly StockService _stockService;

        public ImportService()
        {
            _cluster = CouchbaseConfig.GetCluster().Result;
            var bucket = _cluster.BucketAsync("shopdb").Result;
            _collection = bucket.Scope("_default").Collection("imports");
            _stockService = new StockService();
        }

        public async Task<List<Import>> GetAll()
        {
            var statement = "SELECT i.* FROM `shopdb`.`_default`.`imports` i ORDER BY i.importDate DESC";
            var result = await _cluster.QueryAsync<Import>(statement);
            return await result.Rows.ToListAsync();
        }

        public async Task<Import?> GetById(string id)
        {
            try
            {
                var result = await _collection.GetAsync(id);
                return result.ContentAs<Import>();
            }
            catch (Couchbase.Core.Exceptions.KeyValue.DocumentNotFoundException)
            {
                return null;
            }
        }

        public async Task Create(Import import)
        {
            // Generate IDs
            import.id = IdGenerator.GenerateImportId();
            import.importId = import.id;
            import.createdAt = DateTime.Now;
            import.updatedAt = DateTime.Now;

            if (string.IsNullOrWhiteSpace(import.id))
            {
                throw new Exception("Không thể tạo ID cho phiếu nhập");
            }

            // Calculate total amount
            import.totalAmount = 0;
            if (import.items != null)
            {
                foreach (var item in import.items)
                {
                    import.totalAmount += item.quantity * item.importPrice;
                }
            }

            Console.WriteLine($"Creating import with ID: {import.id}");

            // Save import
            try
            {
                await _collection.InsertAsync(import.id, import);
                Console.WriteLine($"Import {import.id} created successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating import: {ex.Message}");
                throw new Exception($"Lỗi khi tạo phiếu nhập: {ex.Message}");
            }

            // Update stock for each item
            if (import.items != null)
            {
                foreach (var item in import.items)
                {
                    await _stockService.UpdateStock(
                        item.productId,
                        item.quantity,
                        "import",
                        import.importId
                    );
                }
            }
        }

        public async Task Update(Import import)
        {
            import.updatedAt = DateTime.Now;
            await _collection.UpsertAsync(import.id, import);
        }

        public async Task Delete(string id)
        {
            try
            {
                await _collection.RemoveAsync(id);
            }
            catch (Couchbase.Core.Exceptions.KeyValue.DocumentNotFoundException)
            {
                // Ignore if already deleted
            }
        }

        public async Task<List<Import>> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            var statement = @"SELECT i.* 
                               FROM `shopdb`.`_default`.`imports` i 
                               WHERE i.importDate >= $startDate AND i.importDate <= $endDate
                               ORDER BY i.importDate DESC";

            var result = await _cluster.QueryAsync<Import>(statement, opts =>
            {
                opts.Parameter("startDate", startDate);
                opts.Parameter("endDate", endDate);
            });

            return await result.Rows.ToListAsync();
        }

        public async Task<int> GetTotalCost(DateTime startDate, DateTime endDate)
        {
            var statement = @"SELECT SUM(i.totalAmount) as total
                               FROM `shopdb`.`_default`.`imports` i 
                               WHERE i.importDate >= $startDate AND i.importDate <= $endDate";

            var result = await _cluster.QueryAsync<dynamic>(statement, opts =>
            {
                opts.Parameter("startDate", startDate);
                opts.Parameter("endDate", endDate);
            });

            var rows = await result.Rows.ToListAsync();
            if (rows.Count > 0 && rows[0].total != null)
            {
                return (int)rows[0].total;
            }

            return 0;
        }
    }
}
