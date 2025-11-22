using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QLKho.Models;
using QLKho.Services;
using System.Text.Json;

namespace QLKho.Controllers
{
    public class ImportController : Controller
    {
        private readonly ImportService _importService;
        private readonly SupplierService _supplierService;
        private readonly ProductService _productService;

        public ImportController()
        {
            _importService = new ImportService();
            _supplierService = new SupplierService();
            _productService = new ProductService();
        }

        public async Task<IActionResult> Index()
        {
            var imports = await _importService.GetAll();
            return View(imports);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdownData();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string supplierId, DateTime importDate, string status, string note, string importItemsJson)
        {
            // Import có id/importId sinh trong service nên không cần validate từ model binding

            try
            {
                // Parse import items from JSON
                var importItemsData = JsonSerializer.Deserialize<List<ImportItemData>>(importItemsJson);

                if (importItemsData == null || importItemsData.Count == 0)
                {
                    TempData["ErrorMessage"] = "Không thể lưu phiếu nhập. Vui lòng thêm ít nhất một sản phẩm.";
                    await LoadDropdownData();
                    return View();
                }

                // Create import
                var import = new Import
                {
                    supplierId = supplierId,
                    importDate = importDate,
                    status = status ?? "completed",
                    note = note,
                    items = importItemsData.Select(item => new ImportItem
                    {
                        productId = item.productId,
                        productName = item.productName,
                        quantity = item.quantity,
                        importPrice = item.importPrice
                    }).ToList()
                };

                await _importService.Create(import);
                TempData["SuccessMessage"] = $"Tạo phiếu nhập {import.importId} thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi lưu phiếu nhập: " + ex.Message;
                await LoadDropdownData();
                return View();
            }
        }

        // Helper class for deserializing JSON
        private class ImportItemData
        {
            public string productId { get; set; }
            public string productName { get; set; }
            public int quantity { get; set; }
            public int importPrice { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var import = await _importService.GetById(id);
            if (import == null)
            {
                return NotFound();
            }
            await LoadDropdownData();
            return View(import);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, string supplierId, DateTime importDate, string status, string note, string importItemsJson)
        {
            try
            {
                var existing = await _importService.GetById(id);
                if (existing == null)
                {
                    return NotFound();
                }

                var importItemsData = JsonSerializer.Deserialize<List<ImportItemData>>(importItemsJson);

                if (importItemsData == null || importItemsData.Count == 0)
                {
                    TempData["ErrorMessage"] = "Không thể lưu phiếu nhập. Vui lòng thêm ít nhất một sản phẩm.";
                    await LoadDropdownData();
                    return View(existing);
                }

                existing.supplierId = supplierId;
                existing.importDate = importDate;
                existing.status = status ?? existing.status;
                existing.note = note;
                existing.items = importItemsData.Select(item => new ImportItem
                {
                    productId = item.productId,
                    productName = item.productName,
                    quantity = item.quantity,
                    importPrice = item.importPrice
                }).ToList();
                existing.updatedAt = DateTime.Now;

                await _importService.Update(existing);
                TempData["SuccessMessage"] = $"Cập nhật phiếu nhập {existing.importId} thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi hệ thống khi cập nhật phiếu nhập: " + ex.Message;
                await LoadDropdownData();
                var import = await _importService.GetById(id);
                return View(import);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            var import = await _importService.GetById(id);
            if (import == null)
            {
                return NotFound();
            }
            return View(import);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _importService.Delete(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> SearchProduct(string keyword)
        {
            var products = await _productService.GetAll(keyword, null);
            return Json(products);
        }

        private async Task LoadDropdownData()
        {
            var suppliers = await _supplierService.GetAll();
            ViewBag.Suppliers = suppliers.Select(s => new SelectListItem
            {
                Value = s.supplierId,
                Text = s.name
            }).ToList();

            var products = await _productService.GetAll(null, null);
            ViewBag.Products = products.Select(p => new SelectListItem
            {
                Value = p.productId,
                Text = p.name
            }).ToList();
        }
    }
}
