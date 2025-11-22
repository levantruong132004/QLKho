using Microsoft.AspNetCore.Mvc;
using QLKho.Models;
using QLKho.Services;

namespace QLKho.Controllers
{
    public class CategoryController : Controller
    {
        private readonly CategoryService _service;

        public CategoryController()
        {
            _service = new CategoryService();
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _service.GetAll();

            // Get product count for each category
            foreach (var category in categories)
            {
                var count = await _service.GetProductCount(category.categoryId);
                category.description = $"{category.description ?? ""} ({count} sản phẩm)";
            }

            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Category model)
        {
            // Bỏ validate cho id và categoryId vì sẽ được sinh trong service
            ModelState.Remove("id");
            ModelState.Remove("categoryId");

            if (string.IsNullOrWhiteSpace(model.name))
            {
                ModelState.AddModelError("name", "Tên danh mục không được để trống");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Không thể lưu danh mục. Vui lòng kiểm tra lại thông tin.";
                return View(model);
            }

            try
            {
                await _service.Create(model);
                TempData["SuccessMessage"] = "Thêm danh mục thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi lưu danh mục: " + ex.Message;
                ModelState.AddModelError("", $"Lỗi hệ thống: {ex.Message}");
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(string id)
        {
            var category = await _service.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Category model)
        {
            if (string.IsNullOrWhiteSpace(model.name))
            {
                ModelState.AddModelError("name", "Tên danh mục không được để trống");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _service.Update(model);
                TempData["SuccessMessage"] = "Cập nhật danh mục thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi: {ex.Message}");
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(string id)
        {
            var category = await _service.GetById(id);
            if (category == null)
            {
                return NotFound();
            }

            var productCount = await _service.GetProductCount(id);
            ViewBag.ProductCount = productCount;

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _service.Delete(id);
                TempData["SuccessMessage"] = "Xóa danh mục thành công";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
