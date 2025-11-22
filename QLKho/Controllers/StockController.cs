using Microsoft.AspNetCore.Mvc;
using QLKho.Services;
using QLKho.Models;

namespace QLKho.Controllers
{
    public class StockController : Controller
    {
        private readonly StockService _stockService;
        private readonly ProductService _productService;

        public StockController()
        {
            _stockService = new StockService();
            _productService = new ProductService();
        }

        public async Task<IActionResult> Index(string? warehouse)
        {
            List<Stock> stocks;

            if (!string.IsNullOrWhiteSpace(warehouse))
            {
                stocks = await _stockService.GetByWarehouse(warehouse);
            }
            else
            {
                stocks = await _stockService.GetAll();
            }

            // Get unique warehouses for dropdown
            var allStocks = await _stockService.GetAll();
            var warehouses = allStocks.Select(s => s.warehouse).Distinct().ToList();
            ViewBag.Warehouses = warehouses;
            ViewBag.SelectedWarehouse = warehouse;

            return View(stocks);
        }

        public async Task<IActionResult> LowStock()
        {
            var lowStocks = await _stockService.GetLowStock(50);
            return View(lowStocks);
        }

        public async Task<IActionResult> History(string productId)
        {
            var product = await _productService.GetById(productId);
            if (product == null)
            {
                return NotFound();
            }

            var history = await _stockService.GetStockHistory(productId);
            ViewBag.Product = product;
            return View(history);
        }

        public IActionResult Export()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Export(string productId, int quantity, string note)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(productId))
                {
                    TempData["ErrorMessage"] = "Vui lòng chọn sản phẩm";
                    return View();
                }

                if (quantity <= 0)
                {
                    TempData["ErrorMessage"] = "Số lượng phải lớn hơn 0";
                    return View();
                }

                // Check stock
                var currentStock = await _stockService.GetByProductId(productId);
                if (currentStock == null || currentStock.quantity < quantity)
                {
                    TempData["ErrorMessage"] = "Số lượng tồn kho không đủ";
                    return View();
                }

                // Update stock (negative quantity for export)
                await _stockService.UpdateStock(productId, -quantity, "export", $"EXPORT_{DateTime.Now:yyyyMMddHHmmss}");

                TempData["SuccessMessage"] = "Xuất kho thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return View();
            }
        }
    }
}
