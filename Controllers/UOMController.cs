using E_commerce.BAL;
using E_commerce.Models.UOM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
	[Authorize]
	public class UOMController : Controller
	{
		private readonly UOMBAL BAL;

		public UOMController(UOMBAL BAL)
		{
			this.BAL = BAL;
		}

		public IActionResult UOM()
		{
            ViewBag.ModuleName = "UOM";
            return View();
		}

		[HttpGet]
		public IActionResult GetAll()
		{
			var response = BAL.GetAll();
			return Ok(response);
		}

		[HttpGet]
		public IActionResult GetUOMById(int Id)
		{
			var response = BAL.GetUOMById(Id);
			return Ok(response);
		}

		[HttpPost]
		public IActionResult UOMAddUpdate(AddUpdateUOMRequest UOMRequest)
		{
			var response = BAL.AddUpdateUOM(UOMRequest);
			return RedirectToAction("UOM");
		}

		[HttpGet]
		public IActionResult DeleteUOM(int Id)
		{
			var response = BAL.Delete(Id);
			return RedirectToAction("UOM");
		}

		[HttpGet]
		public IActionResult ToggleUOM(int Id)
		{
			var response = BAL.Toggle(Id);
            return RedirectToAction("UOM");
        }

	}
}