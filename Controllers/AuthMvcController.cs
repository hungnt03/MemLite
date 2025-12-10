using MemLite.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace MemLite.Controllers
{
    public class AuthMvcController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public AuthMvcController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        // =====================
        // REGISTER PAGE
        // =====================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var client = _clientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(dto);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await client.PostAsync("/api/auth/register", data);

            if (!res.IsSuccessStatusCode)
            {
                ViewBag.Error = await res.Content.ReadAsStringAsync();
                return View(dto);
            }

            TempData["Success"] = "Đăng ký thành công! Hãy đăng nhập.";
            return RedirectToAction("Login");
        }

        // =====================
        // LOGIN PAGE
        // =====================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var client = _clientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(dto);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await client.PostAsync("/api/auth/login", data);

            if (!res.IsSuccessStatusCode)
            {
                ViewBag.Error = await res.Content.ReadAsStringAsync();
                return View(dto);
            }

            var responseString = await res.Content.ReadAsStringAsync();
            dynamic jsonObj = JsonConvert.DeserializeObject(responseString);

            string token = jsonObj.token;
            string username = jsonObj.user.userName;

            // Lưu token vào Session
            HttpContext.Session.SetString("token", token);
            HttpContext.Session.SetString("username", username);

            return RedirectToAction("Index", "Home");
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}