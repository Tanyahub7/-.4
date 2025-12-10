using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ViewTask.Controllers
{
    public class UsersController : Controller
    {
        // Показуємо форму входу, щоб можна було відправити код
        [HttpGet]
        public IActionResult Index()
        {
            return View("Login");
        }

        // Обробка запиту з секретним параметром
        [HttpPost]
        public IActionResult Index(string secretKey) // Ім'я параметра не має значення тут, головне перевірити тіло
        {
            
            
            bool isAuthorized = false;
            if (Request.HasFormContentType && Request.Form.ContainsKey("secretKey"))
            {
                 if (Request.Form["secretKey"] == "df2323eoT")
                 {
                     isAuthorized = true;
                 }
            }

            if (isAuthorized)
            {
                var users = new List<string> { "Admin", "User1", "User2" };
                return View("UserList", users);
            }
            else
            {
                 // Return unauthorized result
                 return StatusCode(401, "User Unauthorized");
            }
        }
    }
}