using E_commerce.BAL;
using E_commerce.Models.Cart;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
    public class CartController : Controller
    {
        private readonly CartBAL BAL;

        public CartController(CartBAL BAL)
        {
            this.BAL = BAL;
        }

        public IActionResult Cart()
        {
            int userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cartData = BAL.GetCartAll(userId);
            ViewBag.CartItems = cartData.Data;
            return View();
        }

        //  [FromForm] add kiya

        [HttpPost]
        public IActionResult CartAddUpdate([FromForm] AddUpdateCartRequest cartRequest)
        {
            var response = BAL.AddUpdateCart(cartRequest);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetCartAll(int Usermaster_Id)
        {
            var response = BAL.GetCartAll(Usermaster_Id);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetCartById(int Id)
        {
            var response = BAL.GetCartById(Id);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult DeleteCart(int Id)
        {
            var response = BAL.Delete(Id);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult ToggleCart(int Id)
        {
            var response = BAL.Toggle(Id);
            return Ok(response);
        }
    }
}