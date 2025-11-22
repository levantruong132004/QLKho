using Microsoft.AspNetCore.Mvc;
using QLKho.Helpers;
using QLKho.Services;

namespace QLKho.Controllers
{
    public class IdTestController : Controller
    {
        public IActionResult Index()
        {
            // Return view for manual testing
            return View();
        }

        [HttpGet]
        public IActionResult GenerateIds()
        {
            var results = new Dictionary<string, string>();

            try
            {
                results["ProductId"] = IdGenerator.GenerateProductId();
            }
            catch (Exception ex)
            {
                results["ProductId"] = $"ERROR: {ex.Message}";
            }

            try
            {
                results["CategoryId"] = IdGenerator.GenerateCategoryId();
            }
            catch (Exception ex)
            {
                results["CategoryId"] = $"ERROR: {ex.Message}";
            }

            try
            {
                results["SupplierId"] = IdGenerator.GenerateSupplierId();
            }
            catch (Exception ex)
            {
                results["SupplierId"] = $"ERROR: {ex.Message}";
            }

            try
            {
                results["OrderId"] = IdGenerator.GenerateOrderId();
            }
            catch (Exception ex)
            {
                results["OrderId"] = $"ERROR: {ex.Message}";
            }

            try
            {
                results["ImportId"] = IdGenerator.GenerateImportId();
            }
            catch (Exception ex)
            {
                results["ImportId"] = $"ERROR: {ex.Message}";
            }

            try
            {
                results["StockId"] = IdGenerator.GenerateStockId();
            }
            catch (Exception ex)
            {
                results["StockId"] = $"ERROR: {ex.Message}";
            }

            try
            {
                results["AccountId"] = IdGenerator.GenerateAccountId();
            }
            catch (Exception ex)
            {
                results["AccountId"] = $"ERROR: {ex.Message}";
            }

            try
            {
                results["UserId"] = IdGenerator.GenerateUserId();
            }
            catch (Exception ex)
            {
                results["UserId"] = $"ERROR: {ex.Message}";
            }

            return Json(results);
        }

        [HttpGet]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var cluster = await CouchbaseConfig.GetCluster();
                var bucket = await cluster.BucketAsync("shopdb");
                
                var result = new
                {
                    success = true,
                    message = "Kết nối Couchbase thành công!",
                    collections = new[]
                    {
                        "products", "categories", "suppliers", "orders", 
                        "accounts", "users", "imports", "stock", 
                        "stock_history", "price_history", "order_items"
                    }
                };
                
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Lỗi kết nối Couchbase: {ex.Message}",
                    collections = Array.Empty<string>()
                });
            }
        }
    }
}
