using Microsoft.AspNetCore.Mvc;
using QLKho.Services;

namespace QLKho.Controllers
{
    public class ReportController : Controller
    {
        private readonly ReportService _reportService;

        public ReportController()
        {
            _reportService = new ReportService();
        }

        public async Task<IActionResult> Revenue(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue)
                startDate = DateTime.Now.AddMonths(-1);
            if (!endDate.HasValue)
                endDate = DateTime.Now;

            var totalRevenue = await _reportService.GetRevenue(startDate.Value, endDate.Value);
            var dailyRevenue = await _reportService.GetDailyRevenue(startDate.Value, endDate.Value);

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.DailyRevenue = dailyRevenue;

            return View();
        }

        public async Task<IActionResult> TopProducts(DateTime? startDate, DateTime? endDate)
        {
            var topProducts = await _reportService.GetTopSellingProducts(10, startDate, endDate);

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View(topProducts);
        }

        public async Task<IActionResult> LowStock()
        {
            var lowStockProducts = await _reportService.GetLowStockProducts(50);
            return View(lowStockProducts);
        }

        public async Task<IActionResult> ImportCost(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue)
                startDate = DateTime.Now.AddMonths(-1);
            if (!endDate.HasValue)
                endDate = DateTime.Now;

            var totalCost = await _reportService.GetImportCost(startDate.Value, endDate.Value);

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
            ViewBag.TotalCost = totalCost;

            return View();
        }
    }
}
