using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using ViewTask.Models; 

namespace ViewTask.Controllers
{
    public class UsersController : Controller
    {
       
        [HttpGet]
        public IActionResult Index()
        {
            return View("Login");
        }

        
        [HttpPost]
        public IActionResult Index(string secretKey)
        {
            
            if (secretKey == "df2323eoT")
            {
                var users = new List<string> { "Admin", "User1", "User2" };
                return View("UserList", users);
            }
            else
            {
                return StatusCode(401, "User Unauthorized");
            }
        }

      
        [HttpGet]
        public IActionResult Create(UserViewModel user)
        {
           
            return View(user);
        }

       
        [HttpPost]
        public IActionResult Save(UserViewModel user)
        {
            
            return View("UserDetails", user);
        }
    }
}