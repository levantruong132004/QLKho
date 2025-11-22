using Microsoft.AspNetCore.Mvc;
using QLKho.Services;

namespace QLKho.Controllers
{
    public class TestController : Controller
    {
        public async Task<IActionResult> Index()
        {
            var results = new System.Text.StringBuilder();
            
            try
            {
                // Test Product Service
                results.AppendLine("=== Testing ProductService ===");
                var productService = new ProductService();
                var products = await productService.GetAll();
                results.AppendLine($"Products count: {products.Count}");
                if (products.Count > 0)
                {
                    results.AppendLine($"First product: {products[0].productId} - {products[0].name}");
                }
                results.AppendLine();
                
                // Test Category Service
                results.AppendLine("=== Testing CategoryService ===");
                var categoryService = new CategoryService();
                var categories = await categoryService.GetAll();
                results.AppendLine($"Categories count: {categories.Count}");
                results.AppendLine();
                
                // Test Stock Service
                results.AppendLine("=== Testing StockService ===");
                var stockService = new StockService();
                var stocks = await stockService.GetAll();
                results.AppendLine($"Stocks count: {stocks.Count}");
                results.AppendLine();
                
                // Test Order Service
                results.AppendLine("=== Testing OrderService ===");
                var orderService = new OrderService();
                var orders = await orderService.GetAll();
                results.AppendLine($"Orders count: {orders.Count}");
                results.AppendLine();
                
                // Test Supplier Service
                results.AppendLine("=== Testing SupplierService ===");
                var supplierService = new SupplierService();
                var suppliers = await supplierService.GetAll();
                results.AppendLine($"Suppliers count: {suppliers.Count}");
                results.AppendLine();
                
                ViewBag.Results = results.ToString();
                ViewBag.Success = true;
            }
            catch (Exception ex)
            {
                results.AppendLine($"ERROR: {ex.Message}");
                results.AppendLine($"Stack: {ex.StackTrace}");
                ViewBag.Results = results.ToString();
                ViewBag.Success = false;
            }
            
            return View();
        }
    }
}
