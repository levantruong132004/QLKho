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

        private async Task<List<object>> GetAllFromCollection(string collectionName)
        {
            try
            {
                var statement = $"SELECT * FROM `shopdb`.`_default`.`{collectionName}`";
                var result = await _cluster.QueryAsync<object>(statement);
                return await result.Rows.ToListAsync();
            }
            catch
            {
                return new List<object>();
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

                var items = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(data.GetRawText());
                if (items != null)
                {
                    foreach (var item in items)
                    {
                        if (item.ContainsKey("id"))
                        {
                            var id = item["id"].ToString();
                            await collection.UpsertAsync(id, item);
                        }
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
