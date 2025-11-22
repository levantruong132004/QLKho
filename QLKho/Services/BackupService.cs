using Couchbase;
using Couchbase.Query;
using QLKho.Models;
using System.Text.Json;

namespace QLKho.Services
{
    public class BackupService
    {
        private readonly ICluster _cluster;
        private readonly string _backupFolder = "Backups";

        public BackupService()
        {
            _cluster = CouchbaseConfig.GetCluster().Result;
            
            // Create backup folder if not exists
            if (!Directory.Exists(_backupFolder))
            {
                Directory.CreateDirectory(_backupFolder);
            }
        }

        public async Task<string> CreateBackup()
        {
            var fileName = $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var filePath = Path.Combine(_backupFolder, fileName);

            var backupData = new Dictionary<string, object>();

            // Backup all collections
            backupData["products"] = await GetAllFromCollection("products");
            backupData["categories"] = await GetAllFromCollection("categories");
            backupData["stock"] = await GetAllFromCollection("stock");
            backupData["suppliers"] = await GetAllFromCollection("suppliers");
            backupData["orders"] = await GetAllFromCollection("orders");
            backupData["order_items"] = await GetAllFromCollection("order_items");
            backupData["users"] = await GetAllFromCollection("users");
            backupData["accounts"] = await GetAllFromCollection("accounts");
            backupData["imports"] = await GetAllFromCollection("imports");
            backupData["price_history"] = await GetAllFromCollection("price_history");
            backupData["stock_history"] = await GetAllFromCollection("stock_history");

            var json = JsonSerializer.Serialize(backupData, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(filePath, json);

            return fileName;
        }

        private async Task<List<Dictionary<string, object>>> GetAllFromCollection(string collectionName)
        {
            try
            {
                // Lấy dữ liệu phẳng: mỗi phần tử là chính document trong collection
                var statement = $"SELECT c.* FROM `shopdb`.`_default`.`{collectionName}` c";
                var result = await _cluster.QueryAsync<Dictionary<string, object>>(statement);
                return await result.Rows.ToListAsync();
            }
            catch
            {
                return new List<Dictionary<string, object>>();
            }
        }

        public async Task<List<BackupInfo>> GetBackupList()
        {
            var backupFiles = Directory.GetFiles(_backupFolder, "*.json");
            var backupList = new List<BackupInfo>();

            foreach (var file in backupFiles)
            {
                var fileInfo = new FileInfo(file);
                backupList.Add(new BackupInfo
                {
                    fileName = fileInfo.Name,
                    createdDate = fileInfo.CreationTime,
                    fileSize = fileInfo.Length
                });
            }

            return backupList.OrderByDescending(b => b.createdDate).ToList();
        }

        public async Task<bool> RestoreBackup(string fileName)
        {
            var filePath = Path.Combine(_backupFolder, fileName);
            if (!File.Exists(filePath))
            {
                throw new Exception("File backup không tồn tại");
            }

            var json = await File.ReadAllTextAsync(filePath);
            var backupData = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);

            if (backupData == null)
            {
                throw new Exception("Dữ liệu backup không hợp lệ");
            }

            // Restore each collection
            foreach (var collection in backupData)
            {
                await RestoreCollection(collection.Key, collection.Value);
            }

            return true;
        }

        private async Task RestoreCollection(string collectionName, JsonElement data)
        {
            try
            {
                var bucket = await _cluster.BucketAsync("shopdb");
                var collection = bucket.Scope("_default").Collection(collectionName);

                // Đọc danh sách document dạng JsonElement để giữ JSON phẳng
                var items = JsonSerializer.Deserialize<List<JsonElement>>(data.GetRawText());
                if (items != null)
                {
                    foreach (var element in items)
                    {
                        // Tìm khóa document
                        string? id = null;

                        if (element.TryGetProperty("id", out var idProp))
                        {
                            id = idProp.GetString();
                        }
                        else if (element.TryGetProperty("productId", out var pid))
                        {
                            id = pid.GetString();
                        }
                        else if (element.TryGetProperty("importId", out var impId))
                        {
                            id = impId.GetString();
                        }
                        else if (element.TryGetProperty("orderId", out var orderId))
                        {
                            id = orderId.GetString();
                        }
                        else if (element.TryGetProperty("accountId", out var accountId))
                        {
                            id = accountId.GetString();
                        }

                        if (string.IsNullOrWhiteSpace(id))
                        {
                            continue;
                        }

                        // Upsert trực tiếp JsonElement để lưu đúng cấu trúc gốc
                        await collection.UpsertAsync(id, element);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error restoring {collectionName}: {ex.Message}");
            }
        }

        public async Task<bool> DeleteBackup(string fileName)
        {
            var filePath = Path.Combine(_backupFolder, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }

        public async Task<byte[]> DownloadBackup(string fileName)
        {
            var filePath = Path.Combine(_backupFolder, fileName);
            if (!File.Exists(filePath))
            {
                throw new Exception("File backup không tồn tại");
            }

            return await File.ReadAllBytesAsync(filePath);
        }
    }
}
