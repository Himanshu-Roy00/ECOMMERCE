using E_commerce.BAL;
using E_commerce.Models.Address;
using E_commerce.Models.Payment;
using E_commerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
    public class OrderController : Controller
    {
        private readonly AddressBAL BAL;
        private readonly PaymentBAL paymentBAL;
        private readonly EmailService emailService; //  Add kiya

        public OrderController(AddressBAL BAL, PaymentBAL paymentBAL, EmailService emailService)
        {
            this.BAL = BAL;
            this.paymentBAL = paymentBAL;
            this.emailService = emailService; //  Add kiya
            }

        public IActionResult Address(int products_id, string TotalPayment, string ProductName)
        {
            int userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var savedAddresses = BAL.GetAll(userId);
            ViewBag.ProductId = products_id;
            ViewBag.TotalPayment = TotalPayment;
            ViewBag.ProductName = ProductName;
            ViewBag.SavedAddresses = savedAddresses.Data;
            return View();
        }

        public IActionResult Payment(int products_id, string TotalPayment,
                                     string ProductName, string Address)
        {
            ViewBag.ProductId = products_id;
            ViewBag.TotalPayment = TotalPayment;
            ViewBag.ProductName = ProductName;
            ViewBag.Address = Address;
            return View();
        }

        public IActionResult OrderSuccess()
        {
            ViewBag.ProductName = TempData["ProductName"];
            ViewBag.TotalPayment = TempData["TotalPayment"];
            ViewBag.PaymentMode = TempData["PaymentMode"];
            ViewBag.Address = TempData["Address"];
            return View();
        }

        // ------------------ Address ------------------------

        [HttpPost]
        public IActionResult AddUpdateAddress(AddressRequest addressRequest)
        {
            var response = BAL.AddUpdate(addressRequest);
            return RedirectToAction("Payment", new
            {
                products_id = addressRequest.products_id,
                TotalPayment = addressRequest.TotalPayment.ToString(),
                ProductName = addressRequest.ProductName,
                Address = addressRequest.City + ", " + addressRequest.State
                               + " - " + addressRequest.Pincode
            });
        }

        [HttpGet]
        public IActionResult GetAllAddress(int Usermaster_Id)
        {
            var response = BAL.GetAll(Usermaster_Id);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAddressById(int Id)
        {
            var response = BAL.GetByID(Id);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult DeleteAddress(int Id)
        {
            var response = BAL.Delete(Id);
            return Ok(response);
        }

        // ------------------ Payment ------------------------

        [HttpPost]
        public IActionResult AddUpdatePayment(PaymentRequest paymentRequest)
        {
            var response = paymentBAL.AddUpdate(paymentRequest);

            //  User ka email Claims se lo

            string userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";

            //  Email bhejo

            try
            {
                emailService.SendOrderConfirmation(
                    userEmail,
                    paymentRequest.ProductName ?? "",
                    paymentRequest.TotalPayment.ToString(),
                    paymentRequest.PaymentMode ?? "",
                    paymentRequest.Address ?? ""
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email Error: " + ex.Message);
            }

            TempData["ProductName"] = paymentRequest.ProductName;
            TempData["TotalPayment"] = paymentRequest.TotalPayment.ToString();
            TempData["PaymentMode"] = paymentRequest.PaymentMode;
            TempData["Address"] = paymentRequest.Address;

            return RedirectToAction("OrderSuccess");
        }

        [HttpGet]
        public IActionResult GetAllPayment(int Usermaster_Id)
        {
            var response = paymentBAL.GetAll(Usermaster_Id);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetPaymentById(int Id)
        {
            var response = paymentBAL.GetByID(Id);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult DeletePayment(int Id)
        {
            var response = paymentBAL.Delete(Id);
            return Ok(response);
        }
    }
}