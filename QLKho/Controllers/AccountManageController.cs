using Microsoft.AspNetCore.Mvc;
using QLKho.Models;
using QLKho.Services;

namespace QLKho.Controllers
{
    public class AccountManageController : Controller
    {
        private readonly AccountService _accountService;
        private readonly UserService _userService;

        public AccountManageController()
        {
            _accountService = new AccountService();
            _userService = new UserService();
        }

        public async Task<IActionResult> Index()
        {
            var accounts = await _accountService.GetAll();
            return View(accounts);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Account account, string fullName, string phone)
        {
            if (string.IsNullOrWhiteSpace(account.username) || string.IsNullOrWhiteSpace(account.password))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin tài khoản";
                return View();
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập họ tên";
                return View();
            }

            try
            {
                var user = new User
                {
                    fullName = fullName,
                    phone = phone ?? ""
                };

                await _accountService.Create(account, user);
                TempData["SuccessMessage"] = "Thêm tài khoản thành công";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Deactivate(string accountId)
        {
            try
            {
                await _accountService.DeactivateAccount(accountId);
                TempData["SuccessMessage"] = "Vô hiệu hóa tài khoản thành công";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Activate(string accountId)
        {
            try
            {
                await _accountService.ActivateAccount(accountId);
                TempData["SuccessMessage"] = "Kích hoạt tài khoản thành công";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}
