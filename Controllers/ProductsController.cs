
using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> products = new()
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 25000m,
                Category = "Electronics",
                Description = "A powerful laptop for work, study, and entertainment."
            },

            new Product
            {
                Id = 2,
                Name = "Headphones",
                Price = 1500m,
                Category = "Electronics",
                Description = "Comfortable headphones with excellent sound quality."
            },

            new Product
            {
                Id = 3,
                Name = "Keyboard",
                Price = 900m,
                Category = "Accessories",
                Description = "A mechanical keyboard for comfortable typing."
            },

            new Product
            {
                Id = 4,
                Name = "Mouse",
                Price = 500m,
                Category = "Accessories",
                Description = "An ergonomic mouse suitable for everyday use."
            },

            new Product
            {
                Id = 5,
                Name = "Office Chair",
                Price = 4500m,
                Category = "Furniture",
                Description = "A comfortable chair designed for long working hours."
            }
        };

        public IActionResult Index(string? search, string? category)
        {
            var filteredProducts = products.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                filteredProducts = filteredProducts
                    .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(category))
            {
                filteredProducts = filteredProducts
                    .Where(p => p.Category == category);
            }

            return View(filteredProducts.ToList());
        }
        public IActionResult Details(int id)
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
