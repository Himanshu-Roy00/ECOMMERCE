using E_commerce.BAL;
using E_commerce.Models.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
	[Authorize]
	public class CategoryController : Controller
	{
		private readonly CategoryBAL BAL;

		public CategoryController(CategoryBAL BAL)
		{
			this.BAL = BAL;
		}

		public IActionResult Category()
		{
            ViewBag.ModuleName = "Category";
            return View();
		}

		[HttpGet]
		public IActionResult GetCategoryAll()
		{
			var response = BAL.GetCategoryAll();
			return Ok(response);
		}

		[HttpGet]
		public IActionResult GetCategoryById(int Id)
		{
			var response = BAL.GetCategoryById(Id);
			return Ok(response);
		}

        [HttpPost]
        public IActionResult CategoryAddUpdate(AddUpdateCategoryRequest CategoryRequest, IFormFile? ImageFile)
        {
            // Image save karo
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                Directory.CreateDirectory(uploadsFolder);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                CategoryRequest.Image = "/images/" + fileName;
            }

            var response = BAL.AddUpdateCategory(CategoryRequest);
            return RedirectToAction("Category");
        }

        [HttpGet]
		public IActionResult DeleteCategory(int Id)
		{
			var response = BAL.Delete(Id);
			return RedirectToAction("Category");
		}

		[HttpGet]
		public IActionResult ToggleCategory(int Id)
		{
			var response = BAL.Toggle(Id);
            return RedirectToAction("Category");
        }
	}
}