using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using QLKho.Services;
using QLKho.Models;

namespace QLKho.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountService _accountService;
        private readonly UserService _userService;

        public AccountController()
        {
            _accountService = new AccountService();
            _userService = new UserService();
        }

        [HttpGet]
        public IActionResult Login()
        {
            HttpContext.Session.Clear();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            var account = await _accountService.Login(username, password);
            if (account == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View();
            }

            User? user = await _userService.GetByAccountId(account.accountId);

            var displayName = user != null ? user.fullName : account.username;
            var userId = user != null ? user.userId : account.accountId;

            HttpContext.Session.SetString("Username", displayName);
            HttpContext.Session.SetString("AccountId", account.accountId);
            HttpContext.Session.SetString("UserId", userId);
            HttpContext.Session.SetString("UserRole", account.role);

            // Redirect based on role
            if (account.role == "admin")
            {
                return RedirectToAction("Index", "Product");
            }
            else
            {
                return RedirectToAction("Create", "Order");
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
