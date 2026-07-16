using System.Net;
using System.Net.Mail;

namespace E_commerce.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public void SendOrderConfirmation(string toEmail, string productName,
                                          string amount, string paymentMode,
                                          string address)
        {
            var senderEmail = _config["EmailSettings:SenderEmail"];
            var senderPassword = _config["EmailSettings:SenderPassword"];
            var senderName = _config["EmailSettings:SenderName"];

            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail!, senderName),
                Subject = "✅ Order Successfully Place Ho Gaya!",
                Body = $@"
                    <h2>Order Confirm Ho Gaya!</h2>
                    <p>Aapka order successfully place ho gaya hai.</p>
                    <table border='1' cellpadding='8'>
                        <tr><td><b>Product</b></td><td>{productName}</td></tr>
                        <tr><td><b>Amount</b></td><td>₹{amount}</td></tr>
                        <tr><td><b>Payment Mode</b></td><td>{paymentMode}</td></tr>
                        <tr><td><b>Delivery Address</b></td><td>{address}</td></tr>
                        <tr><td><b>Status</b></td><td>✅ Confirmed</td></tr>
                    </table>
                    <br/>
                    <p>Jald hi aapke paas pahunch jaayega!</p>
                    <p><b>ShopNow Team</b></p>
                ",
                IsBodyHtml = true,
            };

            mailMessage.To.Add(toEmail);
            smtpClient.Send(mailMessage);
        }
    }
}