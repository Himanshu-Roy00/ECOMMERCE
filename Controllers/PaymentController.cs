using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
	public class PaymentController : Controller
	{
		// GET: PaymentController
		public ActionResult Payment()
		{
			return View();
		}

		
	}
}
