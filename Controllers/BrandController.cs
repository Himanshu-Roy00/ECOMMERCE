using E_commerce.BAL;
using E_commerce.Models.Brand;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
	[Authorize]
	public class BrandController : Controller
	{
		private readonly BrandBAL BAL;

		public BrandController(BrandBAL BAL)
		{
			this.BAL = BAL;
		}

		public IActionResult Brand()
		{
            ViewBag.ModuleName = "Brand";
            return View();
		}


		[HttpGet]
		public IActionResult GetBrandAll()
		{
			var response = BAL.GetBrandAll();
			return Ok(response);
		}
		[HttpGet]
		public IActionResult GetBrandById(int Id)
		{
			var response = BAL.GetBrandById(Id);
			return Ok(response);
		}

		[HttpPost]
		public IActionResult BrandAddUpdate(AddUpdateBrandRequest BrandRequest)
		{
			var response = BAL.AddUpdateBrand(BrandRequest);
			return RedirectToAction("Brand");
		}

		[HttpGet]
		public IActionResult DeleteBrand(int Id)
		{
			var response = BAL.Delete(Id);
			return RedirectToAction("Brand");
		}

		[HttpGet]
		public IActionResult ToggleBrand(int Id)
		{
			var response = BAL.Toggle(Id);
            return RedirectToAction("Brand");
        }
	}
}