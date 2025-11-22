using Couchbase;
using Couchbase.KeyValue;
using Couchbase.Query;
using QLKho.Models;
using QLKho.Helpers;

namespace QLKho.Services
{
    public class CategoryService
    {
        private readonly ICluster _cluster;
        private readonly ICouchbaseCollection _collection;

        public CategoryService()
        {
            _cluster = CouchbaseConfig.GetCluster().Result;
            var bucket = _cluster.BucketAsync("shopdb").Result;
            _collection = bucket.Scope("_default").Collection("categories");
        }

        public async Task<List<Category>> GetAll()
        {
            var statement = "SELECT c.* FROM `shopdb`.`_default`.`categories` c ORDER BY c.name";
            var result = await _cluster.QueryAsync<Category>(statement);
            return await result.Rows.ToListAsync();
        }

        public async Task<Category?> GetById(string id)
        {
            try
            {
                var get = await _collection.GetAsync(id);
                return get.ContentAs<Category>();
            }
            catch (Couchbase.Core.Exceptions.KeyValue.DocumentNotFoundException)
            {
                return null;
            }
        }

        public async Task Create(Category c)
        {
            c.id = IdGenerator.GenerateCategoryId();
            c.categoryId = c.id;
            
            if (string.IsNullOrWhiteSpace(c.id))
            {
                throw new Exception("Không thể tạo ID cho danh mục");
            }
            
            // Log to file for debugging
            try
            {
                File.AppendAllText("category_service_log.txt", 
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Creating category with ID: {c.id}, Name: {c.name}\n");
            }
            catch { }
            
            try
            {
                await _collection.InsertAsync(c.categoryId, c);
                
                // Log success
                try
                {
                    File.AppendAllText("category_service_log.txt", 
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Category {c.id} created successfully\n");
                }
                catch { }
            }
            catch (Exception ex)
            {
                // Log error
                try
                {
                    File.AppendAllText("category_service_log.txt", 
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR creating category: {ex.Message}\nStack: {ex.StackTrace}\n");
                }
                catch { }
                
                throw new Exception($"Lỗi khi tạo danh mục: {ex.Message}");
            }
        }

        public async Task Update(Category c)
        {
            await _collection.UpsertAsync(c.categoryId, c);
        }

        public async Task Delete(string id)
        {
            // Check if category has products
            var productCount = await GetProductCount(id);
            if (productCount > 0)
            {
                throw new Exception($"Không thể xóa danh mục này vì có {productCount} sản phẩm đang sử dụng");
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

        public async Task<int> GetProductCount(string categoryId)
        {
            var statement = @"SELECT COUNT(*) as count 
                               FROM `shopdb`.`_default`.`products` p 
                               WHERE p.categoryId = $categoryId";

            var result = await _cluster.QueryAsync<dynamic>(statement, opts =>
            {
                opts.Parameter("categoryId", categoryId);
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
