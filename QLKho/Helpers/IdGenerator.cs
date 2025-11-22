using Couchbase;
using System.Text.RegularExpressions;
using QLKho.Services;

namespace QLKho.Helpers
{
    public static class IdGenerator
    {
        private static string GenerateNextIdSync(string prefix, string collectionName, string idFieldName, int digitCount = 3)
        {
            try
            {
                var cluster = CouchbaseConfig.GetCluster().GetAwaiter().GetResult();
                
                // Try to query existing IDs
                var statement = $"SELECT META().id as docId FROM `shopdb`.`_default`.`{collectionName}` WHERE META().id LIKE '{prefix}%'";
                
                try
                {
                    var result = cluster.QueryAsync<dynamic>(statement).GetAwaiter().GetResult();
                    var rows = result.Rows.ToListAsync().GetAwaiter().GetResult();
                    
                    int maxNum = 0;
                    foreach (var row in rows)
                    {
                        string docId = row.docId?.ToString() ?? "";
                        // Match any number of digits after prefix
                        var match = Regex.Match(docId, $@"^{prefix}(\d+)$");
                        if (match.Success && int.TryParse(match.Groups[1].Value, out int num))
                        {
                            if (num > maxNum) maxNum = num;
                        }
                    }
                    
                    int nextNum = maxNum + 1;
                    // Format with specified digit count
                    string format = new string('0', digitCount);
                    string newId = $"{prefix}{nextNum.ToString(format)}";
                    
                    // Log to file for debugging
                    try
                    {
                        File.AppendAllText("id_generator_log.txt", 
                            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Generated ID: {newId} for collection {collectionName}, maxNum: {maxNum}, rows: {rows.Count}\n");
                    }
                    catch { }
                    
                    return newId;
                }
                catch (Exception queryEx)
                {
                    // If query fails (collection doesn't exist or is empty), start from 1
                    string format = new string('0', digitCount);
                    string newId = $"{prefix}{1.ToString(format)}";
                    
                    // Log to file for debugging
                    try
                    {
                        File.AppendAllText("id_generator_log.txt", 
                            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Query failed for {collectionName}: {queryEx.Message}. Starting with ID: {newId}\n");
                    }
                    catch { }
                    
                    return newId;
                }
            }
            catch (Exception ex)
            {
                // Fallback to timestamp-based ID if cluster connection fails
                var timestamp = DateTime.Now.Ticks;
                var shortId = (timestamp % 1000000).ToString("D6");
                string fallbackId = $"{prefix}{shortId}";
                
                // Log to file for debugging
                try
                {
                    File.AppendAllText("id_generator_log.txt", 
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR for {prefix} in {collectionName}: {ex.Message}\nStack: {ex.StackTrace}\nUsing fallback ID: {fallbackId}\n");
                }
                catch { }
                
                return fallbackId;
            }
        }

        public static string GenerateProductId()
        {
            return GenerateNextIdSync("P", "products", "productId", 3);
        }

        public static string GenerateCategoryId()
        {
            return GenerateNextIdSync("C", "categories", "categoryId", 2);
        }

        public static string GenerateSupplierId()
        {
            return GenerateNextIdSync("S", "suppliers", "supplierId", 2);
        }

        public static string GenerateOrderId()
        {
            return GenerateNextIdSync("O", "orders", "orderId", 3);
        }

        public static string GenerateImportId()
        {
            return GenerateNextIdSync("IMP", "imports", "importId", 3);
        }

        public static string GenerateStockId()
        {
            return GenerateNextIdSync("ST", "stock", "stockId", 3);
        }

        public static string GenerateAccountId()
        {
            return GenerateNextIdSync("A", "accounts", "accountId", 3);
        }

        public static string GenerateUserId()
        {
            return GenerateNextIdSync("U", "users", "userId", 3);
        }

        public static string GeneratePriceHistoryId()
        {
            return $"PH{DateTime.Now.Ticks % 1000000:D6}";
        }

        public static string GenerateStockHistoryId()
        {
            return $"SH{DateTime.Now.Ticks % 1000000:D6}";
        }

        public static string GenerateOrderItemId()
        {
            return $"OI{DateTime.Now.Ticks % 1000000:D6}";
        }
    }
}
