using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ViewTask.Models;

namespace ViewTask.Controllers
{
    // Атрибути маршрутизації для виконання пунктів 1 і 9
    [Route("products")]
    [Route("items")] 
    public class ProductsController : Controller
    {
        // Статичний список імітує базу даних (щоб дані зберігалися поки працює програма)
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Bread", Price = 10 },
            new Product { Id = 2, Name = "Milk", Price = 11 },
            new Product { Id = 3, Name = "Cheese", Price = 140 },
            new Product { Id = 4, Name = "Sausage", Price = 110 },
            new Product { Id = 5, Name = "Coffee", Price = 200 }
        };

        // 1. View list of products (Index)
        // 10. Filter products list
        [HttpGet]
        [Route("")]           // products/
        [Route("index")]      // products/index
        public IActionResult Index(string search)
        {
            var list = _products.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(p => p.Name.ToLower().Contains(search.ToLower()));
            }

            return View(list.ToList());
        }

        // 6. View info about a product (Details)
        // 11. Custom 404 page
        [HttpGet]
        [Route("{id:int}")] // products/1
        public IActionResult View(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                ViewBag.ErrorMessage = "The product does not exist";
                return View("Error404");
            }
            return View(product);
        }

        // 9. Create a product (Page) - aliases: create, new
        [HttpGet]
        [Route("create")]
        [Route("new")]
        public IActionResult Create()
        {
            return View();
        }

        // 4. A new product can be added (Logic)
        [HttpPost]
        [Route("create")]
        [Route("new")]
        public IActionResult Create(Product product)
        {
            // Генеруємо новий ID
            int newId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            product.Id = newId;
            _products.Add(product);
            return RedirectToAction("Index");
        }

       
        [HttpGet]
        [Route("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return View("Error404");
            return View(product);
        }

        // 3. Edit a product can be performed (Logic)
        [HttpPost]
        [Route("edit/{id}")]
        public IActionResult Edit(Product product)
        {
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
            }
            return RedirectToAction("Index");
        }

        // 8. Delete a product (Page)
        [HttpGet]
        [Route("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return View("Error404");
            return View(product);
        }

        // 5. Delete of a product can be performed (Logic)
        [HttpPost]
        [Route("delete/{id}")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            return RedirectToAction("Index");
        }
    }
}