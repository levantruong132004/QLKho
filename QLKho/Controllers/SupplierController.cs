using Microsoft.AspNetCore.Mvc;
using QLKho.Models;
using QLKho.Services;

namespace QLKho.Controllers
{
    public class SupplierController : Controller
    {
        private readonly SupplierService _service;

        public SupplierController()
        {
            _service = new SupplierService();
        }

        public async Task<IActionResult> Index()
        {
            var suppliers = await _service.GetAll();
            return View(suppliers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Supplier model)
        {
            // Bỏ validate cho id và supplierId vì sẽ được sinh trong service
            ModelState.Remove("id");
            ModelState.Remove("supplierId");

            if (string.IsNullOrWhiteSpace(model.name))
            {
                ModelState.AddModelError("name", "Tên nhà cung cấp không được để trống");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Không thể lưu nhà cung cấp. Vui lòng kiểm tra lại thông tin.";
                return View(model);
            }

            try
            {
                await _service.Create(model);
                TempData["SuccessMessage"] = "Thêm nhà cung cấp thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi lưu nhà cung cấp: " + ex.Message;
                ModelState.AddModelError("", $"Lỗi: {ex.Message}");
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(string id)
        {
            var supplier = await _service.GetById(id);
            if (supplier == null)
            {
                return NotFound();
            }
            return View(supplier);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Supplier model)
        {
            if (string.IsNullOrWhiteSpace(model.name))
            {
                ModelState.AddModelError("name", "Tên nhà cung cấp không được để trống");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _service.Update(model);
                TempData["SuccessMessage"] = "Cập nhật nhà cung cấp thành công";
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
            var supplier = await _service.GetById(id);
            if (supplier == null)
            {
                return NotFound();
            }

            var productCount = await _service.GetProductCount(id);
            ViewBag.ProductCount = productCount;

            return View(supplier);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _service.Delete(id);
                TempData["SuccessMessage"] = "Xóa nhà cung cấp thành công";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
