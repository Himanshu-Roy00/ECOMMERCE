using E_commerce.BAL;
using E_commerce.DAL;
using E_commerce.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace E_commerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductBAL bAL;
        private readonly CategoryBAL bal;
        private readonly CartBAL cartBAL;
        public HomeController(ProductBAL productBAL, CategoryBAL bal , CartBAL cartBAL)
        {
            this.bAL = productBAL;
            this.bal = bal;
            this.cartBAL = cartBAL;
        }
        public IActionResult Index()
        {
            ViewBag.CategoryName = bal.GetCategoryAll();
            ViewBag.ProductDetails = bAL.GetAll();
            ViewBag.TrendingProducts = bAL.GetTrending();

            int userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cartData = cartBAL.GetCartAll(userId);
            ViewBag.CartCount = cartData.Data?.Count ?? 0;

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult ProductDetail(int Id)
        {

            var product = bAL.GetProductById(Id);

            if (product.Data == null || product.Data.Count == 0)
            {
                return NotFound();
            }
            ViewBag.ProductId = product.Data[0].Id;
            ViewBag.Name = product.Data[0].Name;
            ViewBag.Price = product.Data[0].Price;
            ViewBag.Description = product.Data[0].Description;
            ViewBag.Quantity = product.Data[0].Quantity;
            ViewBag.Taxes = product.Data[0].Taxes;
            ViewBag.Size = product.Data[0].Size;
            ViewBag.Tag = product.Data[0].Tag;
            ViewBag.Category = product.Data[0].Category;
            ViewBag.Brand = product.Data[0].Brand;
            ViewBag.UOM = product.Data[0].UOM;
            ViewBag.IsActive = product.Data[0].IsActive;
            ViewBag.CreatedDate = product.Data[0].CreatedDate;
            ViewBag.Image = product.Data[0].Image;

            ViewBag.BrandName = product.Data[0].BrandName;
            ViewBag.CategoryName = product.Data[0].CategoryName;
            ViewBag.UOMName = product.Data[0].UOMName;

            return View();
        }

        public IActionResult CategoryList()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}