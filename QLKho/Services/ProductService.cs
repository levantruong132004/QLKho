using Couchbase;
using Couchbase.KeyValue;
using Couchbase.Query;
using QLKho.Models;
using QLKho.Helpers;

namespace QLKho.Services
{
    public class ProductService
    {
        private readonly ICluster _cluster;
        private readonly ICouchbaseCollection _collection;
        private readonly ICouchbaseCollection _priceHistoryCollection;

        public ProductService()
        {
            _cluster = CouchbaseConfig.GetCluster().Result;
            var bucket = _cluster.BucketAsync("shopdb").Result;
            _collection = bucket.Scope("_default").Collection("products");
            _priceHistoryCollection = bucket.Scope("_default").Collection("price_history");
        }

        public async Task<List<Product>> GetAll(string? keyword = null, string? categoryId = null)
        {
            var statement = @"SELECT p.*
                               FROM `shopdb`.`_default`.`products` p
                               WHERE ($keyword IS NULL OR LOWER(p.name) LIKE LOWER('%' || $keyword || '%')
                                      OR LOWER(p.productId) LIKE LOWER('%' || $keyword || '%'))
                                 AND ($categoryId IS NULL OR p.categoryId = $categoryId)";

            var result = await _cluster.QueryAsync<Product>(statement, opts =>
            {
                opts.Parameter("keyword", string.IsNullOrWhiteSpace(keyword) ? null : keyword);
                opts.Parameter("categoryId", string.IsNullOrWhiteSpace(categoryId) ? null : categoryId);
            });

            return await result.Rows.ToListAsync();
        }

        public async Task<Product?> GetById(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
            {
                return null;
            }

            try
            {
                // Ưu tiên lấy theo document key = productId
                var get = await _collection.GetAsync(productId);
                var product = get.ContentAs<Product>();

                if (string.IsNullOrWhiteSpace(product.id))
                {
                    product.id = product.productId ?? productId;
                }

                return product;
            }
            catch (Couchbase.Core.Exceptions.KeyValue.DocumentNotFoundException)
            {
                // Fallback: tìm theo field productId trong document (xử lý dữ liệu cũ)
                var statement = @"SELECT p.*
                                   FROM `shopdb`.`_default`.`products` p
                                   WHERE p.productId = $productId
                                   LIMIT 1";

                var result = await _cluster.QueryAsync<Product>(statement, opts =>
                {
                    opts.Parameter("productId", productId);
                });

                var list = await result.Rows.ToListAsync();
                return list.FirstOrDefault();
            }
        }

        public async Task Create(Product p)
        {
            p.id = IdGenerator.GenerateProductId();
            p.productId = p.id;
            
            if (string.IsNullOrWhiteSpace(p.id))
            {
                throw new Exception("Không thể tạo ID cho sản phẩm");
            }
            
            Console.WriteLine($"Creating product with ID: {p.id}");
            
            try
            {
                await _collection.InsertAsync(p.productId, p);
                Console.WriteLine($"Product {p.id} created successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating product: {ex.Message}");
                throw new Exception($"Lỗi khi tạo sản phẩm: {ex.Message}");
            }
        }

        public async Task Update(Product p, string? changedBy = null)
        {
            // Get old product to compare prices
            var oldProduct = await GetById(p.productId);
            
            if (oldProduct != null)
            {
                // Check if prices changed
                if (oldProduct.price.importPrice != p.price.importPrice || 
                    oldProduct.price.sellPrice != p.price.sellPrice)
                {
                    await SavePriceHistory(new PriceHistory
                    {
                        productId = p.productId,
                        oldImportPrice = oldProduct.price.importPrice,
                        newImportPrice = p.price.importPrice,
                        oldSellPrice = oldProduct.price.sellPrice,
                        newSellPrice = p.price.sellPrice,
                        changedDate = DateTime.Now,
                        changedBy = changedBy ?? "System"
                    });
                }
            }

            await _collection.UpsertAsync(p.productId, p);
        }

        public async Task Delete(string id)
        {
            try
            {
                await _collection.RemoveAsync(id);
            }
            catch (Couchbase.Core.Exceptions.KeyValue.DocumentNotFoundException)
            {
                // ignore if not exists
            }
        }

        public async Task SavePriceHistory(PriceHistory priceHistory)
        {
            priceHistory.id = IdGenerator.GeneratePriceHistoryId();
            await _priceHistoryCollection.InsertAsync(priceHistory.id, priceHistory);
        }

        public async Task<List<PriceHistory>> GetPriceHistory(string productId)
        {
            var statement = @"SELECT ph.*
                               FROM `shopdb`.`_default`.`price_history` ph
                               WHERE ph.productId = $productId
                               ORDER BY ph.changedDate DESC";

            var result = await _cluster.QueryAsync<PriceHistory>(statement, opts =>
            {
                opts.Parameter("productId", productId);
            });

            return await result.Rows.ToListAsync();
        }
    }
}
