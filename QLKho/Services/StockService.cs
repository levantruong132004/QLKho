using Couchbase;
using Couchbase.KeyValue;
using Couchbase.Query;
using QLKho.Models;
using QLKho.Helpers;

namespace QLKho.Services
{
    public class StockService
    {
        private readonly ICluster _cluster;
        private readonly ICouchbaseCollection _stockCollection;
        private readonly ICouchbaseCollection _stockHistoryCollection;

        public StockService()
        {
            _cluster = CouchbaseConfig.GetCluster().Result;
            var bucket = _cluster.BucketAsync("shopdb").Result;
            _stockCollection = bucket.Scope("_default").Collection("stock");
            _stockHistoryCollection = bucket.Scope("_default").Collection("stock_history");
        }

        public async Task<List<Stock>> GetAll()
        {
            var statement = "SELECT s.* FROM `shopdb`.`_default`.`stock` s ORDER BY s.lastUpdate DESC";
            var result = await _cluster.QueryAsync<Stock>(statement);
            return await result.Rows.ToListAsync();
        }

        public async Task<List<Stock>> GetByWarehouse(string warehouse)
        {
            var statement = @"SELECT s.* 
                               FROM `shopdb`.`_default`.`stock` s 
                               WHERE s.warehouse = $warehouse
                               ORDER BY s.lastUpdate DESC";
            
            var result = await _cluster.QueryAsync<Stock>(statement, opts =>
            {
                opts.Parameter("warehouse", warehouse);
            });
            
            return await result.Rows.ToListAsync();
        }

        public async Task<List<Stock>> GetLowStock(int threshold = 50)
        {
            var statement = @"SELECT s.* 
                               FROM `shopdb`.`_default`.`stock` s 
                               WHERE s.quantity <= $threshold
                               ORDER BY s.quantity ASC";
            
            var result = await _cluster.QueryAsync<Stock>(statement, opts =>
            {
                opts.Parameter("threshold", threshold);
            });
            
            return await result.Rows.ToListAsync();
        }

        public async Task<Stock?> GetByProductId(string productId)
        {
            var statement = @"SELECT s.* 
                               FROM `shopdb`.`_default`.`stock` s 
                               WHERE s.productId = $productId
                               LIMIT 1";
            
            var result = await _cluster.QueryAsync<Stock>(statement, opts =>
            {
                opts.Parameter("productId", productId);
            });
            
            var stocks = await result.Rows.ToListAsync();
            return stocks.FirstOrDefault();
        }

        public async Task UpdateStock(string productId, int quantityChange, string transactionType, string referenceId, string warehouse = "Kho chính")
        {
            // Get current stock
            var currentStock = await GetByProductId(productId);
            
            int quantityBefore = 0;
            bool isNewStock = false;
            
            if (currentStock == null)
            {
                // Create new stock record
                isNewStock = true;
                var newStockId = IdGenerator.GenerateStockId();
                currentStock = new Stock
                {
                    id = newStockId,
                    stockId = newStockId,
                    productId = productId,
                    quantity = 0,
                    warehouse = warehouse,
                    lastUpdate = DateTime.Now
                };
            }
            else
            {
                quantityBefore = currentStock.quantity;
            }

            int quantityAfter = quantityBefore + quantityChange;

            // Update stock quantity
            currentStock.quantity = quantityAfter;
            currentStock.lastUpdate = DateTime.Now;

            // Always use Upsert (works for both insert and update)
            await _stockCollection.UpsertAsync(currentStock.stockId, currentStock);

            // Save stock history
            var history = new StockHistory
            {
                id = IdGenerator.GenerateStockHistoryId(),
                productId = productId,
                transactionType = transactionType,
                quantityChange = quantityChange,
                quantityBefore = quantityBefore,
                quantityAfter = quantityAfter,
                referenceId = referenceId,
                transactionDate = DateTime.Now
            };

            await _stockHistoryCollection.InsertAsync(history.id, history);
        }

        public async Task<List<StockHistory>> GetStockHistory(string productId)
        {
            var statement = @"SELECT sh.* 
                               FROM `shopdb`.`_default`.`stock_history` sh 
                               WHERE sh.productId = $productId
                               ORDER BY sh.transactionDate DESC";
            
            var result = await _cluster.QueryAsync<StockHistory>(statement, opts =>
            {
                opts.Parameter("productId", productId);
            });
            
            return await result.Rows.ToListAsync();
        }
    }
}
