using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using QLKho.Services;
using QLKho.Helpers;

namespace QLKho.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AccountService _accountService;
        private readonly UserService _userService;

        public ProfileController()
        {
            _accountService = new AccountService();
            _userService = new UserService();
        }

        public async Task<IActionResult> Index()
        {
            var username = HttpContext.Session.GetString("Username");
            var accountId = HttpContext.Session.GetString("AccountId");
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(accountId))
            {
                return RedirectToAction("Login", "Account");
            }

            var account = await _accountService.GetById(accountId);
            var user = await _userService.GetByUserId(userId);

            ViewBag.Account = account;
            ViewBag.User = user;
            return View();
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var accountId = HttpContext.Session.GetString("AccountId");

            if (string.IsNullOrEmpty(accountId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu mới và xác nhận không khớp";
                return View();
            }

            var account = await _accountService.GetById(accountId);
            if (account == null || !PasswordHelper.VerifyPassword(currentPassword, account.password))
            {
                ViewBag.Error = "Mật khẩu hiện tại không đúng";
                return View();
            }

            // Update password
            account.password = PasswordHelper.HashPassword(newPassword);
            await _accountService.Update(account);
            
            ViewBag.Success = "Đổi mật khẩu thành công";
            return View();
        }
    }
}
