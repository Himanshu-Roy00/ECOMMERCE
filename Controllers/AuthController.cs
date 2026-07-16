using E_commerce.BAL;
using E_commerce.DAL;
using E_commerce.Models.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Security.Claims;

namespace E_commerce.Controllers
{


	public class AuthController : Controller
	{
		private readonly AuthBAL _authBAL;

		public AuthController(AuthBAL authBAL)
		{

			_authBAL = authBAL;
		}
		public IActionResult Login()
		{
			return View();
		}

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
        public IActionResult LoginViaEmail(LoginRequest request)
		{

			var response = _authBAL.Login(request);
			if (response.Status == true)
			{
                var claims = new List<Claim>
                {
                   new Claim(ClaimTypes.NameIdentifier, response.Data[0].Id.ToString() ?? ""),
                   new Claim(ClaimTypes.Name, response.Data[0].Name ?? ""),
                   new Claim(ClaimTypes.Role, response.Data[0].RoleID.ToString() ?? ""),
                   new Claim(ClaimTypes.Email, response.Data[0].Email ?? ""),
                   new Claim("MobileNo",response.Data[0].MobileNo ?? ""),
                };

			

                // Create identity
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // Create principal
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                // Sign in user
                HttpContext.SignInAsync(
                   CookieAuthenticationDefaults.AuthenticationScheme,
                   claimsPrincipal
               );

				if (response.Data[0].RoleID == 1)
				{
					return RedirectToAction("Dashboard", "Dashboard");
				}
				else
				{
					return RedirectToAction("Index", "Home");
				}
			}
			else
			{
				return RedirectToAction("Login", "Auth");
			}
		}


        [HttpPost]
        public ActionResult RegisterViaEmail(RegisterRequest request)
        {
            var response = _authBAL.Register(request);
            if (response.Status == true)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                return View();
            }
        }

    }
}
