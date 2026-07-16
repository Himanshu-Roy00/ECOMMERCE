using E_commerce.BAL;
using E_commerce.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
	[Authorize]
	public class UserController : Controller
	{

		private readonly UserBAL BAL;

		
		public UserController(UserBAL BAL)
		{
			this.BAL = BAL;
		}

		public ActionResult User()
		{
			ViewBag.ModuleName = "User";
			return View();
		}

		[HttpGet]
		public IActionResult GetAll()
		{
			var response = BAL.GetAll();
			return Ok(response);
		}

		[HttpGet]
		public IActionResult GetUserById(int Id)
		{
			var response = BAL.GetUserById(Id);
			return Ok(response);
		}

        [HttpPost]
        public IActionResult UserAddUpdate(AddUpdateUserRequest UserRequest)
        {
            var response = BAL.AddUpdateUser(UserRequest);
            return RedirectToAction("User");
        }

        [HttpGet]
		public IActionResult DeleteUser(int Id)
		{
			var response = BAL.Delete(Id);
			return RedirectToAction("User");
		}

		[HttpGet]
		public IActionResult ToggleUser(int Id)
		{
			var response = BAL.Toggle(Id);
			return RedirectToAction("User");
		}


	}
}
