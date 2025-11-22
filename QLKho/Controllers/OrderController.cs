using Microsoft.AspNetCore.Mvc;
using QLKho.Services;
using QLKho.Models;
using System.Text.Json;

namespace QLKho.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderService _orderService;
        private readonly ProductService _productService;

        public OrderController()
        {
            _orderService = new OrderService();
            _productService = new ProductService();
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetAll();
            return View(orders);
        }

        public async Task<IActionResult> Details(string id)
        {
            var order = await _orderService.GetById(id);
            if (order == null)
            {
                return NotFound();
            }

            var orderItems = await _orderService.GetOrderItems(id);
            ViewBag.OrderItems = orderItems;

            return View(order);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string userId, string paymentMethod, string status, string orderItemsJson)
        {
            try
            {
                // Parse order items from JSON
                var orderItems = JsonSerializer.Deserialize<List<OrderItem>>(orderItemsJson);

                if (orderItems == null || orderItems.Count == 0)
                {
                    TempData["ErrorMessage"] = "Vui lòng thêm ít nhất một sản phẩm vào đơn hàng";
                    return RedirectToAction("Create");
                }

                // Get userId from session if not provided
                if (string.IsNullOrWhiteSpace(userId))
                {
                    userId = HttpContext.Session.GetString("UserId") ?? "U001";
                }

                // Create order
                var order = new Order
                {
                    userId = userId,
                    paymentMethod = paymentMethod ?? "cash",
                    status = status ?? "unpaid"
                };

                var orderId = await _orderService.Create(order, orderItems);

                TempData["SuccessMessage"] = $"Tạo đơn hàng {orderId} thành công";
                return RedirectToAction("Details", new { id = orderId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Create");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(string orderId, string status)
        {
            try
            {
                await _orderService.UpdateStatus(orderId, status);
                TempData["SuccessMessage"] = "Cập nhật trạng thái thành công";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction("Details", new { id = orderId });
        }

        [HttpGet]
        public async Task<IActionResult> SearchProduct(string keyword)
        {
            var products = await _productService.GetAll(keyword, null);
            return Json(products);
        }

        [HttpGet]
        public async Task<IActionResult> GetProductStock(string productId)
        {
            var stockService = new StockService();
            var stock = await stockService.GetByProductId(productId);
            return Json(new { quantity = stock?.quantity ?? 0 });
        }
    }
}
