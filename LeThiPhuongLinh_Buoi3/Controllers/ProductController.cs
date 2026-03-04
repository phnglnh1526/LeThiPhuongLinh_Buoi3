using Microsoft.AspNetCore.Mvc;
using LeThiPhuongLinh_Buoi3.Models;

namespace LeThiPhuongLinh_Buoi3.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 99.99m, Description = "Powerful laptop" },
            new Product { Id = 2, Name = "SmartPhone", Price = 499.99m, Description = "Wireless mouse"},
            new Product { Id = 3, Name = "Headphones", Price = 199.99m, Description = "Mechanical keyboard" }
        };
        public IActionResult Index()
        {
            return View(products);
        }
        //Hien thi chi tiet san pham
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        //hien thi form tao moi san pham
        public IActionResult Create()
        {
            return View();
        }
        //xuw ly du lieu tu form tao moi san pham
        [HttpPost]
        public IActionResult Create(Product newProduct)
        {
            products.Add(newProduct);
            return RedirectToAction("Index");

        }
        //hien thi form chinh sua san pham
        public IActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        //xuw ly du lieu tu form chinh sua san pham
        [HttpPost]
        public IActionResult Edit(Product updatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (product == null)
            {
                return NotFound();
            }
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;
            return RedirectToAction("Index");
        }
        //xu ly xoa san pham
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            products.Remove(product);
            return RedirectToAction("Index");
        }
        //xac nhan xoa san pham
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
