using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QLKho.Models;
using QLKho.Services;

namespace QLKho.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductService _service;
        private readonly CategoryService _categoryService;
        private readonly SupplierService _supplierService;

        public ProductController()
        {
            _service = new ProductService();
            _categoryService = new CategoryService();
            _supplierService = new SupplierService();
        }

        public async Task<IActionResult> Index(string? keyword, string? categoryId)
        {
            var list = await _service.GetAll(keyword, categoryId);

            var categories = await _categoryService.GetAll();
            ViewBag.Categories = categories
                .Select(c => new SelectListItem { Value = c.categoryId, Text = c.name })
                .ToList();

            ViewBag.Keyword = keyword;
            ViewBag.SelectedCategoryId = categoryId;

            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdownData();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product model)
        {
            // Bỏ validate cho các trường id sinh tự động
            ModelState.Remove("id");
            ModelState.Remove("productId");

            // Initialize price object if null
            if (model.price == null)
            {
                model.price = new Price();
            }

            // Validation
            if (string.IsNullOrWhiteSpace(model.name))
            {
                ModelState.AddModelError("name", "Tên sản phẩm không được để trống");
            }
            if (string.IsNullOrWhiteSpace(model.categoryId))
            {
                ModelState.AddModelError("categoryId", "Vui lòng chọn danh mục");
            }
            if (string.IsNullOrWhiteSpace(model.supplierId))
            {
                ModelState.AddModelError("supplierId", "Vui lòng chọn nhà cung cấp");
            }
            if (string.IsNullOrWhiteSpace(model.unit))
            {
                ModelState.AddModelError("unit", "Đơn vị tính không được để trống");
            }
            if (model.price.importPrice <= 0)
            {
                ModelState.AddModelError("price.importPrice", "Giá nhập phải lớn hơn 0");
            }
            if (model.price.sellPrice <= 0)
            {
                ModelState.AddModelError("price.sellPrice", "Giá bán phải lớn hơn 0");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdownData();
                TempData["ErrorMessage"] = "Không thể lưu sản phẩm. Vui lòng kiểm tra lại thông tin.";
                return View(model);
            }

            try
            {
                await _service.Create(model);
                TempData["SuccessMessage"] = "Thêm sản phẩm thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                await LoadDropdownData();
                TempData["ErrorMessage"] = "Lỗi hệ thống khi lưu sản phẩm: " + ex.Message;
                ModelState.AddModelError("", $"Lỗi hệ thống: {ex.Message}");
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(string id)
        {
            var p = await _service.GetById(id);
            if (p == null)
            {
                return NotFound();
            }
            await LoadDropdownData();
            return View(p);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product model)
        {
            // Initialize price object if null
            if (model.price == null)
            {
                model.price = new Price();
            }

            // Validation
            if (string.IsNullOrWhiteSpace(model.name))
            {
                ModelState.AddModelError("name", "Tên sản phẩm không được để trống");
            }
            if (string.IsNullOrWhiteSpace(model.categoryId))
            {
                ModelState.AddModelError("categoryId", "Vui lòng chọn danh mục");
            }
            if (string.IsNullOrWhiteSpace(model.supplierId))
            {
                ModelState.AddModelError("supplierId", "Vui lòng chọn nhà cung cấp");
            }
            if (string.IsNullOrWhiteSpace(model.unit))
            {
                ModelState.AddModelError("unit", "Đơn vị tính không được để trống");
            }
            if (model.price.importPrice <= 0)
            {
                ModelState.AddModelError("price.importPrice", "Giá nhập phải lớn hơn 0");
            }
            if (model.price.sellPrice <= 0)
            {
                ModelState.AddModelError("price.sellPrice", "Giá bán phải lớn hơn 0");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdownData();
                return View(model);
            }

            try
            {
                var userId = HttpContext.Session.GetString("UserId");
                await _service.Update(model, userId);
                TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi: {ex.Message}");
                await LoadDropdownData();
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(string id)
        {
            var p = await _service.GetById(id);
            if (p == null)
            {
                return NotFound();
            }
            return View(p);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _service.Delete(id);
                TempData["SuccessMessage"] = "Xóa sản phẩm thành công";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi xóa sản phẩm: {ex.Message}";
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> PriceHistory(string id)
        {
            var product = await _service.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            var history = await _service.GetPriceHistory(id);
            ViewBag.Product = product;
            return View(history);
        }

        private async Task LoadDropdownData()
        {
            var categories = await _categoryService.GetAll();
            var suppliers = await _supplierService.GetAll();

            ViewBag.Categories = categories
                .Select(c => new SelectListItem { Value = c.categoryId, Text = c.name })
                .ToList();

            ViewBag.Suppliers = suppliers
                .Select(s => new SelectListItem { Value = s.supplierId, Text = s.name })
                .ToList();
        }
    }
}
