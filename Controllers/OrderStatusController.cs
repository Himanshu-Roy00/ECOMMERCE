using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
	public class OrderStatusController : Controller
	{
		// GET: OrderStatusController
		public ActionResult OrderStatus()
		{
			return View();
		}
		
	}
}
