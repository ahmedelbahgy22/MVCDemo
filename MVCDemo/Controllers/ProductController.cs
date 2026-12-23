using Microsoft.AspNetCore.Mvc;
using MVCDemo.Models;

namespace MVCDemo.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<Models.Product>
            {
                new Product { Id = 1, Name = "Product 1", Price = 10.99m, Description = "Description for Product 1", Stock = 100 },
                new Product { Id = 2, Name = "Product 2", Price = 20.99m, Description = "Description for Product 2", Stock = 50 },
                new Product { Id = 3, Name = "Product 3", Price = 30.99m, Description = "Description for Product 3", Stock = 75 }
            };
            return Json(products);
        }
        public JsonResult GetProduct()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product 1",
                Price = 10.99m,
                Description = "Description for Product 1",
                Stock = 100
            };
            return Json(product);
        }
        public IActionResult RedirectToIndex()
        {
            return RedirectToAction("Index");
        }
        public IActionResult FileAction()
        {
            var fileBytes = System.IO.File.ReadAllBytes("wwwroot/files/RetailSMS.pdf");
            return File(fileBytes, "application/pdf", "RetailSMS.pdf");
        }
        public IActionResult RedirectToGoogle()
        {
            return Redirect("https://www.google.com");
        }
    }
}
