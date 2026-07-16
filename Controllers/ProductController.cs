using E_commerce.BAL;
using E_commerce.DAL;
using E_commerce.Models.Brand;
using E_commerce.Models.Product;
using E_commerce.Models.UOM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
    [Authorize]
	public class ProductController : Controller
	{
	 private readonly ProductBAL BAL;

        private readonly BrandBAL brandBAL;
        private readonly CategoryBAL categoryBAL;
        private readonly UOMBAL uOMBAL;
		public ProductController(ProductBAL bAL, BrandBAL _brandBAL, CategoryBAL _categoryBAL, UOMBAL uOMBAL)
        {
            BAL = bAL;
            this.brandBAL = _brandBAL;
            this.categoryBAL = _categoryBAL;
            this.uOMBAL = uOMBAL;
        }

        public ActionResult Product()
		{
            ViewBag.ModuleName = "Product";
            ViewBag.Brand = brandBAL.GetBrandAll();
            ViewBag.Category = categoryBAL.GetCategoryAll();
            ViewBag.UOM = uOMBAL.GetAll();
            return View();
		}

        public IActionResult GetAll()
        {
            var response = BAL.GetAll();
            return Ok(response);
        }


        [HttpGet]
        public IActionResult GetProductById(int Id)
        {
            var response = BAL.GetProductById(Id);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult DeleteProduct(int Id)
        {
            var response = BAL.Delete(Id);
            return RedirectToAction("Product");
        }

        [HttpPost]
        public IActionResult ProductAddUpdate(AddUpdateProductRequest ProductRequest)
        {
            if (ProductRequest.ImageFile != null && ProductRequest.ImageFile.Length > 0)
            {
                // File ka naam banao
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProductRequest.ImageFile.FileName);

                // wwwroot/images folder ka path
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

                // Folder nahi hai to banao
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // File save karo
                string filePath = Path.Combine(folderPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ProductRequest.ImageFile.CopyTo(stream);
                }

                // DB mein path save karo
                ProductRequest.Image = "/images/" + fileName;
            }

            var response = BAL.AddUpdateProduct(ProductRequest);
            return RedirectToAction("Product");
        }

        [HttpGet]
        public IActionResult ToggleProduct(int Id)
        {
            var response = BAL.Toggle(Id);
            return RedirectToAction("Product");
        }

        public IActionResult GetProductByCategoryId(int Id)
        {
            var response = BAL.GetProductByCategoryId(Id);
            return Ok(response);
        }

        public IActionResult GetProductByBrandId(int Id)
        {
            var response = BAL.GetProductByBrandId(Id);
            return Ok(response);
        }

    }
}
