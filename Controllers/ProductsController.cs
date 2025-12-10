using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; 
using System.Collections.Generic;
using System.Linq;
using ViewTask.Models;

namespace ViewTask.Controllers
{
    [Route("products")]
    [Route("items")]
    public class ProductsController : Controller
    {
        // Наші тестові дані
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Bread", Price = 10, Type = ProductType.Toy },
            new Product { Id = 2, Name = "Milk", Price = 11, Type = ProductType.Technique },
            new Product { Id = 3, Name = "Car", Price = 2000, Type = ProductType.Transport }
        };

        [HttpGet]
        [Route("")]
        [Route("index")]
        public IActionResult Index(string search)
        {
            var list = _products.AsEnumerable();
            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(p => p.Name.ToLower().Contains(search.ToLower()));
            }
            return View(list.ToList());
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult View(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return View("Error404");
            return View(product);
        }

        // --- CREATE ---
        [HttpGet]
        [Route("create")]
        public IActionResult Create()
        {
            // Передаємо типи для DropDown
            ViewBag.Types = new SelectList(System.Enum.GetValues(typeof(ProductType)));
            return View();
        }

        [HttpPost]
        [Route("create")]
        public IActionResult Create(Product product)
        {
            // ВАЛІДАЦІЯ
            if (!ModelState.IsValid)
            {
                // Якщо помилка - повертаємо ту саму сторінку з помилками
                ViewBag.Types = new SelectList(System.Enum.GetValues(typeof(ProductType)));
                return View(product);
            }

            int newId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            product.Id = newId;
            _products.Add(product);

            // Якщо успішно - показуємо деталі (за умовою)
            return RedirectToAction("View", new { id = product.Id });
        }

        // --- EDIT ---
        [HttpGet]
        [Route("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return View("Error404");

            ViewBag.Types = new SelectList(System.Enum.GetValues(typeof(ProductType)), product.Type);
            return View(product);
        }

        [HttpPost]
        [Route("edit/{id}")]
        public IActionResult Edit(Product product)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Types = new SelectList(System.Enum.GetValues(typeof(ProductType)), product.Type);
                return View(product);
            }

            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Description = product.Description;
                existing.Type = product.Type;
            }
            return RedirectToAction("View", new { id = product.Id });
        }

        [HttpGet]
        [Route("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return View("Error404");
            return View(product);
        }

        [HttpPost]
        [Route("delete/{id}")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null) _products.Remove(product);
            return RedirectToAction("Index");
        }

        // --- BINDING TASK 1: Edit All Prices ---
        [HttpGet]
        [Route("EditPrices")]
        public IActionResult EditPrices(ProductType type)
        {
            // Знаходимо всі продукти цієї категорії
            var productsToEdit = _products.Where(p => p.Type == type).ToList();
            if (!productsToEdit.Any()) return RedirectToAction("Index");

            return View(productsToEdit);
        }

        [HttpPost]
        [Route("EditPrices")]
        public IActionResult EditPrices(List<Product> products)
        {
            // Перевіряємо валідацію (тільки ціни нас цікавлять тут, але перевіриться все)
            if (!ModelState.IsValid)
            {
                return View(products);
            }

            foreach (var item in products)
            {
                var existing = _products.FirstOrDefault(p => p.Id == item.Id);
                if (existing != null)
                {
                    existing.Price = item.Price; // Оновлюємо тільки ціну
                }
            }
            return RedirectToAction("Index");
        }
    }
}