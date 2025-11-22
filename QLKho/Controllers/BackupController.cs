using Microsoft.AspNetCore.Mvc;
using QLKho.Services;

namespace QLKho.Controllers
{
    public class BackupController : Controller
    {
        private readonly BackupService _backupService;

        public BackupController()
        {
            _backupService = new BackupService();
        }

        public async Task<IActionResult> Index()
        {
            var backups = await _backupService.GetBackupList();
            return View(backups);
        }

        [HttpPost]
        public async Task<IActionResult> Create()
        {
            try
            {
                var fileName = await _backupService.CreateBackup();
                TempData["SuccessMessage"] = $"Tạo backup thành công: {fileName}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi tạo backup: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Restore(string fileName)
        {
            try
            {
                await _backupService.RestoreBackup(fileName);
                TempData["SuccessMessage"] = "Khôi phục dữ liệu thành công";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi khôi phục: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Download(string fileName)
        {
            try
            {
                var fileBytes = await _backupService.DownloadBackup(fileName);
                return File(fileBytes, "application/json", fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi tải file: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string fileName)
        {
            try
            {
                await _backupService.DeleteBackup(fileName);
                TempData["SuccessMessage"] = "Xóa file backup thành công";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi xóa: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}
