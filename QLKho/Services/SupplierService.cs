using Couchbase;
using Couchbase.KeyValue;
using Couchbase.Query;
using QLKho.Models;
using QLKho.Helpers;

namespace QLKho.Services
{
    public class SupplierService
    {
        private readonly ICluster _cluster;
        private readonly ICouchbaseCollection _collection;

        public SupplierService()
        {
            _cluster = CouchbaseConfig.GetCluster().Result;
            var bucket = _cluster.BucketAsync("shopdb").Result;
            _collection = bucket.Scope("_default").Collection("suppliers");
        }

        public async Task<List<Supplier>> GetAll()
        {
            var statement = "SELECT s.* FROM `shopdb`.`_default`.`suppliers` s ORDER BY s.name";
            var result = await _cluster.QueryAsync<Supplier>(statement);
            return await result.Rows.ToListAsync();
        }

        public async Task<Supplier?> GetById(string id)
        {
            try
            {
                var get = await _collection.GetAsync(id);
                return get.ContentAs<Supplier>();
            }
            catch (Couchbase.Core.Exceptions.KeyValue.DocumentNotFoundException)
            {
                return null;
            }
        }

        public async Task Create(Supplier s)
        {
            s.id = IdGenerator.GenerateSupplierId();
            s.supplierId = s.id;
            
            if (string.IsNullOrWhiteSpace(s.id))
            {
                throw new Exception("Không thể tạo ID cho nhà cung cấp");
            }
            
            Console.WriteLine($"Creating supplier with ID: {s.id}");
            
            try
            {
                await _collection.InsertAsync(s.supplierId, s);
                Console.WriteLine($"Supplier {s.id} created successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating supplier: {ex.Message}");
                throw new Exception($"Lỗi khi tạo nhà cung cấp: {ex.Message}");
            }
        }

        public async Task Update(Supplier s)
        {
            await _collection.UpsertAsync(s.supplierId, s);
        }

        public async Task Delete(string id)
        {
            // Check if supplier has products
            var productCount = await GetProductCount(id);
            if (productCount > 0)
            {
                throw new Exception($"Không thể xóa nhà cung cấp này vì có {productCount} sản phẩm đang sử dụng");
            }

            try
            {
                await _collection.RemoveAsync(id);
            }
            catch (Couchbase.Core.Exceptions.KeyValue.DocumentNotFoundException)
            {
                // Ignore if already deleted
            }
        }

        public async Task<int> GetProductCount(string supplierId)
        {
            var statement = @"SELECT COUNT(*) as count 
                               FROM `shopdb`.`_default`.`products` p 
                               WHERE p.supplierId = $supplierId";

            var result = await _cluster.QueryAsync<dynamic>(statement, opts =>
            {
                opts.Parameter("supplierId", supplierId);
            });

            var rows = await result.Rows.ToListAsync();
            if (rows.Count > 0 && rows[0].count != null)
            {
                return (int)(long)rows[0].count;
            }

            return 0;
        }
    }
}
